namespace GeometricFigures;

public class Rectangle : Square
{
    private double _b;

    public double B
    {
        get => _b;
        set { _b = value; ValidateB(); }
    }

    public Rectangle(string name, double a, double b) : base(name, a)
    {
        B = b;
    }

    public override double GetArea() => A * _b;

    public override double GetPerimeter() => 2 * (A + _b);

    private void ValidateB()
    {
        if (_b <= 0)
            throw new ArgumentException("Side B must be greater than zero.");
    }
}
