using SimCore.Terrain;

namespace SimCore.Units;

public class Elf : Unit
{
    public override char Symbol => 'E';
    
    /// <summary>
    /// Number of carrots this elf is carrying (collected from tiles).
    /// </summary>
    /// <summary>
    /// Current Health Points. Starts at 3. If 0, Elf dies.
    /// </summary>
    public int HP { get; set; } = 3;

    /// <summary>
    /// Current Score (Carrots collected). Win condition: Score >= 30.
    /// </summary>
    public int Score { get; set; } = 0;

    // Compatibility for existing code using CarrotsCarried
    public int CarrotsCarried 
    { 
        get => Score; 
        set => Score = value; 
    }
    
    // Elves might have bonuses in forests, etc. handled by logic later
    protected override bool CanEnter(TerrainType terrain)
    {
        // Elves love forests, hate swamps? standard logic for now
        return base.CanEnter(terrain);
    }
}
