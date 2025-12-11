
using System.ComponentModel.DataAnnotations;

namespace PresentationLayer.Models;
public class StudentViewModel
{
  public int Id { get; set; } 

  public string FullName { get; set; } = string.Empty;

  public string Email { get; set; } = string.Empty; 

  public DateTime Birthdate { get; set; }
  
  public string NationalIdNo { get; set; } = string.Empty;

  public string PhoneNumber { get; set; } = string.Empty;

  }