using DataLayer.Models;

namespace DataLayer.Repositories;
public interface IEnrollmentRepository:IGenericRepository<Enrollment>
{
     int GetCountByCourseId(int id);
     Enrollment? Get(int studentId, int courseId);
}