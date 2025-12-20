
using BusinessLayer.Services;
using DataLayer.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using PresentationLayer.Models;

namespace PresentationLayer.Controllers;

public class StudentController : Controller
{
  public int studentsPageSize = 10;
  private readonly IStudentService studentService;

    public StudentController(IStudentService StudentService)
  {
    this.studentService = StudentService;
  }

  [HttpGet]
  public IActionResult Index(int? id)
    {

          if (id == null)
            {
                id=1;
            }

        #region Pagenation loading
        var students = studentService.GetAll(id!.Value, studentsPageSize);
          ViewBag.StudentsCount = studentService.GetCount();
          ViewBag.StudentsPageNumber = id!.Value;
          ViewBag.StudentsPageSize =studentsPageSize;
        #endregion

    return View(students.Select(s=> new StudentViewModel
    {
            Id = s.Id,
            FullName = s.FullName,
            Email = s.Email,
            Birthdate = s.Birthdate,
            PhoneNumber = s.PhoneNumber!,
            NationalIdNo = s.NationalIdNo,
    }).ToList());
  }

    public IActionResult Details(int? Id)
    {

            if (Id == null)
            {
                return BadRequest();
            }
            var student = studentService.GetById(Id!.Value);
            if (student == null)
            {
                return NotFound();
            }

            return PartialView("_Details",new StudentViewModel
        {
            FullName = student.FullName,
            Email = student.Email,
            PhoneNumber = student.PhoneNumber!,
            Birthdate = student.Birthdate,
            NationalIdNo = student.NationalIdNo,
        });

    }



  public IActionResult Create()
  {
    return View();
  }

  [HttpPost]
  public IActionResult Create(CreateStudentViewModel studentViewModel)
  {
    if (ModelState.IsValid)
    {
      if (studentService.CheckExistence(studentViewModel.Email))
{
    ModelState.AddModelError("Email", "Email already exists.");
    return View(studentViewModel);
}
        bool result = studentService.Add(
          new Student
          {
            Id = studentViewModel.Id,
            FullName = studentViewModel.FullName,
            Email = studentViewModel.Email,
            PhoneNumber = studentViewModel.PhoneNumber,
            Birthdate = studentViewModel.Birthdate,
            NationalIdNo = studentViewModel.NationalIdNo,
          }
          );
        if (!result)
        {
          return View();
        }
      return RedirectToAction("Index", "Student");
    }
    return View();
  }


  [HttpGet]
  public IActionResult Edit(int id)
  {
    var student =  studentService.GetById(id);
    if (student == null)
    {
      return NotFound();
    }
            TempData["StudentId"] = id;

             Console.WriteLine("\n" + id + "\n");
    return View(new EditStudentViewModel
    {

      Id = student.Id,
      FullName = student.FullName,
      Email = student.Email,
      PhoneNumber = student.PhoneNumber,
      Birthdate = student.Birthdate,
      NationalIdNo = student.NationalIdNo,

    });
  }


  [HttpPost]
  public IActionResult Edit(EditStudentViewModel studentViewModel)
  {
    if (ModelState.IsValid)
    {
            if (studentService.CheckExistence(studentViewModel.Email))
{
    ModelState.AddModelError("Email", "Email already exists.");
    return View(studentViewModel);
}
      studentViewModel.Id =  Convert.ToInt32( TempData["StudentId"] );
      if (studentViewModel.Id == 0)
      {
        return BadRequest();
      }
      Console.WriteLine("\n" + studentViewModel.Id + "\n");
      bool result = studentService.Update(      
            new Student
            {
              Id = studentViewModel.Id,
              FullName = studentViewModel.FullName,
              Email = studentViewModel.Email,
              PhoneNumber = studentViewModel.PhoneNumber,
              Birthdate = studentViewModel.Birthdate,
              NationalIdNo = studentViewModel.NationalIdNo,
            });
      if (!result)
      {
        return View(studentViewModel);
      }

       return RedirectToAction("Index", "Student");

    }
    return View();
  }

  public IActionResult Delete(int id)
  {
            var result = studentService.RemoveById(id);
        if (result == false)
        {
            return NotFound();
        }
    return RedirectToAction("Index");
  }

}
