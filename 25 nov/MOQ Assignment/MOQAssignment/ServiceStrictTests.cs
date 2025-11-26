
using Moq;
using NUnit.Framework;


namespace MOQAssignment
{

    public interface IService
    {
        void Config();
        void Run(string job);
    }

    public class ServiceStrictTests
    {
       
        [Test]
        public void Test1()
        {

            // Arrange: create a STRICT mock
            var mockService = new Mock<IService>(MockBehavior.Strict);

            // Setup ONLY one method (Config)
            mockService.Setup(s => s.Config());

            // Act: calling the setup method works fine
            mockService.Object.Config();

            // Act & Assert: calling an UNSETUP method should throw MockException
            var ex = Assert.Throws<MockException>(() => mockService.Object.Run("DailyJob"));

            // Optional: check exception message contains method name
            Assert.That(ex!.Message, Does.Contain("IService.Run"));
        }

        [Test]
        public void StrictMock_Should_Pass_When_All_Calls_Are_Setup()
        {
            var mockService = new Mock<IService>(MockBehavior.Strict);

            // Setup both methods correctly
            mockService.Setup(s => s.Config());
            mockService.Setup(s => s.Run(It.IsAny<string>()));

            // Act: both calls succeed
            mockService.Object.Config();
            mockService.Object.Run("DailyJob");

            // Assert: verify calls were made
            mockService.Verify(s => s.Config(), Times.Once);
            mockService.Verify(s => s.Run("DailyJob"), Times.Once);

        }
    }

}

