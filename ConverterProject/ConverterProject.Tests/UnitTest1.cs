using NUnit.Framework;
using ConverterProject;

namespace ConverterProject.Tests
{
    [TestFixture]
    public class ConverterTests
    {
        // 1. x > 100 -> 1000
        [Test]
        public void Do_WhenXGreaterThan100_Returns1000()
        {
            Assert.AreEqual(1000, Converter.Do(100.1f));
            Assert.AreEqual(1000, Converter.Do(150.5f));
            Assert.AreEqual(1000, Converter.Do(1000.0f));
        }

        // 2. 0 <= x <= 100, дробная часть не 0.5
        [Test]
        public void Do_WhenXBetween0And100_NotHalf_ReturnsIntegerPart()
        {
            Assert.AreEqual(0, Converter.Do(0.0f));
            Assert.AreEqual(0, Converter.Do(0.1f));
            Assert.AreEqual(65, Converter.Do(65.7f));
            Assert.AreEqual(99, Converter.Do(99.9f));
            Assert.AreEqual(100, Converter.Do(100.0f));
        }

        // 3. 0 <= x <= 100, дробная часть 0.5
        [Test]
        public void Do_WhenXBetween0And100_Half_ThrowsArgumentException()
        {
            Assert.Throws<ArgumentException>(() => Converter.Do(0.5f));
            Assert.Throws<ArgumentException>(() => Converter.Do(50.5f));
            Assert.Throws<ArgumentException>(() => Converter.Do(99.5f));
        }

        // 100.5 уже > 100
        [Test]
        public void Do_WhenXEquals100point5_Returns1000_NotException()
        {
            Assert.AreEqual(1000, Converter.Do(100.5f));
        }

        // 4. -200 <= x < 0 -> целая часть x минус 5
        [Test]
        public void Do_WhenXBetweenNegative200And0_ReturnsIntegerPartMinus5()
        {
            
            Assert.AreEqual(-5, Converter.Do(-0.1f));
            Assert.AreEqual(-5, Converter.Do(-0.5f));
            Assert.AreEqual(-69, Converter.Do(-64.3f));
            Assert.AreEqual(-205, Converter.Do(-200.0f));
        }

        // 5. x < -200 -> -2000
        [Test]
        public void Do_WhenXLessThanNegative200_ReturnsMinus2000()
        {
            Assert.AreEqual(-2000, Converter.Do(-200.1f));
            Assert.AreEqual(-2000, Converter.Do(-300.0f));
            Assert.AreEqual(-2000, Converter.Do(-999.9f));
        }

        
        // Последний тест
        [Test]
        public void Do_BoundaryValues_AreCorrect()
        {
            Assert.AreEqual(100, Converter.Do(100.0f));
            Assert.AreEqual(-205, Converter.Do(-200.0f));
        }
    }
}