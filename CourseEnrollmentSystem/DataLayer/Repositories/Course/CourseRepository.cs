using DataLayer.Database;
using DataLayer.Models;

namespace DataLayer.Repositories;

public class CourseRepository : GenericRepository<Course>,ICourseRepository
{ 
  private readonly ApplicationDbContext applicationDbContext;

  public CourseRepository(ApplicationDbContext applicationDbContext): base(applicationDbContext)
  {
 this.applicationDbContext = applicationDbContext;   
  }
    

      public int GetMaximumCapacityById(int id)
  {
    var course=applicationDbContext.Set<Course>().Find(id);
    return course!.MaximumCapacity;
  }

}