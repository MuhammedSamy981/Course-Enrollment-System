using DataLayer.Models;

namespace BusinessLayer.Services;

public interface IEnrollmentService
{
   List<Enrollment> GetAll();
   Enrollment? GetById(int id);
   bool CheckExistence(int studentId, int courseId);
   int GetAvailableSlots(int courseId);
   bool Add(Enrollment Enrollment);
   bool RemoveById(int studentId, int courseId);

}