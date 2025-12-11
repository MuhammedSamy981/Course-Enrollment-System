using DataLayer.Repositories;

namespace DataLayer.UnitOfWork;
public interface IUnitOfWork
{
  IStudentRepository StudentRepository { get; }

  ICourseRepository CourseRepository { get; }

  IEnrollmentRepository EnrollmentRepository { get; }

  int SaveChanges();

}