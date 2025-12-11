
using DataLayer.Models;
using DataLayer.UnitOfWork;

namespace BusinessLayer.Services;

public class CourseService : ICourseService
{
  private readonly IUnitOfWork unitOfWork;

  public CourseService(IUnitOfWork unitOfWork) =>  this.unitOfWork = unitOfWork;

  public List<Course> GetAll()
  {
    List<Course> courses = unitOfWork.CourseRepository.GetAll();
    return courses.ToList();
  }

  public List<Course> GetAll(int pageNumber,int pageSize)
  {
    List<Course> courses = unitOfWork.CourseRepository.GetAll(pageNumber,pageSize);
    return courses.ToList();
  }
    public int GetCount()
  {
    int coursesCount= unitOfWork.CourseRepository.GetCount();
    return coursesCount;
  }

  public Course? GetById(int id)
  {
    var course = unitOfWork.CourseRepository.GetById(id);
    if (course == null)
      return null;
    return course;
  }

  public bool Add(Course course)
  {
     unitOfWork.CourseRepository.Add(course);
    return unitOfWork.SaveChanges() != 0;
  }

  public bool Update(Course course)
  {
    unitOfWork.CourseRepository.Update(course);
    return unitOfWork.SaveChanges() != 0;
  }

  public bool RemoveById(int id)
  {
       var course = unitOfWork.CourseRepository.GetById(id);
    if (course == null)
      return false;
     unitOfWork.CourseRepository.Remove(course);
    return unitOfWork.SaveChanges() != 0;
  }


}
