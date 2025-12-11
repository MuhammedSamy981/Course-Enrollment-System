using BusinessLayer.Services;
using DataLayer.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PresentationLayer.Models;


namespace PresentationLayer.Controllers;

public class CourseController : Controller
{
    public int coursesPageSize = 10;
    private readonly ICourseService CourseService;

    public CourseController(ICourseService CourseService)
    {
        this.CourseService = CourseService;
    }

    public IActionResult Index(int? id)
    {

          if (id == null)
            {
                id=1;
            }

        #region Pagenation loading
        var courses = CourseService.GetAll(id!.Value, coursesPageSize);
          ViewBag.CoursesCount = CourseService.GetCount();
          ViewBag.CoursesPageSize = coursesPageSize;
        #endregion

        return View(courses.Select(c => new CourseViewModel
        {

            Id = c.Id,
            Title = c.Title,
            MaximumCapacity = c.MaximumCapacity,
            Description = c.Description!,
        }).ToList());
    }


    public IActionResult Details(int? id)
    {

            if (id == null)
            {
                return BadRequest();
            }
            var course = CourseService.GetById(id!.Value);
            if (course == null)
            {
                return NotFound();
            }

            return PartialView("_Details",new CourseViewModel
        {
            
                        Title=course.Title,
                        Description =course.Description!,
        });

    }

    public IActionResult Create()
    {
        return View();
    }


     [HttpPost]
  public IActionResult Create(CreateCourseViewModel courseViewModel)
  {
    if (ModelState.IsValid)
    {
        bool result = CourseService.Add(
                    new Course
                    {
                        Id = courseViewModel.Id,
                        Title=courseViewModel.Title,
                        Description =courseViewModel.Description,
                        MaximumCapacity=courseViewModel.MaximumCapacity
                    }
                );

        if (!result)
        {
          return View();
        }
      return RedirectToAction("Index", "Course");

      /*   
           return RedirectToAction(HttpContext.Session.GetInt32("CourseId").ToString(), "Course"
     , new { Id = 1 });*/
    }
    return View();
  }

      [HttpGet]
    public IActionResult Edit(int id)
    {
        var Course = CourseService.GetById(id);
        if (Course == null)
        {
            return NotFound();
        }

        TempData["CourseId"] = id;

        return View(new EditCourseViewModel
        {
            Title = Course.Title,
            MaximumCapacity = Course.MaximumCapacity,
            Description = Course.Description!
        });
    }



    [HttpPost]
    public IActionResult Edit(EditCourseViewModel courseViewModel)
    {

        if (ModelState.IsValid )
        {
            courseViewModel.Id = Convert.ToInt32(TempData["CourseId"]);
                  if (courseViewModel.Id == 0)
      {
        return BadRequest();
      }
                  bool result  = CourseService.Update( new Course
                    {
                        Id = courseViewModel.Id,
                        Title=courseViewModel.Title,
                        Description =courseViewModel.Description,
                        MaximumCapacity=courseViewModel.MaximumCapacity
                    });
                          if (!result)
      {
        return View(courseViewModel);
      }
/*            return RedirectToAction(HttpContext.Session.GetInt32("CourseId").ToString(), "Course"
               , new { Id = 1 });*/

                     return RedirectToAction("Index", "Course");
        }
            return View();
    }


    public IActionResult Delete(int Id)
    {
        var Course = CourseService.GetById(Id);
        if (Course == null)
        {
            return NotFound();
        }
         CourseService.RemoveById(Id);

/*        return RedirectToAction(HttpContext.Session.GetInt32("CourseId").ToString(), "Courses"
               , new { Id = 1 });*/

                     return RedirectToAction("Index", "Course");
    }

}
