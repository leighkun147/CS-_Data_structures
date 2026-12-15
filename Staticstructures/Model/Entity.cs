
public class Entity
{
    public Entity(int id, string? name, decimal salary)
    {
        Id = id;
        Name = name;
        Salary = salary;
    }

    public int Id { get; set; }
    public string? Name { get; set; }

    public decimal Salary { get; set; }

    //override method 
    public override string ToString()
    {
        return $"{Name} {Id} {Salary}";
    }
}