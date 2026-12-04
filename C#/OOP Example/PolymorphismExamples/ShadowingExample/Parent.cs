namespace ShadowingExample;

internal class Parent
{
    public void Display()
    {
        Console.WriteLine("parent class method displayed!");
    }
}
internal class Child : Parent
{

    public new void Display()
    {
        Console.WriteLine("child class displayed");
    }

}
