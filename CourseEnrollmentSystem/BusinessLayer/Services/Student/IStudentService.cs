using DataLayer.Models;

namespace BusinessLayer.Services;

public interface IStudentService
{
  List<Student> GetAll();

  List<Student> GetAll(int pageNumber,int pageSize);
  int GetCount();

  bool CheckExistence(string email);

  Student? GetById(int id);

  bool Add(Student Student);

  bool Update(Student Student);

  bool RemoveById(int id);
}