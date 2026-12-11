namespace Genericclasses; 
public class GenericClass<Typeone, Typetwo>
{
    public required Typeone Typeone_value {get; set;}
    public required Typetwo Typetwo_value {get; set;}
    public GenericClass(Typeone Valueone,Typetwo Valuetwo){
        Typeone_value = Valueone ;
        Typetwo_value = Valuetwo ; 
    }

}