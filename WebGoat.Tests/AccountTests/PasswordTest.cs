
using System;
using WebGoatCore.Security;
using Xunit;

namespace WebGoat.Tests
{
    public class PasswordTests
    {
        private readonly CommonPasswordChecker _checker = new();

        [Fact]
        public void Constructor_ShouldRejectEmptyPassword()
        {
            Assert.Throws<ArgumentException>(() => new Password("", _checker));
        }

        [Fact]
        public void Constructor_ShouldRejectNullPassword()
        {
            Assert.Throws<ArgumentException>(() => new Password(null!, _checker));
        }

        [Fact]
        public void Constructor_ShouldRejectPasswordShorterThan12Characters()
        {
            string password = "Abc12345678";
            Assert.Throws<ArgumentException>(() => new Password(password, _checker));
        }

        [Fact]
        public void Constructor_ShouldAcceptPasswordWith12Characters()
        {
            string password = "Qx7!mK2@pL9#"; // 12 chars
            var result = new Password(password, _checker);
            Assert.Equal(password, result.GetPassword());
        }

        [Fact]
        public void Constructor_ShouldAcceptPasswordWith128Characters()
        {
            string password = new string('A', 128);

            var result = new Password(password, _checker);

            Assert.Equal(password, result.GetPassword());
        }

        [Fact]
        public void Constructor_ShouldRejectPasswordLongerThan128Characters()
        {
            string password = new string('A', 129);

            Assert.Throws<ArgumentException>(() =>
                new Password(password, _checker));
        }

        [Theory]
        [InlineData("prettyprincess")]
        [InlineData("together4ever")]
        [InlineData("butterfingers")]
        [InlineData("vivelavidaloca")]
        [InlineData("emilystrange")]
        [InlineData("teamomauricio")]
        [InlineData("chocolategirl")]
        public void Constructor_ShouldRejectCommonPasswords(string password)
        {
            Assert.Throws<ArgumentException>(() => new Password(password, _checker));
        }

        [Fact]
        public void GetPassword_ShouldReturnOriginalPassword()
        {
            string password = "Qx7!mK2@pL9#";
            var result = new Password(password, _checker);
            Assert.Equal(password, result.GetPassword());
        }
    }
}
