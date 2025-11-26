using Moq;

namespace MOQAssignment 
{

    public interface IParser
    {
        bool TryParse(string input, out int number);
    }

    public class ParserTests
    {
       

        [Test]
        public void Test1()
        {

            // Arrange
            var mockParser = new Mock<IParser>();

            // Moq pattern for 'out' parameter:
            // Declare the exact out value you want to be returned
            int outNumber = 123;

            // Setup: when input is "123", return true and set out to 123
            mockParser.Setup(p => p.TryParse("123", out outNumber)).Returns(true);

            // Act
            int resultNumber; // this will be set by the mocked method
            bool success = mockParser.Object.TryParse("123", out resultNumber);

            // Assert
            Assert.IsTrue(success);
            Assert.AreEqual(123, resultNumber);

            // Verify the method was called once with "123"
            mockParser.Verify(p => p.TryParse("123", out It.Ref<int>.IsAny), Times.Once);


        }
    }
}


