namespace GeometricFigures;

public class Circle : GeometricFigure
{
    private double _r;

    public double R
    {
        get => _r;
        set { _r = value; ValidateR(); }
    }

    public Circle(string name, double r)
    {
        Name = name;
        R = r;
    }

    public override double GetArea() => Math.PI * _r * _r;

    public override double GetPerimeter() => 2 * Math.PI * _r;

    private void ValidateR()
    {
        if (_r <= 0)
            throw new ArgumentException("Radius R must be greater than zero.");
    }
}
