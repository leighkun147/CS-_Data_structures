// interface 
using System.Reflection.PortableExecutable;
using System.Runtime.CompilerServices;
using System.Security;

public interface Igreeter
{
    void Greet(); 
}
//one abstract  person class
public abstract class Person : Igreeter
{
    //details as prop 
    public string? Name { get; set; }

    //ctor 
    public Person(string name="**Un Provided**")
    {
        Name=name;
    }

    public virtual void Greet()
    {
        System.Console.WriteLine("Hey there!!");
    }
    public override string ToString()
    {
        return  $"Details----{Name}";
    }
}
//2 classes of genders
public class Male : Person, Igreeter
{
    public Male(string name):base(name)
    {
    }
    public override void Greet()
    {
        base.Greet();
        System.Console.WriteLine("whats up buddy!!");
    }
}
public class Female: Person, Igreeter
{
    public Female(string name="**Not Provided**"):base(name)
    {
    }
    public override void Greet()
    {
        base.Greet();
        System.Console.WriteLine("greeting..........");
    }
    public new string ToString()
    {
        return $"THIS IS MY DETAIL-----Name : {Name}";
    }
}
public class Program
{
    public static void Main()
    {
       //creating instances of a different object
       Person Person1=new Male("lincoln");
       Female Person2=new Female();
       System.Console.WriteLine(Person1.ToString());
       Person1.Greet();
        Person2.Greet();
        System.Console.WriteLine(Person2.ToString());
       
    }
}