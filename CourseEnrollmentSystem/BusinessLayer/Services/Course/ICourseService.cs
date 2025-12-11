using DataLayer.Models;

namespace BusinessLayer.Services;
public interface ICourseService
{
   List<Course> GetAll();
  List<Course> GetAll(int pageNumber,int pageSize);
  int GetCount();

  Course? GetById(int id);

  bool Add(Course course);

  bool Update(Course course);

  bool RemoveById(int id);

}