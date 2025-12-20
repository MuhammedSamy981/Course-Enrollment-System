using BusinessLayer.Services;
using DataLayer.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PresentationLayer.Models;


namespace PresentationLayer.Controllers;

public class CourseController : Controller
{
    public int coursesPageSize = 10;
    private readonly ICourseService courseService;

    public CourseController(ICourseService courseService)
    {
        this.courseService = courseService;
    }

    public IActionResult Index(int? id)
    {

          if (id == null)
            {
                id=1;
            }

        #region Pagenation loading
        var courses = courseService.GetAll(id!.Value, coursesPageSize);
          ViewBag.CoursesCount = courseService.GetCount();
          ViewBag.CoursesPageNumber = id!.Value;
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
            var course = courseService.GetById(id!.Value);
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
        bool result = courseService.Add(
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

    }
    return View();
  }

      [HttpGet]
    public IActionResult Edit(int id)
    {
        var Course = courseService.GetById(id);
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
                  bool result  = courseService.Update( new Course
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

                     return RedirectToAction("Index", "Course");
        }
            return View();
    }


    public IActionResult Delete(int id)
    {
         
        var result = courseService.RemoveById(id);
        if (result == false)
        {
            return NotFound();
        }

        return RedirectToAction("Index", "Course");
    }

}
