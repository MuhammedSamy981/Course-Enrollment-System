using DataLayer.Database;
using DataLayer.Models;

namespace DataLayer.Repositories;
public class EnrollmentRepository : GenericRepository<Enrollment>,IEnrollmentRepository
{
     private readonly ApplicationDbContext applicationDbContext;
    public EnrollmentRepository(ApplicationDbContext applicationDbContext) : base(applicationDbContext)
    {
      this.applicationDbContext = applicationDbContext;   
    }

      public int GetCountByCourseId(int id)
  {
    return applicationDbContext.Set<Enrollment>().Where(e => e.CourseId == id).Count();
  }

    public Enrollment? Get(int studentId, int courseId)
    {
        var rating = applicationDbContext.Set<Enrollment>().FirstOrDefault(e => e.StudentId == studentId && e.CourseId == courseId);
        return rating;
    }
}