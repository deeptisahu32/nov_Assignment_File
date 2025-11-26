using Moq;

namespace MOQAssignment
{
    public class Customer1
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
    }

    // --- Repository Interface ---
    public interface ICustomerRepository1
    {
        Customer GetCustomerById(int id);
    }

    public class CustomerService1
    {
        private readonly ICustomerRepository _repo;

        public CustomerService1(ICustomerRepository repo)
        {
            _repo = repo;
        }

        public string GetCustomerName(int id)
        {
            var customer = _repo.GetCustomerById(id); // yahan exception bubble up karega
            return customer?.Name ?? "Unknown";
        }
    }

    public class CustomerApp1
    {
   

      [Test]
       public void Test1()
       {

            var mockRepo = new Mock<ICustomerRepository>();
            mockRepo
                .Setup(r => r.GetCustomerById(-1))
                .Throws(new ArgumentException("Invalid customer id"));

            var service = new CustomerService(mockRepo.Object);

            // Act & Assert: verify that service also throws
            var ex = Assert.Throws<ArgumentException>(() => service.GetCustomerName(-1));
            Assert.That(ex.Message, Does.Contain("Invalid customer id"));

            // Optional: verify the repo was called
            mockRepo.Verify(r => r.GetCustomerById(-1), Times.Once);

        }
    }
}
