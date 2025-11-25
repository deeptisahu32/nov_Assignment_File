namespace Test_Assignment
{
    public class Tests
    {

        // Test of Question 1

        [Test]
        [TestCase(2,4)]

        [TestCase(0, 0)]
        [TestCase(-3, 9)]
        [TestCase(5, 25)]


        public void Sqaure_ShouldreturnCorrectSum(int a,int c)
        {
            Calculator ob=new Calculator();
            int result=ob.Square(a);
            Assert.AreEqual(c,result);
        }

        // Test of Question 2

        [Test]
        public void TestofString()
        {

            string input = "hello";

            StringHelper ob1 =new StringHelper();
            string result = ob1.ToUpper(input);

            Assert.AreEqual("HELLO",result);
            Assert.AreEqual(5, result.Length);
            Assert.AreEqual('H', result[0]);

        }

        // Test of Question 3

        [Test]
        [TestCase(2,2,4)]
        [TestCase(-3,-3,9)]
        [TestCase(3,-2,-6)]
        public void TestofMul(int a,int b,int c)
        {
            Parameterized_Mul parameterized_Mul = new Parameterized_Mul();
            int result=parameterized_Mul.Mul(a, b);
            Assert.AreEqual(c, result);
        }

        // Test of Question 4
        [Test]
        [TestCase(-1,"Invalid Age")]
        public void TestOfStudent(int age,string message)
        {

            StudentService studentService = new StudentService();

            var ex = Assert.Throws<ArgumentException>(() => studentService.ValidateAge(age));

            Assert.AreEqual(message,ex.Message);
        }

        // Test of Question 6
        [Test]
        public void TestOfCollection()
        {
            CollectionAssertions collectionAssertions = new CollectionAssertions();
            var result=collectionAssertions.GetEvennumber();
            Assert.AreEqual(4, result.Count);
            Assert.AreEqual(result.OrderBy(n => n).ToList(), result);
            Assert.IsTrue(result.All(n=>n%2==0));
        }

        //Test of Question 7
        [Test]
        public void string_method()
        {
            string s = "NUnitFramework";

            String_Contains string_Contains = new String_Contains();
            var result = string_Contains.String_method("NUnitFramework");
            Assert.AreEqual(true,result.StartsWith("N"));
            Assert.AreEqual(true,result.EndsWith("work"));
            Assert.AreEqual(true,result.Contains("Frame"));
            Assert.AreEqual(14, result.Length);
        }

        // Test of question 8


        [Test]
        public async Task GetMarks()
        {
            // Arrange
            var service = new Testing_Async();

            // Act (properly awaited)
            int result = await service.GetMarksAsync();

            // Assert
            Assert.AreEqual(90, result);
        }

        
    }
}