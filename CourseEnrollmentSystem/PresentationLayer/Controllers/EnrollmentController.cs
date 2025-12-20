using BusinessLayer.Services;
using DataLayer.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using PresentationLayer.Models;

namespace PresentationLayer.Controllers;

public class EnrollmentController : Controller
{
    public int enrollmentsPageSize = 10;
    private readonly IEnrollmentService enrollmentService;
    private readonly IStudentService studentService;
    private readonly ICourseService courseService;

    public EnrollmentController(IEnrollmentService enrollmentService
    , IStudentService studentService
    , ICourseService courseService
    )
    {
        this.enrollmentService = enrollmentService;
        this.studentService = studentService;
        this.courseService = courseService;
    }


    public IActionResult Index()
    {
        ViewBag.students = new SelectList(studentService.GetAll(), "Id", "FullName");

        ViewBag.courses = new SelectList(courseService.GetAll(), "Id", "Title");
        return View();
    }

        public IActionResult GetAllEnrollments()
    {
        var enrollments = enrollmentService.GetAll().Select(e => new EnrollmentViewModel
        {
            StudentId = e.StudentId ,
             CourseId=e.CourseId,
            StudentFullName = e.Student!.FullName,
            CourseTitle = e.Course!.Title
        }).ToList();
        return PartialView("_EnrollmentsTable",enrollments);
    }

    [HttpPost]
    public IActionResult Create(CreateEnrollmentViewModel enrollmentViewModel)
    {
        int availableSlots;
        availableSlots = enrollmentService.GetAvailableSlots(enrollmentViewModel.CourseId);

        bool checkExistence = enrollmentService.CheckExistence(enrollmentViewModel.StudentId, enrollmentViewModel.CourseId);

        if (ModelState.IsValid)
        {
            if (checkExistence == true || availableSlots == 0)
            {

                if (checkExistence == true)
                {
                    return Json(new { success = false, message = "Student already enrolled" });
                }
                if (availableSlots == 0)
                {
                    return Json(new { success = false, message = "The course is full" });
                }

                if (checkExistence == true && availableSlots == 0)
                {

                    return Json(new { success = false, message = "Student already enrolled and the course is full" });
                }

            }

            bool result = enrollmentService.Add(new Enrollment
            {
                StudentId = enrollmentViewModel.StudentId,
                CourseId = enrollmentViewModel.CourseId
            });
            if (!result)
            {
                return Json(new { success = false, message = "Enrollment failed" });
            }

        }
        availableSlots = enrollmentService.GetAvailableSlots(enrollmentViewModel.CourseId);

        return Json(new { success = true, currentSlots = availableSlots, message = "Enrollment successfully" });

    }
 [Route("enrollment/delete/{studentId}/{courseId}")]
    public IActionResult Delete(int studentId, int courseId)
    {
        var result = enrollmentService.RemoveById(studentId,courseId);
        if (result == false)
        {
            return NotFound();
        }

        return RedirectToAction("Index");
    }
}
