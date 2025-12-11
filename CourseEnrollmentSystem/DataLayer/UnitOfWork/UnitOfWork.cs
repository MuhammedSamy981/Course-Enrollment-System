using DataLayer.Database;
using DataLayer.Repositories;

namespace DataLayer.UnitOfWork;
public class UnitOfWork : IUnitOfWork
{
  private readonly ApplicationDbContext applicationDbContext;

  public IStudentRepository StudentRepository { get; }

  public ICourseRepository CourseRepository { get; }

  public IEnrollmentRepository EnrollmentRepository { get; }

  

  public UnitOfWork(
    ApplicationDbContext applicationDbContext,
    IStudentRepository studentRepository,
    ICourseRepository courseRepository,
    IEnrollmentRepository enrollmentRepository
    )
  {
     this.applicationDbContext = applicationDbContext;
     StudentRepository = studentRepository;
     CourseRepository = courseRepository;
     EnrollmentRepository = enrollmentRepository;
     
  }

  public int SaveChanges() => applicationDbContext.SaveChanges();

}