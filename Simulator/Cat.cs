namespace Simulator;

/// <summary>
/// Cat creature - fast, flees from everyone.
/// </summary>
public class Cat : Creature
{
    private int _agility = 5;
    
    public override int Power => 1; // Weak
    
    public int Agility
    {
        get => _agility;
        init => _agility = Validator.Limiter(value, 0, 10);
    }
    
    public override char Symbol => 'C';
    
    public Cat(string name, int level = 1, int agility = 5) : base(name, level)
    {
        Agility = agility;
    }
    
    public override string Info => $"{Name} [{Level}][{Agility}]";
    
    public override string Greeting() => $"Meow! I'm {Name}!";
}
