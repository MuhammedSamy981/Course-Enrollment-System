using DataLayer.Database;
using DataLayer.Models;
using Microsoft.EntityFrameworkCore;

namespace DataLayer.Repositories;
public class EnrollmentRepository : GenericRepository<Enrollment>,IEnrollmentRepository
{
     private readonly ApplicationDbContext applicationDbContext;
    public EnrollmentRepository(ApplicationDbContext applicationDbContext) : base(applicationDbContext)
    {
      this.applicationDbContext = applicationDbContext;   
    }

        public new List<Enrollment> GetAll()
    {
        return applicationDbContext.Set<Enrollment>().Include(e => e.Student).Include(e => e.Course)
        .AsNoTracking().ToList();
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