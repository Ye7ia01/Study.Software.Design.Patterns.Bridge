namespace Software.Design.Patterns.Bridge;

public class Circle : Shape
{
    public Circle(Key key) : base(key)
    {
    }

    public override void Operation()
    {
        Console.WriteLine("Circle with " + this.key.Operation());
    }
}