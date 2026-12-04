using System;
using System.ComponentModel.DataAnnotations;

namespace WebGoatCore.ViewModels
{
    public class ChangePasswordViewModel
    {
        private string? _oldPassword;
        private string? _newPassword;

        [Display(Name = "Old Password")]
        [Required(ErrorMessage = "Password is required.")]
        [DataType(DataType.Password)]
        public string OldPassword
        {
            private get => _oldPassword ?? string.Empty;
            set => _oldPassword = value;
        }

        [Display(Name = "New Password")]
        [Required(ErrorMessage = "New Password is required.")]
        [DataType(DataType.Password)]
        public string NewPassword
        {
            private get => _newPassword ?? string.Empty;
            set => _newPassword = value;
        }

        [Display(Name = "Confirm New Password")]
        [Required(ErrorMessage = "You must confirm your new password.")]
        [DataType(DataType.Password)]
        [Compare(nameof(NewPassword),
            ErrorMessage = "The password and confirmation password do not match")]
        public string ConfirmedNewPassword { get; set; } = string.Empty;

        public string ConsumeOldPassword()
        {
            if (_oldPassword == null)
                throw new InvalidOperationException(
                    "Old password has already been consumed or was not provided.");

            string password = _oldPassword;
            _oldPassword = null;

            return password;
        }

        public string ConsumeNewPassword()
        {
            if (_newPassword == null)
                throw new InvalidOperationException(
                    "New password has already been consumed or was not provided.");

            string password = _newPassword;
            _newPassword = null;

            return password;
        }
    }
}