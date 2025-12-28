namespace Lab1
{
    public interface IComplexNumber
    {
        double Real { get; }
        double Imaginary { get; }

        IComplexNumber Add(IComplexNumber other);
        IComplexNumber Add(double number);
        IComplexNumber Subtract(IComplexNumber other);
        IComplexNumber Multiply(IComplexNumber other);
        IComplexNumber Multiply(double number);
        double Modulus();
        double Argument();
    }
}