namespace Simulator;

public class Orc : Creature
{
    private int _rage;
    private int _huntCounter = 0;
    
    public int TurnsSinceSpawn { get; set; } = 0;

    public int Rage
    {
        get => _rage;
        init => _rage = Validator.Limiter(value, 0, 10);
    }

    public Orc() : base("Unknown Orc", 1)
    {
        _rage = 0;
    }

    public Orc(string name, int level = 1, int rage = 0) : base(name, level)
    {
        _rage = Validator.Limiter(rage, 0, 10);
    }

    public override string Greeting()
    {
        return $"Hi! I'm {Name}, my level is {Level}, my rage is {Rage}.";
    }

    public void Hunt()
    {
        _huntCounter++;
        if (_huntCounter % 2 == 0)
        {
            _rage = Validator.Limiter(_rage + 1, 0, 10);
        }
    }

    public override int Power => 7 * Level + 3 * Rage;

    public override char Symbol => 'O';

    public override string Info => $"{Name} [{Level}][{Rage}]";
}
