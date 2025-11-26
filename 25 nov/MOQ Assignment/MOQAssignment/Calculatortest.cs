using Moq;

namespace MOQAssignment
{

    public interface ICalculator
    {
        int Add(int a, int b);
    }

    public class Tests
    {

        [Test]
        public void Test1()
        {

            var mockCalculator = new Mock<ICalculator>();

            mockCalculator.Setup(c => c.Add(2, 3)).Returns(5);


            var result = mockCalculator.Object.Add(2, 3);

            Assert.AreEqual(5, result);

            mockCalculator.Verify(c => c.Add(2, 3), Times.Once);

        }
    }
}