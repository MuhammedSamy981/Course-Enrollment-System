using DataLayer.Models;
using DataLayer.UnitOfWork;

namespace BusinessLayer.Services;

public class EnrollmentService : IEnrollmentService
{
  private readonly IUnitOfWork unitOfWork;

  public EnrollmentService(IUnitOfWork unitOfWork) => this.unitOfWork = unitOfWork;

  public List<Enrollment> GetAll()
  {
    List<Enrollment> enrollments = unitOfWork.EnrollmentRepository.GetAll();
    return enrollments.ToList();
  }

  public Enrollment? GetById(int id)
  {
    var enrollment = unitOfWork.EnrollmentRepository.GetById(id);
    if (enrollment == null)
      return null;
    return enrollment;
  }

  public int GetAvailableSlots(int courseId)
  {
    int enrollmentsCount = unitOfWork.EnrollmentRepository.GetCountByCourseId(courseId);
    var maximumCapacity = unitOfWork.CourseRepository.GetMaximumCapacityById(courseId);
    return maximumCapacity - enrollmentsCount;
  }


  public bool CheckExistence(int studentId, int courseId)
  {
    var enrollment = unitOfWork.EnrollmentRepository.Get(studentId, courseId);
    if (enrollment == null)
    {
      return false;
    }
    return true;
  }

  public bool Add(Enrollment enrollment)
  {
    unitOfWork.EnrollmentRepository.Add(enrollment);
    return unitOfWork.SaveChanges() != 0;
  }

  public bool RemoveById(int studentId, int courseId)
  {
       var enrollment = unitOfWork.EnrollmentRepository.Get(studentId,courseId);
    if (enrollment == null)
      return false;
     unitOfWork.EnrollmentRepository.Remove(enrollment);
    return unitOfWork.SaveChanges() != 0;
  }
}
