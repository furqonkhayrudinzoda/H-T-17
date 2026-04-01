namespace C_T_17;
class ResizableCircle : Circle, Resizable
{
    public ResizableCircle(double radius) : base(radius)
    {
    }
    public void Resize(int percent)
    {
        radius *= percent / 100.0;
    }
    public override string ToString()
    {
        return $"ResizableCircle: {base.ToString()}";
    }
}