using Moq;
using System.Collections.Generic;

namespace MOQAssignment
{


    public interface IDiscountService
    {
        decimal ApplyDiscount(decimal amount);
    }

    public class DiscountServiceTests
    {

        [Test]
        public void Test1()
        {

            // Arrange
            var mockDiscount = new Mock<IDiscountService>();

            // Setup: for ANY decimal input, return 90% of it
            mockDiscount
                .Setup(d => d.ApplyDiscount(It.IsAny<decimal>()))
                .Returns((decimal amount) => amount * 0.9m);

            // Act
            var result = mockDiscount.Object.ApplyDiscount(100m);

            // Assert
            Assert.AreEqual(90m, result);


            // Optional: verify it was called once with any decimal
            mockDiscount.Verify(d => d.ApplyDiscount(It.IsAny<decimal>()), Times.Once);

            // Optional: verify it was called with a specific value (100)
            mockDiscount.Verify(d => d.ApplyDiscount(100m), Times.Once);
        }
    }
}



