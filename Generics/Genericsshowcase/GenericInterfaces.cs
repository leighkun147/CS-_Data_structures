//when a class inherits an interface the class should also provide a type on how the metods will be used 
public interface Icontainer<T>
{
     T Data { get; set; }
     List<T> values {get; set;}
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