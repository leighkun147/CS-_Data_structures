//static classes
public class Account
{
    public string? Owner_Name { get; set; }
    public static int Accounts_Counter {get; set;}
    public Account()
    { 
      Accounts_Counter ++;  
    }
    //virtual method
    public virtual void GetDetails()
    {
        System.Console.WriteLine($"{Owner_Name} out of all those {Accounts_Counter}");
    }
}
public class SavingsAccount : Account
{
    //details about savings accoutn 
    public override void GetDetails()
    {
        base.GetDetails();
        System.Console.WriteLine("overriden details");

    }
} 
public static class BankHelp
{
    //a method wchich prints the total amount of accouts created 
    public static int GetClassesAmount()
    {
        return Account.Accounts_Counter;
    }

}