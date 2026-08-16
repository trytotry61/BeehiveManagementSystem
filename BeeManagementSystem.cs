
using System.Runtime.InteropServices;

public interface IMovable
{
    public void Move();
}
public interface IWork
{
    public void Work();
}
public interface IDamageble
{
    public void TakeDamage(int damage);
    public bool IsAlive { get; }
}

public abstract class Bee : IMovable, IWork, IDamageble
{
    protected int healtPoint;
    protected string name;
    protected double speed;
    protected int damage;
    protected Guid id;
    public enum Role
    {
        Builder,
        Defender,
        Drone,
        Queen,
        Scout,
        WaterCarrier

    }


    public abstract void Move();
    public abstract void ToBuzz()
    {
        Console.WriteLine($"{name} saying bz bz bz");
    }
    public abstract void Work();
    public abstract void TakeDamage(int damage);
    protected Bee(int healtPoint, string name, double speed, int damage, Role role = Bee.Role)
    {
        id = Guid.NewGuid();
        this.healtPoint = healtPoint;
        this.damage = damage;
        if (name == null)
        {
            throw new Exception("Name can't be null");
        }
        else
        {
            this.name = name;
        }
        this.speed = speed;
    }
    public bool IsAlive()
    {
        if (healtPoint > 0)
        {
            Console.WriteLine("The Bee is alive");
            return true;
        }
        else
        {
            Console.WriteLine("The bee is died");
            return false;
        }
    }
}
public class Hive
{
    double nectarCount;
    double waterCount;
    double honeyCount;
    double area;
    double eatCount;
    public Hive(double nectarCount, double waterCount, double honeyCount, double area,double eatCount)
    {
        this.area = area;
        this.nectarCount = nectarCount;
        this.honeyCount = honeyCount;
        this.waterCount = waterCount;
        this.eatCount=eatCount;
    }
    public double NectarCount
    {
        get => nectarCount;
        set => nectarCount = value;
    }
    public double Area
    {
        get => area;
        set => area = value;

    }
    public double HoneyCount
    {
        get => honeyCount;
        set => honeyCount = value;
    }
    public double WaterCount
    {
        get => waterCount;
        set => waterCount = value;
    }
    public double EatCount
    {
        get=>eatCount;
        set=>eatCount=value;
    }
}
public class ManageHive
{

}
public class Queen : Bee
{
    private bool isFertilized=false;
    private List<Lischinka> children=new List<Lischinka>();
    public Queen(string name) : base(250, name, 5, 5, Role.Queen)
    {
    }



    public override void Move()
    {
        Console.WriteLine($"Bee moved of {speed} y.e ");
    }
    public override void ToBuzz()
    {
        Console.WriteLine("The Bee is buzzing");
    }


    public Guid Id
    {
        get;
        private set;
    }
    public int HealtPoint
    {
        get { return healtPoint; }
        set { healtPoint = value; }
    }
    public string Name
    {
        get { return name; }
        set
        {
            name = value;
        }
    }
    public bool IsFertilized
    {
        get=>isFertilized;
    }
    public double Speed
    {
        get { return speed; }
        set { speed = value; }
    }
    public void Fertilized()
    {
        IsFertilized=true;
        Console.WriteLine($"{Name} has been fertilized!");
    }
    public Lischinka GetBirth(string BirthName="Larva")
    {
        if (!isFertilized)
        {
            Console.WriteLine($"{Name} cannot give birth - not fertilized!");
            return;
        }
        else
        {
            var larva=new Lischinka(BirthName,Name);
            children.Add(larva);
            Console.WriteLine($"{Name} gave birth to {larva.Name}!");
            isFertilized=false;
            return larva;   
        }
    
    }
    public void ShowChildren()
    {
        Console.WriteLine($"Queen {Name} has {children.Count} children:");
        foreach (var child in children)
        {
            Console.WriteLine($"  - {child.Name}");
        }
    }


}
class BeeBuilder : Bee
{
    private Hive hive;
    public BeeBuilder(string name,Hive hive) : base(80, name, 10, 3, Role.Builder)
    {
        this.hive=hive;

    }
    public Guid Id
    {
        get;
        private set;
    }
    public int HealtPoint
    {
        get { return healtPoint; }
        set { healtPoint = value; }
    }
    public string Name
    {
        get { return name; }
        set
        {
            name = value;
        }
    }
    public double Speed
    {
        get => speed;
        set => speed = value;
    }


