using System.ComponentModel.DataAnnotations;
namespace HotelManagement.Models;
public class Guest{
    public int Id{get;set;}

    [Required(ErrorMessage="Enter the Name!")]
    [StringLength(100)]
    public string Name{get;set;} = string.Empty;

    [Required(ErrorMessage="Enter the Email!")]
    [EmailAddress(ErrorMessage="Enter a valid Email!")]
    [StringLength(150)]
    public string Email{get;set;} = string.Empty;

    [Required(ErrorMessage="Enter the Date!")]
    [DataType(DataType.Date)]
    [DisplayFormat(DataFormatString="{0:YYYY-MM-DD}", ApplyFormatInEditMode=true)]
    [Display(Name="Date of Birth")]
    public DateTime DOB{get;set;}
}