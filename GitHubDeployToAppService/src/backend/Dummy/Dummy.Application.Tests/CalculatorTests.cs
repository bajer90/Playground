namespace Dummy.Application.Tests
{
    public class CalculatorTests
    {
        private readonly Calculator _calculator;

        public CalculatorTests() { 
            _calculator = new Calculator();
        }

        [Theory]
        [InlineData(0, 2, 2)]
        [InlineData(1, 2, 3)]
        [InlineData(1, -2, -1)]
        [InlineData(-1, -2, -3)]
        public void Test1(int x, int y, int expected)
        {
            // Arrange
            // Act
            var result = _calculator.Add(x, y);

            Assert.Equal(expected, result);
        }
    }
}