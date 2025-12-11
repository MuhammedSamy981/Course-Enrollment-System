
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DataLayer.Models;
public class Enrollment
{

  [ForeignKey("StudentId")]
  public int StudentId { get; set; }

  public Student? Student { get; set; }

  [ForeignKey("CourseId")]
  public int CourseId { get; set; } 

  public Course? Course { get; set; }
}
