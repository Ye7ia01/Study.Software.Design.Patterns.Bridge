namespace Software.Design.Patterns.Bridge;

public class Prism : Shape
{
    public Prism(Key key) : base(key)
    {
    }

    public override void Operation()
    {
        Console.WriteLine("Prism with "+ this.key.Operation());
    }
}