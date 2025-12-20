
using DataLayer.Database;
using DataLayer.Models;

namespace DataLayer.Repositories;
public class StudentRepository : GenericRepository<Student>,IStudentRepository
{private readonly ApplicationDbContext applicationDbContext;
  public StudentRepository(ApplicationDbContext applicationDbContext): base(applicationDbContext)
  {
     this.applicationDbContext = applicationDbContext;   
  }

    public Student? Get(string email)
    {
        var student = applicationDbContext.Set<Student>().FirstOrDefault(s => s.Email == email);
        return student;
    }
}