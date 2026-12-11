using System.Diagnostics.CodeAnalysis;

namespace Genericclasses; 
public class GenericClass<Typeone, Typetwo>
{
    public  Typeone Typeone_value {get; set;}
    public  Typetwo Typetwo_value {get; set;}
    public GenericClass(Typeone Valueone,Typetwo Valuetwo){
        Typeone_value = Valueone ;
        Typetwo_value = Valuetwo ; 
    }

}
public class ReqGenericClass<Typeone, Typetwo>
{
    public required Typeone Typeone_value {get; set;}
    public required Typetwo Typetwo_value {get; set;}
    [SetsRequiredMembers]
    public ReqGenericClass(Typeone Valueone,Typetwo Valuetwo){
        Typeone_value = Valueone ;
        Typetwo_value = Valuetwo ; 
    }

}

