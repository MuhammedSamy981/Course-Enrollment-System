using DataLayer.Models;

namespace DataLayer.Repositories;
public interface ICourseRepository : IGenericRepository<Course>
{
  int GetMaximumCapacityById(int id);
}