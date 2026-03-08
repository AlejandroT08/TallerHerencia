namespace GeometricFigures;

public class Square : GeometricFigure
{
    private double _a;

    public double A
    {
        get => _a;
        set { _a = value; ValidateA(); }
    }

    public Square(string name, double a)
    {
        Name = name;
        A = a;
    }

    public override double GetArea() => _a * _a;

    public override double GetPerimeter() => 4 * _a;

    private void ValidateA()
    {
        if (_a <= 0)
            throw new ArgumentException("Side A must be greater than zero.");
    }
}
