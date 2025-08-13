using CalculatorLib;

namespace CalculatorTests
{
    public class CalculatorTests
    {
        [Fact]
        public void Add_Test()
        {
           var calc = new Calculator();
            Assert.Equal(7, calc.Add(3, 4));
        }

        [Fact]
        public void Sub_Test()
        {
            var calc = new Calculator();
            Assert.Equal(8, calc.Subtract(12, 4));
        }


        [Fact]
        public void Mul_Test()
        {
            var calc = new Calculator();
            Assert.Equal(20, calc.Multiply(4, 5));
        }
        [Fact]
        public void Div_Test()
        {
            var calc = new Calculator();
            Assert.Equal(3, calc.Divide(6, 2));
        }
        [Fact]
        public void Divide_ByZero_ThrowsException()
        {
            var calc = new Calculator();
            Assert.Throws<DivideByZeroException>(() => calc.Divide(10, 0));
        }
        [Fact]
        public void Add_WithNegativeNumbers()
        {
            var calc = new Calculator();
            Assert.Equal(-1, calc.Add(-3, 2));
        }

        [Fact]
        public void Multiply_ByZero()
        {
            var calc = new Calculator();
            Assert.Equal(0, calc.Multiply(5, 0));
        }

        [Fact]
        public void Subtract_ToNegative()
        {
            var calc = new Calculator();
            Assert.Equal(-5, calc.Subtract(5, 10));
        }

        [Fact]
        public void Divide_NegativeByPositive()
        {
            var calc = new Calculator();
            Assert.Equal(-2, calc.Divide(-10, 5));
        }

        [Fact]
        public void Divide_NegativeByNegative()
        {
            var calc = new Calculator();
            Assert.Equal(2, calc.Divide(-10, -5));
        }

       

    }
}
