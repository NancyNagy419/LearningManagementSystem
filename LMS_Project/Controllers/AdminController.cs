using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using LMS_Project.Models;
using LMS_Project.Interfaces;

using LMS_Project.Repositories;
using Microsoft.AspNetCore.Identity;
using LMS_Project.ViewModel;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using AutoMapper;

namespace LMS_Project.Controllers
{
   
    public class AdminController : Controller
    {
       
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly IAdminRepository _adminRepo;
        private readonly IInstructorRepository instructorRepo;
        private readonly ICourseRepository courseRepository;
        private readonly IStudentRepository studentRepo;
        

        public AdminController(
            UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager,
            IAdminRepository adminRepo,
            IInstructorRepository instructorRepo,
            ICourseRepository _courseRepository, IStudentRepository studentRepository
            
            )
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _adminRepo = adminRepo;
            this.instructorRepo = instructorRepo;
            this.courseRepository = _courseRepository;
            this.studentRepo = studentRepository;  
          
        }


        [HttpGet]
        [Authorize(Roles = "Admin")]    
        public async Task<IActionResult> Dashboard()
        {
            AdminDashBoardViewModel vm = new AdminDashBoardViewModel();
            vm.TotalCourses = await courseRepository.CountAsync();
            vm.TotalStudents = await studentRepo.Countasync();
            vm.TotalInstructors = await instructorRepo.CountAsync();
            return View("Dashboard", vm);
        }



        [HttpGet]
        public IActionResult CreateAdmin()
        {
            return View();
        }

        [HttpPost]
        [AutoValidateAntiforgeryToken]
        public async Task<IActionResult> CreateAdmin(RegsiterViewModel vm)
        {
            if (!ModelState.IsValid)
                return View(vm);


            var user = new ApplicationUser();
            user.Email = vm.Email;
            user.FullName = vm.FullName;
            user.PasswordHash = vm.Password;
            user.UserName = vm.UserName;
            

            var result = await _userManager.CreateAsync(user, vm.Password);
            if (!result.Succeeded)
            {
                foreach (var err in result.Errors)
                    ModelState.AddModelError("", err.Description);
                return View(vm);
            }


           var rresult2 =  await _userManager.AddToRoleAsync(user, "Admin");
            if (!rresult2.Succeeded)
            {
                foreach (var err in rresult2.Errors)
                    ModelState.AddModelError("", err.Description);
                return View(vm);
            }

            var admin = new Admin();
            admin.ApplicationUserId = user.Id;
           
            _adminRepo.Add(admin);
            _adminRepo.Save();



            TempData["Massage"] = $"Admin account '{user.UserName}' created.";
            return RedirectToAction("Dashboard", "Admin");

        }

        [HttpGet]
        public async Task<IActionResult> Profile()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return NotFound("User not found.");

            var admin = await _adminRepo.GetByApplicationUserId(user.Id);
            if (admin == null) return NotFound("Admin profile not found.");

            var viewModel = new AdminProfileViewModel
            {
                FullName = user.FullName,
                UserName = user.UserName,
                Email = user.Email
            };

            return View("AdminProfile", viewModel);
        }
        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> AssignInstructor(int id)
        {
            var course = await courseRepository.GetById(id);
            if (course == null) return NotFound();

            var instructors = (await instructorRepo.GetAllwithUser()).ToList();//_context.Instructors.Include(i => i.User).ToListAsync();

            var viewModel = new AssignInstructorViewModel
            {
                CourseId = id,
                CourseName = course.CourseName,
                Instructors = instructors.Select(i => new SelectListItem
                {
                    Value = i.InstructorId.ToString(),
                    Text = i.User.FullName
                }).ToList() 
            };

            return View(viewModel);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> AssignInstructor(AssignInstructorViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var course = await courseRepository.GetById(model.CourseId);
            if (course == null) return NotFound();

            course.InstructorId = model.InstructorId;
            await courseRepository.Save();

            return RedirectToAction("ManageCourses");
        }

        [HttpGet]
        public async Task<IActionResult> ManageCourses()
        {
            var Courses  =  await _adminRepo.GetAllCoursesAsync();
            var countstudent = await studentRepo.Countasync();
            var viewmodel = Courses.Select(c => new GetAllCourseViewModel
            {
                CourseName = c.CourseName,
                Title = c.Title,
                Price = c.Price,
                ImageUrl = c.ImageUrl,
                InstructorName = c.Instructor != null ? c.Instructor.User.FullName : "Not Assigned",
                StudentCount = c.StudentCourses?.Count() ?? 0 ,
                Id = c.CourseId

            }).ToList();

            return View("GetAllCourses", viewmodel);
        }

        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> ManageStudents()
        {
            var student = await studentRepo.GetAllStudents();
            var  students = student.Select(s => new GetAllStudentsViewModel
            {
                Id = s.StudentId,
                UserName = s.User.UserName,
                Email = s.User.Email,
                EnrollmentDate = s.EnrollmentDate,
                Courses = s.StudentCourses.Select(sc => sc.Course.CourseName).ToList()

            }).ToList();
             
        return View ("GetAllStudents",students);
        }
        [Authorize(Roles = "Admin")]
        [HttpGet]
        public async Task<IActionResult> ManageInstructors()
        {
            var instructor = await instructorRepo.GetAllwithUser();
            var viewmodel = instructor.Select(i => new IstnructorListViewModel
            {
                Id = i.InstructorId,
                UserName = i.User.UserName,
                HireDate = i.HireDate,
                Courses = i.Courses.Select(c => c.CourseName).ToList()

            }).ToList();    
          return View("GetAllInstructors", viewmodel);
        }
        
    }
}