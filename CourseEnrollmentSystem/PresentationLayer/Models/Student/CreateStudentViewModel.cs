
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;

namespace PresentationLayer.Models;
public class CreateStudentViewModel
{  
  public int Id { get; set; } 

  [Required]
  public string FullName { get; set; } = string.Empty;

  [Required]
  [RegularExpression("[a-zA-Z0-9_]+@[a-zA-Z_]+.[a-zA-Z]{3,4}")]
  public string Email { get; set; } = string.Empty;
  
  [Required]
  [DataType(DataType.Date)]
  public DateTime Birthdate { get; set; }


  [Required]
  [RegularExpression("[0-9]{14}")]
  public string NationalIdNo { get; set; } = string.Empty;

  [DataType(DataType.PhoneNumber)]
  //[MaxLength(11)]
  [RegularExpression("[0-9]{11}")]
  public string? PhoneNumber { get; set; } = string.Empty;

}