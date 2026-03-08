namespace GeometricFigures;

public class Parallelogram : Rectangle
{
    private double _h;

    public double H
    {
        get => _h;
        set { _h = value; ValidateH(); }
    }

    public Parallelogram(string name, double a, double b, double h) : base(name, a, b)
    {
        H = h;
    }

    public override double GetArea() => B * _h;

    public override double GetPerimeter() => 2 * (A + B);

    private void ValidateH()
    {
        if (_h <= 0)
            throw new ArgumentException("Height H must be greater than zero.");
    }
}
