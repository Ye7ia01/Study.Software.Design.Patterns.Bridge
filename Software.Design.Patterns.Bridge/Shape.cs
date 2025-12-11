namespace Software.Design.Patterns.Bridge;

public abstract class Shape
{
    protected readonly Key key;

    public Shape(Key _key)
    {
        key = _key;
    }

    public abstract void Operation();

}