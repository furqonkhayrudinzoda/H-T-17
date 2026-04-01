using System;

namespace C_T_17;

public class Restangle : Shape
{
    protected double Width { get; set; }
    protected double Length { get; set; }
    public Restangle()
    {
    }
    public Restangle(double width, double length)
    {
        Width = width;
        Length = length;
    }
     public Restangle(double width, double length,string color,bool filled)
    {
        Width = width;
        Length = length;
        Color = color;
        Filled = filled;
    }
    public double GetWidth()
    {
        return Width;
    }
    public virtual void SetWidth(double width)
    {
        Width = width;
    }
      public double GetLength()
    {
        return Length;
    }
    public virtual void SetLength(double length)
    {
        Length = length;
    }
    public override double GetArea()
    {
        return Width * Length;
    }

    public override double GetPerimeter()
    {
        return 2 * (Width * Length);
    }
    public override string ToString()
    {
        return base.ToString() + " " + Width + Length;
    }
}
