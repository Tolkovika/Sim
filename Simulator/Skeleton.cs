namespace Simulator;

/// <summary>
/// Skeleton creature - slower than Orc but stronger attacks.
/// </summary>
public class Skeleton : Creature
{
    private int _boneStrength = 5;
    
    public override int Power => 4; // Stronger than Orc
    
    public int BoneStrength
    {
        get => _boneStrength;
        init => _boneStrength = Validator.Limiter(value, 0, 10);
    }
    
    public int TurnsSinceSpawn { get; set; } = 0;
    
    public override char Symbol => 'S';
    
    public Skeleton(string name, int level = 1, int boneStrength = 5) : base(name, level)
    {
        BoneStrength = boneStrength;
    }
    
    public override string Info => $"{Name} [{Level}][{BoneStrength}]";
    
    public override string Greeting() => $"*Rattling bones* I am {Name}!";
}
