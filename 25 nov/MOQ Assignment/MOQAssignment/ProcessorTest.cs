using Moq;
using System.Diagnostics;

namespace MOQAssignment
{
    public interface ILogger
    {
        void Log(string message);
    }

    public class Processors
    {
        private readonly ILogger _logger;

        public Processors(ILogger logger)
        {
            _logger = logger;
        }

        public void Process()
        {
            _logger.Log("Start");
            _logger.Log("Processing");
            _logger.Log("End");
        }
    }

    public class ProcessorTest
    {

        [Test]
        public void Test1()
        {

            // Arrange
            var mockLogger = new Mock<ILogger>();
            var processor = new Processors(mockLogger.Object);

            // Act
            processor.Process();

            // Assert: Log called exactly 3 times (any message)
            mockLogger.Verify(l => l.Log(It.IsAny<string>()), Times.Exactly(3));

            // Optional: Verify each specific message was logged exactly once
            mockLogger.Verify(l => l.Log("Start"), Times.Once);
            mockLogger.Verify(l => l.Log("Processing"), Times.Once);
            mockLogger.Verify(l => l.Log("End"), Times.Once);


            // Optional: Ensure no other calls were made
            mockLogger.VerifyNoOtherCalls();

        }
    }

}

