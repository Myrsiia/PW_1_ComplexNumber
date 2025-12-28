using Lab1;
using System;

namespace Lab1
{
    public class ComplexNumber : IComplexNumber
    {
        public double Real { get; private set; }
        public double Imaginary { get; private set; }

        public ComplexNumber() : this(0, 0) { }

        public ComplexNumber(double real, double imaginary)
        {
            Real = real;
            Imaginary = imaginary;
        }

        public IComplexNumber Add(IComplexNumber other)
        {
            if (other == null) throw new ArgumentNullException(nameof(other));

            return new ComplexNumber(this.Real + other.Real, this.Imaginary + other.Imaginary);
        }

        public IComplexNumber Add(double number)
        {
            return new ComplexNumber(this.Real + number, this.Imaginary);
        }

        public IComplexNumber Subtract(IComplexNumber other)
        {
            if (other == null) throw new ArgumentNullException(nameof(other));

            return new ComplexNumber(this.Real - other.Real, this.Imaginary - other.Imaginary);
        }

        public IComplexNumber Multiply(IComplexNumber other)
        {
            if (other == null) throw new ArgumentNullException(nameof(other));

            double newReal = (this.Real * other.Real) - (this.Imaginary * other.Imaginary);
            double newImaginary = (this.Real * other.Imaginary) + (this.Imaginary * other.Real);

            return new ComplexNumber(newReal, newImaginary);
        }

        public IComplexNumber Multiply(double number)
        {
            return new ComplexNumber(this.Real * number, this.Imaginary * number);
        }

        public double Modulus()
        {
            return Math.Sqrt(Math.Pow(Real, 2) + Math.Pow(Imaginary, 2));
        }

        public double Argument()
        {
            return Math.Atan2(Imaginary, Real);
        }

        public override bool Equals(object obj)
        {
            if (obj == null || GetType() != obj.GetType())
                return false;

            ComplexNumber other = (ComplexNumber)obj;

            return this.Real == other.Real && this.Imaginary == other.Imaginary;
        }

        public override int GetHashCode()
        {
            int hash = 17;
            hash = hash * 31 + Real.GetHashCode();
            hash = hash * 31 + Imaginary.GetHashCode();
            return hash;
        }

        public override string ToString()
        {
            if (Imaginary >= 0)
                return $"{Real} + {Imaginary}i";
            else
                return $"{Real} - {Math.Abs(Imaginary)}i";
        }
    }
}