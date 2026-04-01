using System.Drawing;

namespace C_T_17;

public class Square : Restangle
{
    protected double Side { get; set; }
    public Square()
    {

    }
    public Square(double side)
    {
        Side = side;
    }
    public Square(double side, string color, bool filled)
    {
        Side = side;
        Color = color;
        Filled = filled;
    }
    public double GetSide()
    {
        return Side;
    }
    public void SetSide(double side)
    {
        Side = side;
    }
    public override void SetWidth(double width)
    {
        base.SetWidth(width);
    }
    public override void SetLength(double length)
    {
        base.SetLength(length);
    }
    public override string ToString()
    {
        return base.ToString() + " " + Side;
    }
}
