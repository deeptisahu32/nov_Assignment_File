using Moq;

namespace MOQAssignment
{

    public interface IConfig
    {
        string Environment { get; set; }
    }

    public class ConfigChecker
    {
        private readonly IConfig _config;

        public ConfigChecker(IConfig config)
        {
            _config = config;
        }

        public bool IsProduction()
        {
            // Property usage we want to verify
            return _config.Environment == "Production";
        }
    }

    public class Configtesting
    {
       

        [Test]
        public void Test1()
        {

            // Arrange: mock IConfig
            var mockConfig = new Mock<IConfig>();

            // Set Environment = "Production"
            mockConfig
                .SetupGet(c => c.Environment)
                .Returns("Production");

            var checker = new ConfigChecker(mockConfig.Object);

            // Act
            bool isProd = checker.IsProduction();

            // Assert: class logic returns true
            Assert.IsTrue(isProd);

            // Verify: Environment property was accessed (used) at least once
            mockConfig.VerifyGet(c => c.Environment, Times.AtLeastOnce);

        }
    }
}


