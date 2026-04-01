using System.Drawing;

namespace C_T_17;

public abstract class Shape
{
    public string? Color { get; set; }
    public bool Filled { get; set; }
   public Shape()
   {
    
   }
    public Shape(string color, bool filled)
    {
        Color = color;
        Filled = filled;
    }
    public string GetColor()
    {
        return Color;
    }
    public void SetColor(string color)
    {
        Color = color;
    }
    public bool IsFilled()
    {
        return Filled;
    }
    public void SetFilled(bool filled)
    {
        Filled = filled;
    }
    public abstract double GetArea();
    public abstract double GetPerimeter();
    public override string ToString()
    {
        return $"{Color} {Filled}";
    }
}
