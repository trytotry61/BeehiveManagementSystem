
interface IMovable
{
    public void Move()
    {
        Console.WriteLine($"the Bee moved");
    }
}

public abstract class Bee:IMovable
{   
    int healtPoint;
    string name;
    double speed;
    Guid id;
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
    public abstract void ToBuzz();
}
public class Hive
{
    double nectarCount;
    double waterCount;
    double honeyCount;
    double area;
    public Hive(double NectarCount,double WaterCount,double HoneyCount,double Area)
    {
        this.area=Area;
        this.nectarCount=NectarCount;
        this.honeyCount=HoneyCount;
        this.waterCount=WaterCount;
    }
    public double NectarCount
    {
        get=>nectarCount;
        set=>nectarCount=value;
    }
    public double Area
    {
        get=>area;
        set=>area=value;

    }
    public double HoneyCount
    {
        get=>honeyCount;
        set=>honeyCount=value;
    }
    public double WaterCount
    {
        get=>waterCount;
        set=>waterCount=value;
    }
}
public class ManageHive
{
    
}
public class Queen : Bee
{
    private int healtPoint;
    private string name;
    private double speed;
    public Queen(int healtPoint,string name,double speed=5,Role role = Role.Queen)
    {
        if (name == null)
        {
            throw new Exception("Name can't be null");
        }
        else
        {
            this.name=name;
        }
        this.healtPoint=250;
        this.speed=speed;
        Id=Guid.NewGuid();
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
    public int HealtPoint{
        get{return healtPoint;}
        set{healtPoint=value;}
    }
    public string Name
    {
        get{return name;}
        set
        {
            name=value;
        }
    }
    public double Speed
    {
        get{return speed;}
        set{speed=value;}
    }
    
}
class BeeBuilder : Bee
{
    private int healtPoint;
    private double speed;
    private string name;
    public BeeBuilder(string name,int healtPoint=80,double speed=10,Role role = Role.Builder)
    {
        if (name == null)
        {
            throw new Exception("Name can't be null");

        }
        else
        {
            this.name=name;
        }
        this.healtPoint=healtPoint;
        this.Speed=Speed;
        Id=Guid.NewGuid();

    }
    public Guid Id
    {
        get;
        private set;
    }
    public int GethealtPoint
    {
        get{return healtPoint;}
        set{this.healtPoint=value;}
    }
    public string GetName
    {
        get{return Name;}
        set
        {
            this.Name=value;
        }
    }
    public double  GetSpeed{
        get=>Speed;
        set=>this.Speed=value;
    }
    

    public override void Move()
    {
        Console.WriteLine($"Bee moved of {Speed} y.e.");
    }
    public  override void ToBuzz()
    {
        Console.WriteLine("the Bee to buzzing");
    }
}
class BeeDefender : Bee
{
    private int healtPoint;
    private double Speed;
    private string Name;
    public BeeDefender(string Name,int healtPoint=110,double Speed=12.0,Role role=Role.Defender)
    {
        if (this.Name == null)
        {
            throw new Exception("Name can't be null");
        }
        else
        {
            this.Name=Name;
        }
        Id=Guid.NewGuid();
    }
    public Guid Id
    {
        get;
        private set;
    }
    public int GethealtPoint
    {
        get=>healtPoint;
        set=>healtPoint=value;
    }
    public string GetName
    {
        get=>Name;
        set=>Name=value;
    }
    public double GetSpeed
    {
        get=>Speed;
        set=>Speed=value;
    }
    public override void Move()
    {
        Console.WriteLine($"Bee moved of {Speed} y.e.");
    }
    public override void ToBuzz()
    {
        Console.WriteLine("the Bee to buzzing");
    }

}
class Drone:Bee
{
    private int healtPoint;
    private string Name;
    private double Speed;
    public Drone(string Name,int healtPoint=15,double Speed=5,Role role = Role.Drone)
    {
        if (this.Name == null)
        {
            throw new Exception("Name can't be null");
        }
        else
        {
            this.Name=Name;
        }
        Id=Guid.NewGuid();

    }
    public Guid Id
    {
        get;
        private set;
    }
    public int GethealtPoint
    {
        get=>healtPoint;
        set=>healtPoint=value;
    }
    public double GetSpeed
    {
        get=>Speed;
        set=>Speed=value;
    }
    public string GetName
    {
        get=>Name;
        set=>Name=value;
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
        Console.WriteLine("The Drone mated by Queen");
    }


}
class BeeRanger : Bee
{
    private int healtPoint;
    private string Name;
    private double Speed;
    public BeeRanger(string Name,double Speed=20.0,int healtPoint=60,Role role=Role.Scout)
    {
        if (this.Name == null)
        {
            throw new Exception("Name can't be null");   
        }
        else
        {
            this.Name=Name;
        }
        Id=Guid.NewGuid();

    }
    public Guid Id
    {
        get;
        private set;
    }
    public int GethealtPoint
    {
        get=>healtPoint;
        set=>healtPoint=value;
    }
    public string GetName
    {
        get=>Name;
        set=>Name=value;
    }
    public double GetSpeed
    {
        get=>Speed;
        set=>Speed=value;
    }
    public  override void ToBuzz()
    {
        Console.WriteLine("The bee to buzzing");
    }
    public  override void Move()
    {
        Console.WriteLine($"The Bee moved {Speed} y.e.");
    }
}
class Programm
{
    public static void Main()
    {
        
    }
}