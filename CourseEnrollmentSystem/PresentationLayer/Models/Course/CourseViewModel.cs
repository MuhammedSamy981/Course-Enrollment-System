using System.ComponentModel.DataAnnotations;

namespace PresentationLayer.Models;
public class CourseViewModel
{
  public int Id { get; set; }
  public string Title { get; set; } = string.Empty;

  public string Description { get; set; } = string.Empty;
  public int MaximumCapacity { get; set; }
}
