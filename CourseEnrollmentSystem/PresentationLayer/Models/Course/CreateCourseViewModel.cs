
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;

namespace PresentationLayer.Models;
public class CreateCourseViewModel
{
    public int Id { get; set; }

  [Required]
  public string Title { get; set; } = string.Empty;

  public string? Description { get; set; }

[Required]
  public int MaximumCapacity { get; set; }
}
