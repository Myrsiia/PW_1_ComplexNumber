
using Lab1;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace ComplexNumberTests
{
    [TestClass]
    public class ComplexNumberTests
    {
        private const double Delta = 0.0001;

        [TestMethod]
        [Description("Перевірка ініціалізації: конструктор з параметрами має встановлювати властивості Real та Imaginary.")]
        public void Constructor_Initialization_PropertiesAreSet()
        {
            // Arrange
            double real = 5.0;
            double img = -3.0;

            // Act
            var complex = new ComplexNumber(real, img);

            // Assert
            Assert.AreEqual(real, complex.Real);
            Assert.AreEqual(img, complex.Imaginary);
        }

        [TestMethod]
        [Description("Перевірка конструктора за замовчуванням: має створювати комплексне число (0, 0).")]
        public void Constructor_Default_ReturnsZeroComplex()
        {
            // Arrange & Act
            var complex = new ComplexNumber();

            // Assert
            Assert.AreEqual(0, complex.Real);
            Assert.AreEqual(0, complex.Imaginary);
        }

        [TestMethod]
        [Description("Перевірка додавання двох комплексних чисел: (1.5 + 2.5i) + (3.0 + 4.0i) = 4.5 + 6.5i.")]
        public void Add_TwoComplexNumbers_ReturnsCorrectSum()
        {
            // Arrange
            var c1 = new ComplexNumber(1.5, 2.5);
            var c2 = new ComplexNumber(3.0, 4.0);

            // Act
            var result = c1.Add(c2);

            // Assert
            Assert.AreEqual(4.5, result.Real, Delta);
            Assert.AreEqual(6.5, result.Imaginary, Delta);
        }

        [TestMethod]
        [Description("Перевірка додавання дійсного числа (double): змінюватися повинна лише дійсна частина.")]
        public void Add_DoubleValue_AddsToRealPartOnly()
        {
            // Arrange
            var c1 = new ComplexNumber(2.0, 3.0);
            double val = 5.0;

            // Act
            var result = c1.Add(val);

            // Assert
            Assert.AreEqual(7.0, result.Real, Delta);
            Assert.AreEqual(3.0, result.Imaginary, Delta);
        }

        [TestMethod]
        [Description("Перевірка додавання протилежних чисел: сума має дорівнювати (0, 0).")]
        public void Add_InverseNumbers_ReturnsZero()
        {
            // Arrange
            var c1 = new ComplexNumber(2, 2);
            var c2 = new ComplexNumber(-2, -2);

            // Act
            var result = c1.Add(c2);

            // Assert
            Assert.AreEqual(0, result.Real, Delta);
            Assert.AreEqual(0, result.Imaginary, Delta);
        }

        [TestMethod]
        [Description("Перевірка обробки помилок: передача null у метод Add має викликати ArgumentNullException.")]
        [ExpectedException(typeof(ArgumentNullException))]
        public void Add_NullObject_ThrowsException()
        {
            // Arrange
            var c1 = new ComplexNumber(1, 1);

            // Act
            c1.Add(null);
        }

        [TestMethod]
        [Description("Перевірка віднімання: (10 + 20i) - (3 + 5i) = 7 + 15i.")]
        public void Subtract_TwoComplexNumbers_ReturnsCorrectDifference()
        {
            // Arrange
            var c1 = new ComplexNumber(10, 20);
            var c2 = new ComplexNumber(3, 5);

            // Act
            var result = c1.Subtract(c2);

            // Assert
            Assert.AreEqual(7, result.Real, Delta);
            Assert.AreEqual(15, result.Imaginary, Delta);
        }

        [TestMethod]
        [Description("Перевірка віднімання числа самого від себе: результат має бути (0, 0).")]
        public void Subtract_Self_ReturnsZero()
        {
            // Arrange
            var c1 = new ComplexNumber(5.5, -9.1);

            // Act
            var result = c1.Subtract(c1);

            // Assert
            Assert.AreEqual(0, result.Real, Delta);
            Assert.AreEqual(0, result.Imaginary, Delta);
        }

        [TestMethod]
        [Description("Перевірка обробки помилок: передача null у метод Subtract має викликати ArgumentNullException.")]
        [ExpectedException(typeof(ArgumentNullException))]
        public void Subtract_NullObject_ThrowsException()
        {
            // Arrange
            var c1 = new ComplexNumber(1, 1);

            // Act
            c1.Subtract(null);
        }

        [TestMethod]
        [Description("Перевірка множення: (2+3i) * (4+5i) = -7 + 22i.")]
        public void Multiply_TwoComplexNumbers_ReturnsCorrectProduct()
        {
            // Arrange
            var c1 = new ComplexNumber(2, 3);
            var c2 = new ComplexNumber(4, 5);

            // Act
            var result = c1.Multiply(c2);

            // Assert
            Assert.AreEqual(-7, result.Real, Delta);
            Assert.AreEqual(22, result.Imaginary, Delta);
        }

        [TestMethod]
        [Description("Перевірка множення на i: має відбуватися поворот на 90 градусів (1 * i = i).")]
        public void Multiply_ByImaginaryUnit_Rotates90Degrees()
        {
            // Arrange
            var c1 = new ComplexNumber(1, 0);
            var i = new ComplexNumber(0, 1);

            // Act
            var result = c1.Multiply(i);

            // Assert
            Assert.AreEqual(0, result.Real, Delta);
            Assert.AreEqual(1, result.Imaginary, Delta);
        }

        [TestMethod]
        [Description("Перевірка множення на скаляр: обидві частини числа (Real і Imaginary) мають збільшитися.")]
        public void Multiply_ByDouble_ScalesBothParts()
        {
            // Arrange
            var c1 = new ComplexNumber(2, -4);
            double scalar = 3.0;

            // Act
            var result = c1.Multiply(scalar);

            // Assert
            Assert.AreEqual(6, result.Real, Delta);
            Assert.AreEqual(-12, result.Imaginary, Delta);
        }

        [TestMethod]
        [Description("Перевірка множення на нуль: результат має бути (0, 0).")]
        public void Multiply_ByZeroDouble_ReturnsZeroComplex()
        {
            // Arrange
            var c1 = new ComplexNumber(123, 456);

            // Act
            var result = c1.Multiply(0);

            // Assert
            Assert.AreEqual(0, result.Real, Delta);
            Assert.AreEqual(0, result.Imaginary, Delta);
        }

        [TestMethod]
        [Description("Перевірка обробки помилок: передача null у метод Multiply має викликати ArgumentNullException.")]
        [ExpectedException(typeof(ArgumentNullException))]
        public void Multiply_NullObject_ThrowsException()
        {
            // Arrange
            var c1 = new ComplexNumber(1, 1);

            // Act
            c1.Multiply((ComplexNumber)null);
        }

        [TestMethod]
        [Description("Перевірка модуля: для катетів 3 і 4 модуль (гіпотенуза) має дорівнювати 5.")]
        public void Modulus_ClassicTriangle345_Returns5()
        {
            // Arrange
            var c1 = new ComplexNumber(3, 4);

            // Act
            double result = c1.Modulus();

            // Assert
            Assert.AreEqual(5, result, Delta);
        }

        [TestMethod]
        [Description("Перевірка модуля нуля: має повертати 0.")]
        public void Modulus_ZeroComplex_ReturnsZero()
        {
            // Arrange
            var c1 = new ComplexNumber(0, 0);

            // Act
            double result = c1.Modulus();

            // Assert
            Assert.AreEqual(0, result, Delta);
        }

        [TestMethod]
        [Description("Перевірка аргументу: для позитивної дійсної півосі кут має бути 0.")]
        public void Argument_PositiveRealAxis_ReturnsZero()
        {
            // Arrange
            var c1 = new ComplexNumber(5, 0);

            // Act
            double result = c1.Argument();

            // Assert
            Assert.AreEqual(0, result, Delta);
        }

        [TestMethod]
        [Description("Перевірка аргументу: для позитивної уявної півосі кут має бути PI/2.")]
        public void Argument_PositiveImaginaryAxis_ReturnsPiOverTwo()
        {
            // Arrange
            var c1 = new ComplexNumber(0, 5);

            // Act
            double result = c1.Argument();

            // Assert
            Assert.AreEqual(Math.PI / 2, result, Delta);
        }

        [TestMethod]
        [Description("Перевірка аргументу: для від'ємної дійсної півосі кут має бути PI.")]
        public void Argument_NegativeRealAxis_ReturnsPi()
        {
            // Arrange
            var c1 = new ComplexNumber(-5, 0);

            // Act
            double result = c1.Argument();

            // Assert
            Assert.AreEqual(Math.PI, result, Delta);
        }

        [TestMethod]
        [Description("Перевірка Equals: два об'єкти з однаковими даними мають бути рівні.")]
        public void Equals_IdenticalNumbers_ReturnsTrue()
        {
            // Arrange
            var c1 = new ComplexNumber(1.2, 3.4);
            var c2 = new ComplexNumber(1.2, 3.4);

            // Act
            bool result = c1.Equals(c2);

            // Assert
            Assert.IsTrue(result);
        }

        [TestMethod]
        [Description("Перевірка Equals: два об'єкти з різними даними не мають бути рівні.")]
        public void Equals_DifferentNumbers_ReturnsFalse()
        {
            // Arrange
            var c1 = new ComplexNumber(1, 2);
            var c2 = new ComplexNumber(1, 5);

            // Act
            bool result = c1.Equals(c2);

            // Assert
            Assert.IsFalse(result);
        }

        [TestMethod]
        [Description("Перевірка Equals: порівняння з null має повертати False.")]
        public void Equals_NullObject_ReturnsFalse()
        {
            // Arrange
            var c1 = new ComplexNumber(1, 2);

            // Act
            bool result = c1.Equals(null);

            // Assert
            Assert.IsFalse(result);
        }

        [TestMethod]
        [Description("Перевірка ToString: для позитивної уявної частини формат 'a + bi'.")]
        public void ToString_PositiveImaginary_ReturnsPlusFormat()
        {
            // Arrange
            var c1 = new ComplexNumber(3, 5);
            string expected = "3 + 5i";

            // Act
            string result = c1.ToString();

            // Assert
            Assert.AreEqual(expected, result);
        }

        [TestMethod]
        [Description("Перевірка ToString: для від'ємної уявної частини формат 'a - bi'.")]
        public void ToString_NegativeImaginary_ReturnsMinusFormat()
        {
            // Arrange
            var c1 = new ComplexNumber(3, -5);
            string expected = "3 - 5i";

            // Act
            string result = c1.ToString();

            // Assert
            Assert.AreEqual(expected, result);
        }
    }
}