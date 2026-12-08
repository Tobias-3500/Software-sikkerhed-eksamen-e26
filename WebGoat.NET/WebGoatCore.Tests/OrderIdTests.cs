using System;
using Xunit;
using WebGoatCore.Domain;


namespace WebGoatCore.Tests
{
    public class OrderIdTests
    {
        [Fact]
        public void OrderId_PositiveValue_DoesNotThrowException()
        {
            // Arrange
            int validOrderId = 10248;

            // Act
            var exception = Record.Exception(() => new OrderId(validOrderId));

            // Assert
            Assert.Null(exception);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        [InlineData(-10)]
        public void OrderId_ZeroOrNegativeValue_ThrowsArgumentOutOfRangeException(int invalidOrderId)
        {
            // Arrange & Act & Assert
            Assert.Throws<ArgumentOutOfRangeException>(() => new OrderId(invalidOrderId));
        }
    }
}