using DataLayer.Models;

namespace BusinessLayer.Services;
public interface IEnrollmentService
{  
   bool CheckExistence(int studentId, int courseId);
  int GetAvailableSlots(int courseId);
   bool Add(Enrollment Enrollment);

}