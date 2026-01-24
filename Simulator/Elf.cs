namespace Simulator;

public class Elf : Creature
{
    private int _agility;
    private int _singCounter = 0;

    public int Agility
    {
        get => _agility;
        init => _agility = Validator.Limiter(value, 0, 10);
    }
    
    public int HP { get; set; } = 3;

    public Elf() : base("Unknown Elf", 1)
    {
        _agility = 0;
    }

    public Elf(string name, int level = 1, int agility = 0) : base(name, level)
    {
        _agility = Validator.Limiter(agility, 0, 10);
    }

    public override string Greeting()
    {
        return $"Hi! I'm {Name}, my level is {Level}, my agility is {Agility}.";
    }

    public void Sing()
    {
        _singCounter++;
        if (_singCounter % 3 == 0)
        {
            _agility = Validator.Limiter(_agility + 1, 0, 10);
        }
    }

    public override int Power => 8 * Level + 2 * Agility;

    public override char Symbol => 'E';
    
    public int CarrotsCarried { get; set; } = 0;

    public override string Info => $"{Name} [{Level}][{Agility}]";
}
