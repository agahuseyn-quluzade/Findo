using System.ComponentModel.DataAnnotations;

namespace FindoMVC.Areas.Admin.ViewModels
{
    public class AdminLoginVM
    {
        [Required]
        public string Username { get; set; }

        [Required]
        [DataType(DataType.Password)]
        public string Password { get; set; }
    }
}

