using System;
using Xunit;

namespace ChessExample.Tests
{
    public class CheckerBoardPositionTests
    {
        

        [Fact]
        public void Constructor_ValidX_StoresX()
        {
            var pos = new CheckerBoardPosition(1, 1);
            Assert.Equal(1, pos.X);
        }

        [Fact]
        public void Constructor_ValidY_StoresY()
        {
            var pos = new CheckerBoardPosition(1, 1);
            Assert.Equal(1, pos.Y);
        }

        [Fact]
        public void Constructor_XZero_Throws()
        {
            var ex = Assert.Throws<ArgumentOutOfRangeException>(() => new CheckerBoardPosition(0, 1));
            Assert.Equal("x", ex.ParamName);
        }

        [Fact]
        public void Constructor_XNine_Throws()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => new CheckerBoardPosition(9, 1));
        }

        [Fact]
        public void Constructor_YZero_Throws()
        {
            var ex = Assert.Throws<ArgumentOutOfRangeException>(() => new CheckerBoardPosition(1, 0));
            Assert.Equal("y", ex.ParamName);
        }

        [Fact]
        public void Constructor_YNine_Throws()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => new CheckerBoardPosition(1, 9));
        }

        [Fact]
        public void XLetter_ReturnsCorrectChar()
        {
            var pos = new CheckerBoardPosition(1, 1);
            Assert.Equal('A', pos.XLetter);
        }

        [Fact]
        public void XLetter_MaxCoordinate_ReturnsH()
        {
            var pos = new CheckerBoardPosition(8, 1);
            Assert.Equal('H', pos.XLetter);
        }

        [Fact]
        public void ToString_ReturnsCorrectFormat()
        {
            var pos = new CheckerBoardPosition(4, 5);
            Assert.Equal("D5", pos.ToString());
        }

        [Fact]
        public void Parse_ValidString_ReturnsPosition()
        {
            var result = CheckerBoardPosition.Parse("A1", null);
            Assert.Equal(1, result.X);
            Assert.Equal(1, result.Y);
        }

        [Fact]
        public void Parse_InvalidString_ThrowsFormatException()
        {
            var ex = Assert.Throws<FormatException>(() => CheckerBoardPosition.Parse("Z9", null));
            Assert.Contains("Invalid CheckerBoardPosition: Z9", ex.Message);
        }

        [Fact]
        public void Parse_TooLongString_ThrowsFormatException()
        {
            Assert.Throws<FormatException>(() => CheckerBoardPosition.Parse("A1X", null));
        }

        [Fact]
        public void Parse_TooShortString_ThrowsFormatException()
        {
            Assert.Throws<FormatException>(() => CheckerBoardPosition.Parse("", null));
        }

        [Fact]
        public void Parse_NullString_ThrowsFormatException()
        {
            Assert.Throws<FormatException>(() => CheckerBoardPosition.Parse(null!, null));
        }


        [Fact]
        public void TryParse_ValidString_ReturnsTrue()
        {
            bool success = CheckerBoardPosition.TryParse("H8", null, out var result);
            Assert.True(success);
            Assert.NotNull(result);
            Assert.Equal(8, result.X);
            Assert.Equal(8, result.Y);
        }

        [Fact]
        public void TryParse_ValidString_OutputCreated()
        {
            CheckerBoardPosition.TryParse("D4", null, out var result);
            Assert.Equal(4, result!.X);
            Assert.Equal(4, result.Y);
        }

        [Fact]
        public void TryParse_LowercaseX_ReturnsFalse()
        {
            bool success = CheckerBoardPosition.TryParse("a1", null, out var result);
            Assert.False(success);
            Assert.Null(result);
        }

        [Fact]
        public void TryParse_XOutOfRange_ReturnsFalse()
        {
            bool success = CheckerBoardPosition.TryParse("I1", null, out var result);
            Assert.False(success);
            Assert.Null(result);
        }

        [Fact]
        public void TryParse_YOutOfRange_ReturnsFalse()
        {
            bool success = CheckerBoardPosition.TryParse("A9", null, out var result);
            Assert.False(success);
            Assert.Null(result);
        }

        [Fact]
        public void TryParse_YZero_ReturnsFalse()
        {
            bool success = CheckerBoardPosition.TryParse("A0", null, out var result);
            Assert.False(success);
            Assert.Null(result);
        }

        [Fact]
        public void TryParse_Null_ReturnsFalse()
        {
            bool success = CheckerBoardPosition.TryParse(null, null, out var result);
            Assert.False(success);
            Assert.Null(result);
        }

        [Fact]
        public void TryParse_EmptyString_ReturnsFalse()
        {
            bool success = CheckerBoardPosition.TryParse("", null, out var result);
            Assert.False(success);
            Assert.Null(result);
        }
    }
}