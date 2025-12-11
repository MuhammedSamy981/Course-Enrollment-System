
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;

namespace PresentationLayer.Models;

public class CreateEnrollmentViewModel
{

   [Range(1, int.MaxValue)]
  public int StudentId { get; set; }

   [Range(1, int.MaxValue)]
  public int CourseId { get; set; } 

}