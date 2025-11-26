using Moq;
using System.Collections.Generic;

namespace MOQAssignment
{

    public interface IDataReader
    {
        string ReadLine();
    }
    

    public class LineCollector
    {
        private readonly IDataReader _reader;

        public LineCollector(IDataReader reader)
        {
            _reader = reader;
        }

        // Reads exactly 3 lines and returns them in a list
        public List<string> ReadThreeLines()
        {
            var lines = new List<string>();
            lines.Add(_reader.ReadLine());
            lines.Add(_reader.ReadLine());
            lines.Add(_reader.ReadLine());
            return lines;
        }
    }

    public class LineCollectorTests
    {
        

        [Test]
        public void Test1()
        {

            // Arrange: mock IDataReader
            var mockReader = new Mock<IDataReader>();

            // Setup sequence: consecutive calls return "First", then "Second", then "Third"
            mockReader
                .SetupSequence(r => r.ReadLine())
                .Returns("First")
                .Returns("Second")
                .Returns("Third");

            var collector = new LineCollector(mockReader.Object);

            // Act: read 3 lines
            var lines = collector.ReadThreeLines();

            // Assert: verify content and order
            CollectionAssert.AreEqual(new[] { "First", "Second", "Third" }, lines);

            // Optional: verify method call count is exactly 3
            mockReader.Verify(r => r.ReadLine(), Times.Exactly(3));

        }
    }

}

