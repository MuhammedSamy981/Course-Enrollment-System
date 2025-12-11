using System.ComponentModel.DataAnnotations;

namespace DataLayer.Models;
public class Course
{
  public int Id { get; set; }

  public string Title { get; set; } = string.Empty;

  public string? Description { get; set; }

  public int MaximumCapacity { get; set; }

  public ICollection<Enrollment> Enrollments { get; set; } = new HashSet<Enrollment>();

}
