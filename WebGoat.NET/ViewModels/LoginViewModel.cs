using System.ComponentModel.DataAnnotations;
using System;

#pragma warning disable CS8618 // Non-nullable field is uninitialized. Consider declaring as nullable.
namespace WebGoatCore.ViewModels
{
    public class LoginViewModel
    {
        public string _password { get; set; }

        [Display(Name = "User Name")]
        [Required(ErrorMessage = "Please enter your username")]
        public string Username { get; set; }


        [Display(Name = "Password")]
        [Required(ErrorMessage = "Please enter your password")]
        [DataType(DataType.Password)]
        public string Password
        {
            get => _password ?? string.Empty;
            set => _password = value;
        }

        public string ConsumePassword()
        {
            if (_password == null)
                throw new InvalidOperationException("Password has already been consumed.");

            string password = _password;
            _password = null;
            return password;
        }

        [Display(Name = "Remember me")]
        public bool RememberMe { get; set; }

        public string? ReturnUrl { get; set; }
    }
}
