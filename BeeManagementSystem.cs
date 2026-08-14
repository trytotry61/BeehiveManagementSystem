



abstract  public class Bee
{   
    int healtPoint;
    string Name;
    double Speed;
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


    public void Move(){}
    public void ToBuzz(){}
}
public class Hive
{
    double NectarCount;
    double WaterCount;
    double HoneyCount;
    double Area;
    public Hive(double NectarCount,double WaterCount,double HoneyCount,double Area)
    {
        this.Area=Area;
        this.NectarCount=NectarCount;
        this.HoneyCount=HoneyCount;
        this.WaterCount=WaterCount;
    }
    public double GetnectarCount
    {
        get=>NectarCount;
        set=>NectarCount=value;
    }
    public double GetArea
    {
        get=>Area;
        set=>Area=value;

    }
    public double GetHoneyCount
    {
        get=>HoneyCount;
        set=>HoneyCount=value;
    }
    public double GetWaterCount
    {
        get=>WaterCount;
        set=>WaterCount=value;
    }
}
public class ManageHive
{
    
}
public class Queen : Bee
{
    private int healtPoint;
    private string Name;
    private double Speed;
    public Queen(int healtPoint,string Name,double Speed=5,Role role = Role.Queen)
    {
        if (this.Name == null)
        {
            throw new Exception("Name can't be null");
        }
        else
        {
            this.Name=Name;
        }
        this.healtPoint=250;
        this.Speed=Speed;
        Id=Guid.NewGuid();
    }   
    

    
    public void Move()
    {
        Console.WriteLine($"Bee moved of {Speed} y.e ");
    }
    public void ToBuzz()
    {
        Console.WriteLine("The Bee is buzzing");
    }

    public Guid Id
    {
        get;
        private set;
    }
    public int GethealtPoint{
        get{return healtPoint;}
        set{healtPoint=value;}
    }
    public string GetName
    {
        get{return Name;}
        set
        {
            this.Name=value;
        }
    }
    public double GetSpeed
    {
        get{return Speed;}
        set{this.Speed=value;}
    }
    
}
class BeeBuilder : Bee
{
    private int healtPoint;
    private double Speed;
    private string Name;
    public BeeBuilder(string Name,int healtPoint=80,double Speed=10,Role role = Role.Builder)
    {
        if (this.Name == null)
        {
            throw new Exception("Name can't be null");

        }
        else
        {
            this.Name=Name;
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
    

    public void Move()
    {
        Console.WriteLine($"Bee moved of {Speed} y.e.");
    }
    public void ToBuzz()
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
    public void Move()
    {
        Console.WriteLine($"Bee moved of {Speed} y.e.");
    }
    public void ToBuzz()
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
    public void ToBuzz()
    {
        Console.WriteLine("The Bee to buzzing ");
    }
    public void Move()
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
    public void ToBuzz()
    {
        Console.WriteLine("The bee to buzzing");
    }
    public void Move()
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