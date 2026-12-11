using Genericclasses; 
public class Program
{
    public static void Main(string[] args)
    {
        //ccreating an object of a generic class 

        var  genericclass=  new GenericClass<int , string>(342, "lincoln"); 
        System.Console.WriteLine(genericclass.Typeone_value);  
        var reqGenericobj= new ReqGenericClass<string, int>("lincoln", 342);
        System.Console.WriteLine(reqGenericobj.Typeone_value);
    }
}