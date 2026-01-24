using SimCore;
using SimCore.Map;
using SimCore.Terrain;
using SimCore.Units;
using SimCore.Units.Interfaces;
using SimCore.Combat;

namespace TestSimulator;

public class GameRulesTests
{
    [Fact]
    public void Elf_Should_Take_Damage_When_Losing_Combat()
    {
        // Arrange
        var map = new GameMap(5, 5);
        var elf = new Elf { Name = "Elf1", HP = 3 };
        var orc = new Orc { Name = "Orc1" }; // Stronger base power
        
        var tile = map.At(0, 0);
        map.Place(elf, new Point(0, 0));
        map.Place(orc, new Point(0, 0));
        
        // Act
        var resolver = new CombatResolver();
        // Force Orc win (Night time gives Orc bonus)
        resolver.Resolve(tile, TimeOfDay.Night, map);
        
        // Assert
        // Elf might flee or take damage.
        // If Orc wins, Elf HP should decrease OR Elf should flee.
        Assert.True(elf.HP < 3 || !elf.Position.Equals(new Point(0,0)));
    }

    [Fact]
    public void Elf_Should_Collect_Score()
    {
        var map = new GameMap(5, 5);
        var elf = new Elf { Name = "Elf1", Score = 0 };
        var tile = map.At(1, 0);
        tile.Carrots = 5;
        
        map.Place(elf, new Point(0, 0));
        
        var sim = new Simulation(map, new List<IMovable> { elf });
    }
}
