using DataLayer.Models;
using DataLayer.UnitOfWork;

namespace BusinessLayer.Services;

public class StudentService : IStudentService
{
  private readonly IUnitOfWork unitOfWork;

  public StudentService(IUnitOfWork unitOfWork) => this.unitOfWork = unitOfWork;
  public List<Student> GetAll()
  {
    List<Student> students = unitOfWork.StudentRepository.GetAll();
    return students.ToList();
  }

    public List<Student> GetAll(int pageNumber,int pageSize)
  {
    List<Student> students = unitOfWork.StudentRepository.GetAll(pageNumber,pageSize);
    return students.ToList();
  }
    public int GetCount()
  {
    int studentsCount= unitOfWork.StudentRepository.GetCount();
    return studentsCount;
  }
  

  public Student? GetById(int id)
  {
    var student = unitOfWork.StudentRepository.GetById(id);
    if (student == null)
      return null;
    return student;
  }

  public bool Add(Student student)
  {
    unitOfWork.StudentRepository.Add(student);
    return unitOfWork.SaveChanges() != 0;
  }

  public bool Update(Student student)
  {
    unitOfWork.StudentRepository.Update(student);
    return unitOfWork.SaveChanges() != 0;
  }

  public bool RemoveById(int id)
  {
    var student = unitOfWork.StudentRepository.GetById(id);
    if (student == null)
      return false;
    unitOfWork.StudentRepository.Remove(student);
    return unitOfWork.SaveChanges() != 0;
  }


    public bool CheckExistence(string email)
    {
    var enrollment = unitOfWork.StudentRepository.Get(email);
    if (enrollment == null)
        {
            return false;
        }
        return true;
    }

}