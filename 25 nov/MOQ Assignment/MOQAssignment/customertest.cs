using Moq;

namespace MOQAssignment
{
    public class Customer
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
    }

    // --- Repository Interface ---
    public interface ICustomerRepository
    {
        Customer GetCustomerById(int id);
    }
    public class CustomerService
    {
            private readonly ICustomerRepository _repo;

            public CustomerService(ICustomerRepository repo)
            {
                _repo = repo;
            }

            public string GetCustomerName(int id)
            {
                var customer = _repo.GetCustomerById(id);
                return customer?.Name ?? "Unknown";
            }
    }

    public class CustomerServiceTests
    {
        [Test]
        public void Test1()
        {

            var mockRepo = new Mock<ICustomerRepository>();

            mockRepo.Setup(r => r.GetCustomerById(1)).Returns(new Customer { Id = 1, Name = "John" });


            // Inject mock into service
            var service = new CustomerService(mockRepo.Object);

            // Act
            var name = service.GetCustomerName(1);

            // Assert
            Assert.AreEqual("John", name);

            // Optional: Verify the repo was called exactly once with id=1
            mockRepo.Verify(r => r.GetCustomerById(1), Times.Once);

        }
    }

    
}
