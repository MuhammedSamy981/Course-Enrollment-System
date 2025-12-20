using System.ComponentModel.DataAnnotations;

namespace PresentationLayer.Models;
public class EnrollmentViewModel
{
    public int StudentId { get; set; }
  public int CourseId { get; set; } 
    public string StudentFullName { get; set; } = string.Empty;
  public string CourseTitle { get; set; } = string.Empty;

}
