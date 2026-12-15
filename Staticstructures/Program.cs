
public class Program
{
    public static void Main(string[] args)
    {
        //
        
        Manager.ADD(new Entity(323, "cewefw", 323));
        var entity= Manager.GetEntity(323);
        System.Console.WriteLine(entity.ToString());
    }
}