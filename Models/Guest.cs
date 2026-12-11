using System.ComponentModel.DataAnnotations;
namespace AspDotNetCoreMvcCRUD.Models;
public class Guest{
    public int Id{get;set;}

    [Required(ErrorMessage="Name is Required!")]
    [StringLength(100)]
    public string Name{get;set;} = string.Empty;

    [Required(ErrorMessage="Enter the Email")]
    [EmailAddress(ErrorMessage="Enter the Valid Email")]
    [StringLength(150)]
    public string Email{get;set;} = string.Empty;

    [Required(ErrorMessage="Enter the Date of Birth")]
    [DisplayFormat(DataFormatString="{0:yyyy-MM-dd}", ApplyFormatInEditMode=true)]
    [DataType(DataType.Date)]
    [Display(Name="Date of Birth!")]
    public DateTime DOB{get;set;}
}