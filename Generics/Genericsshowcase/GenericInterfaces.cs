//when a class inherits an interface the class should also provide a type on how the metods will be used 
public interface Icontainer<T>
{
     T Data { get; set; }
     List<T> values {get; set;}
}
//generic interface but only for int, char, int and bool
public interface Iexcpectstruct<Type> where Type : struct
{
    //implement this prop
     Type MyProperty { get; set; }
}
//generic interfface but only for classes like string, list and other classes
public interface Iexpectclass<Type> where Type : class
{
    Type Myproperty {get; set; }
}
public class Container : Icontainer<int>
{
    public int Data {get; set;}
    public List<int> values {get; set;}
    public Container(int data)
    {
        Data=data;
        values=new List<int>();
    }
}
//lets implement i-expect-class and i-expect-struct 

public class Holdsstruct : Iexcpectstruct<int>
{
    public int MyProperty {get; set;}
}
public class Holdsclass : Iexpectclass<Container>
{
    Container Myproperty {get; set; }
    Container Iexpectclass<Container>.Myproperty { get; set; }

    public Holdsclass(){
        Myproperty = new Container(34);
    }
        
}



//where T : new()
public interface Iexpect<Type> where Type : new()
{
 //  the class  
 Type Createdefault();  
}

//the class running this interface must bring a class with a certain prop
namespace prop_generic_interface
{
    //interface one the classes must share 
    public interface IhaveID<Type>
    {
        Type Id {get; set;}
    }
    //clases will implement this in this way 
    public class Implementer : IhaveID<int>
    {
         public int Id {get; set;}
    }//we continue defining classes this way 
    //interface for other classes 
    public interface IgeneralInterface<Type> where Type : class, IhaveID<Type>
    {
        void Getinfo();
    }
    //other class getting use of this interface 
    public class Excuter: IgeneralInterface<Implementer>
    {
        public void Getinfo()
        {
            System.Console.WriteLine("info!!");
        }   
    } 
}