
using System;
using System.ComponentModel.DataAnnotations;

namespace WebGoatCore.ViewModels
{
    public class RegisterViewModel
    {
        private string? _password;

        [Display(Name = "User Name")]
        [Required(ErrorMessage = "Please enter your user name")]
        public string Username { get; set; } = string.Empty;

        [Display(Name = "E-mail")]
        [Required(ErrorMessage = "Please enter your company email")]
        [DataType(DataType.EmailAddress)]
        public string Email { get; set; } = string.Empty;

        [Display(Name = "Company Name")]
        [Required(ErrorMessage = "Please enter your company name")]
        public string CompanyName { get; set; } = string.Empty;

        [Display(Name = "Password")]
        [Required(ErrorMessage = "Please enter your password")]
        [DataType(DataType.Password)]
        public string Password
        {
            private get => _password ?? string.Empty;
            set => _password = value;
        }

        [Display(Name = "Confirm Password")]
        [Required(ErrorMessage = "Please confirm your password")]
        [DataType(DataType.Password)]
        [Compare(nameof(Password),
            ErrorMessage = "The password and confirmation password do not match")]
        public string ConfirmedPassword { get; set; } = string.Empty;

        public string ConsumePassword()
        {
            if (_password == null)
                throw new InvalidOperationException("Password has already been consumed.");

            string password = _password;
            _password = null;

            return password;
        }

        [Display(Name = "Address")]
        public string? Address { get; set; }

        [Display(Name = "City")]
        public string? City { get; set; }

        [Display(Name = "Region/State")]
        public string? Region { get; set; }

        [Display(Name = "Postal Code")]
        [DataType(DataType.PostalCode)]
        public string? PostalCode { get; set; }

        [Display(Name = "Country")]
        public string? Country { get; set; }
    }
}
