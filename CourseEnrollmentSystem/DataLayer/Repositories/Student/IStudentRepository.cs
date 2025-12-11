using DataLayer.Models;

namespace DataLayer.Repositories;
public interface IStudentRepository : IGenericRepository<Student>
{
Student? Get(string email);
}