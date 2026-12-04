
using System;
using WebGoatCore.Models;
using Xunit;

namespace WebGoat.Tests.Models
{
    public class CommentTests
    {
        [Fact]
        public void Constructor_ValidComment_CreatesComment()
        {
            const string input = "This is a valid comment!";
            var comment = new Comment(input);
            Assert.Equal(input, comment.GetComment());
        }

        [Fact]
        public void Constructor_NullComment_ThrowsArgumentException()
        {
            var exception = Assert.Throws<ArgumentException>(() => new Comment(null));
            Assert.Equal("comment", exception.ParamName);
            Assert.Equal("Comment cannot be empty.", exception.Message.Split(" (Parameter")[0]);
        }

        [Fact]
        public void Constructor_EmptyComment_ThrowsArgumentException()
        {
            Assert.Throws<ArgumentException>(() => new Comment(""));
        }

        [Fact]
        public void Constructor_WhitespaceOnlyComment_IsAccepted()
        {
            const string input = "   ";
            var comment = new Comment(input);
            Assert.Equal(input, comment.GetComment());
        }

        [Fact]
        public void Constructor_CommentExceeding256Characters_ThrowsArgumentException()
        {
            var input = new string('a', 257);
            var exception = Assert.Throws<ArgumentException>(() => new Comment(input));
            Assert.Contains("exceeds maximum length", exception.Message);
        }

        [Fact]
        public void Constructor_CommentWithExactly256Characters_IsAccepted()
        {
            var input = new string('a', 256);
            var comment = new Comment(input);
            Assert.Equal(input, comment.GetComment());
        }

        [Theory]
        [InlineData("<script>alert(1)</script>")]
        [InlineData("Hello <world>")]
        [InlineData("Comment with = sign")]
        public void Constructor_InvalidCharacters_ThrowsArgumentException(string input)
        {
            Assert.Throws<ArgumentException>(() => new Comment(input));
        }

        [Theory]
        [InlineData("Visit https://example.com")]
        [InlineData("Visit http://example.com")]
        [InlineData("Visit www.example.com")]
        [InlineData("Visit example.com")]
        [InlineData("WWW.EXAMPLE.COM")]
        public void Constructor_CommentContainingLink_ThrowsArgumentException(string input)
        {
            var exception = Assert.Throws<ArgumentException>(() => new Comment(input));
            Assert.Contains("must not contain links", exception.Message);
        }

        [Theory]
        [InlineData("This is a normal comment.")]
        [InlineData("I really like this product!")]
        [InlineData("The product costs 100 kroner.")]
        [InlineData("ÆØÅ æøå")]
        [InlineData("This is a comment (with punctuation)!")]
        public void Constructor_ValidCharacters_AcceptsComment(string input)
        {
            var comment = new Comment(input);
            Assert.Equal(input, comment.GetComment());
        }
    }
}
