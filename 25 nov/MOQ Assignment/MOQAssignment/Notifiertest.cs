using Moq;

namespace MOQAssignment
{

    public interface INotifier
    {
        void Notify(string message);
    }

    public class Notifiertest
    {
        

        [Test]
        public void Test1()
        {

            // Arrange
            var mockNotifier = new Mock<INotifier>();
            string? capturedMessage = null;

            // Setup Notify to capture the message passed in
            mockNotifier
                .Setup(n => n.Notify(It.IsAny<string>()))
                .Callback<string>(msg => capturedMessage = msg);

            // Act
            mockNotifier.Object.Notify("Hello, Deepti!");

            // Assert: the callback stored the message
            Assert.AreEqual("Hello, Deepti!", capturedMessage);


            // Optional: verify Notify was called exactly once with the same message
            mockNotifier.Verify(n => n.Notify("Hello, Deepti!"), Times.Once);

        }
    }
}


