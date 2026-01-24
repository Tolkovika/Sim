namespace Simulator;

/// <summary>
/// Princess creature - attracts Elves, gives bonuses.
/// </summary>
public class Princess : Creature
{
    private int _charm = 5;
    
    public override int Power => 2; // Moderate
    
    public int Charm
    {
        get => _charm;
        init => _charm = Validator.Limiter(value, 0, 10);
    }
    
    public override char Symbol => 'P';
    
    public Princess(string name, int level = 1, int charm = 5) : base(name, level)
    {
        Charm = charm;
    }
    
    public override string Info => $"{Name} [{Level}][{Charm}]";
    
    public override string Greeting() => $"Greetings! I am Princess {Name}!";
}
