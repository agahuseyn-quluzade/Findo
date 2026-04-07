using System.ComponentModel.DataAnnotations;


namespace FindoMVC.Areas.Admin.Models
{
    

    public class ChangePasswordVM
    {
        [Required]
        [DataType(DataType.Password)]
        public string CurrentPassword { get; set; }

        [Required]
        [DataType(DataType.Password)]
        public string NewPassword { get; set; }

        [Required]
        [DataType(DataType.Password)]
        [Compare(nameof(NewPassword), ErrorMessage = "Şifrələr eyni deyil")]
        public string ConfirmPassword { get; set; }
    }

}
