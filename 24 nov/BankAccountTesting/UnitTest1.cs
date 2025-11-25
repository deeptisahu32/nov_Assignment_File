namespace BankAccountTesting
{
    public class BankTests
    {
        // Question 1
        [Test]
        public void OpeningBalance()
        {

            // Arrange
            decimal openingBalance = 500;

            // Act
            var account = new BankAccount(openingBalance);

            // Assert
            Assert.AreEqual(500, account.Balance);
        }

        //Question 2

        [Test]
        public void Test_Deposit_Method()
        {
            // Arrange
            var account = new BankAccount(1000);

            // Act
            account.DepositAmount(200);

            // Assert
            Assert.AreEqual(1200, account.Balance);
        }

        //Question 3

        [Test]
        public void Test_Withdraw_Method()
        {
            // Arrange
            var account = new BankAccount(500);

            // Act
            account.Withdraw(300);

            // Assert
            Assert.AreEqual(200, account.Balance);
        }

        //Question 4

        [Test]
        [TestCase(100, 50, 150)]
        [TestCase(0, 100, 100)]
        [TestCase(500, 0, 500)]
        public void TestCase_Attribute(decimal opening, decimal deposit, decimal expected)
        {

            // Arrange
            var account = new BankAccount(opening);

            // Act
            account.DepositAmount(deposit);

            // Assert
            Assert.AreEqual(expected, account.Balance);

        }

        //Question 5
        [Test]
        public void Transaction_History_count()
        {

            // Arrange
            var account = new BankAccount(0m);

            // Act
            account.Deposit(100m);
            account.Deposit(50m);

            // Assert
            Assert.That(account.History.Count, Is.EqualTo(2));


            // Optional: verify entries content
            Assert.That(account.History[0], Is.EqualTo("Deposit 100"));
            Assert.That(account.History[1], Is.EqualTo("Deposit 50"));


        }

        //Question 6     
            public static IEnumerable<object[]> WithdrawalCases()
            {
               yield return new object[] { 1000m, 200m, 800m };
               yield return new object[] { 500m, 100m, 400m };
               yield return new object[] { 250m, 50m, 200m };
            }
        [Test]
        [TestCaseSource(nameof(WithdrawalCases))]
        public void UsingTestSource(decimal opening, decimal withdraw, decimal expected)
        {

            // Arrange
            var account = new BankAccount(opening);

            // Act
            account.Withdraw(withdraw);

            // Assert
            Assert.That(account.Balance, Is.EqualTo(expected));

        }

        //Question 7
        [Test]
        [TestCase(-1)]
        [TestCase(-100)]
        [TestCase(0)]
        public void NegativeAmount(decimal amount)
        {
            var account = new BankAccount(50m);
            var ex = Assert.Throws<ArgumentException>(() => account.Deposit(amount));
            Assert.That(ex!.Message, Does.Contain("positive"));
        }

        //Question 8
        [Test]
        [TestCase(500, 600)]   // amount > balance
        [TestCase(0, 1)]       // zero balance, positive withdraw
        [TestCase(100, 1000)]  // much greater than balance
        public void Balance_Should_Never_Become_Negative(decimal opening, decimal withdraw)
        {

            var account = new BankAccount(opening);

            var ex = Assert.Throws<InvalidOperationException>(() => account.Withdraw(withdraw));

            Assert.Multiple(() =>
            {
                Assert.That(ex!.Message, Does.Contain("Insufficient").IgnoreCase);
                Assert.That(account.Balance, Is.EqualTo(opening));
            });

        }

        //Question 9
        [Test]
        public void Test_Interest_Calculation()
        {

            // Arrange
            var account = new BankAccount(1000m);

            // Act
            account.ApplyInterest(0.05m); // 5% interest

            // Assert
            Assert.AreEqual(1050m, account.Balance);

        }
    }


}