
using System;
using WebGoatCore.ViewModels;
using Xunit;

namespace WebGoat.Tests.Models
{
    public class RegisterViewModelTests
    {
        [Fact]
        public void ConsumePassword_FirstCall_ReturnsPassword()
        {
            var model = new RegisterViewModel
            {
                Password = "ExamplePassword123!"
            };

            var password = model.ConsumePassword();

            Assert.Equal("ExamplePassword123!", password);
        }

        [Fact]
        public void ConsumePassword_SecondCall_ThrowsException()
        {
            var model = new RegisterViewModel
            {
                Password = "ExamplePassword123!"
            };

            model.ConsumePassword();

            Assert.Throws<InvalidOperationException>(
                () => model.ConsumePassword());
        }

        [Fact]
        public void ConsumeOldPassword_ReturnsPasswordOnlyOnce()
        {
            var model = new ChangePasswordViewModel
            {
                OldPassword = "OldPassword123!"
            };

            Assert.Equal("OldPassword123!", model.ConsumeOldPassword());

            Assert.Throws<InvalidOperationException>(
                () => model.ConsumeOldPassword());
        }

        [Fact]
        public void ConsumeNewPassword_ReturnsPasswordOnlyOnce()
        {
            var model = new ChangePasswordViewModel
            {
                NewPassword = "NewPassword123!"
            };

            Assert.Equal("NewPassword123!", model.ConsumeNewPassword());

            Assert.Throws<InvalidOperationException>(
                () => model.ConsumeNewPassword());
        }
    }
}
