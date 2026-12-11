//what are generic classes 
//the do a certain job in different ways depeding one the data type that is thrown to them 


//example solving a simple problem using generics 

using System.Collections;
using System.Diagnostics.CodeAnalysis;

public class IntBox
{
    public   int Data{get; set; } 
}

public class Stringbox
{
    public  string? Data{get; set;}
}

//instead we could have Box<T>
public class Box<T>
{
    public Box(int number)
    {
        Data=number;
    }
    public required   T Data {get; set; }
}
//we can create objects through 
public class Program {
public static void Main(string[] args){
   Box<int> box = new Box<int>(23)(); 
   
}
}