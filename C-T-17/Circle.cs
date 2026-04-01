namespace C_T_17;
class Circle : GeometricObject
{
    protected double radius;
    public Circle(double radius)
    {
        this.radius = radius;
    }
    public virtual double GetPerimeter()
    {
        return 2 * Math.PI * radius;
    }
    public virtual double GetArea()
    {
        return Math.PI * radius * radius;
    }
    public override string ToString()
    {
        return $"Circle: {radius}";
    }
}