    public override void Move()
    {
        Console.WriteLine($"Bee moved of {Speed} y.e.");
    }
    public override void ToBuzz()
    {
        Console.WriteLine("the Bee to buzzing");
    }
    public void Build(int honeyUsed=20)
    {
        if (hive.HoneyCount >= 20)
        {
           hive.HoneyCount-=honeyUsed;
           Console.WriteLine($"{Name} built a cell using {honeyUsed} honey"); 
        }
        else
        {
            throw new Exception("Honey Count can't be 0");
        }
        
        
    }
}
class BeeDefender : Bee
{
    public BeeDefender(string name) : base(110, name, 12, 25, Role.Defender)
    {
    }
    public Guid Id
    {
        get;
        private set;
    }
    public int healtPoint
    {
        get => healtPoint;
        set => healtPoint = value;
    }
    public string Name
    {
        get => name;
        set => name = value;
    }
    public double Speed
    {
        get => speed;
        set => speed = value;
    }
    public override void Move()
    {
        Console.WriteLine($"Bee moved of {speed} y.e.");
    }
    public override void ToBuzz()
    {
        Console.WriteLine("the Bee to buzzing");
    }

}
class Drone : Bee
{
    public Drone(string name):base(15,name,5,1,Role.Drone)
    {
    }
    public Guid Id
    {
        get;
        private set;
    }
    public int healtPoint
    {
        get => healtPoint;
        set => healtPoint = value;
    }
    public double Speed
    {
        get => speed;
        set => speed = value;
    }
    public string Name
    {
        get => name;
        set => name = value;
    }
    public override void ToBuzz()
    {
        Console.WriteLine("The Bee to buzzing ");
    }
    public override void Move()
    {
        Console.WriteLine($"The Bee moved of {Speed} y.e.");
    }
    public void Mating(Queen queen)
    {
        if (queen == null)
        {
            Console.WriteLine("No queen to mate with!");
            return;
        }
        
        Console.WriteLine($"{Name} is mating with {queen.Name}...");
        queen.Fertilize();
        Console.WriteLine($"{Name} successfully fertilized {queen.Name}!");
    }


}
class BeeRanger : Bee
{
    public BeeRanger(string name):base(60,name,20,5,Role.Scout)
    {
    }
    public Guid Id
    {
        get;
        private set;
    }
    public int healtPoint
    {
        get => healtPoint;
        set => healtPoint = value;
    }
    public string Name
    {
        get => name;
        set => name = value;
    }
    public double Speed
    {
        get => speed;
        set => speed = value;
    }
    public override void ToBuzz()
    {
        Console.WriteLine("The bee to buzzing");
    }
    public override void Move()
    {
        Console.WriteLine($"The Bee moved {Speed} y.e.");
    }

}
public class Lischinka
{
    private int eatUsed;
    private Hive hive;
    private string name;
    private int healthPoint = 5;
    private Guid id;
    
    public Lichinka(string name, string queenName)
    {
        this.name = $"Larva of {queenName} - {name}";
        id = Guid.NewGuid();
        Console.WriteLine($"A new larva was born: {this.name}!");
    }
    public void Eating(double eatUsed=10)
    {
        if (hive.EatCount >= 10)
        {
            hive.EatCount-=eatUsed;
        }
        else
        {
            healtPoint-=1;
            Console.WriteLine("the Lischinka is golod");
        }
    }
    public string Name
    {
        get=>name;
        set=>name=value;
    }
    public int HealtPoint
    {
        get=>healthPoint;
    }
    public int EatUsed
    {
        get=>eatUsed;
    }
    public Guid Id
    {
        get;
        private set;
    }
}
class Programm
{
    public static void Main()
    {
    }
}