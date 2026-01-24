using Simulator.Maps;

namespace Simulator;

public static class SimulationScenarios
{
    public static (Map, List<IMappable>, List<Point>, string) GetSim1()
    {
        SmallSquareMap map = new(5);
        List<IMappable> creatures =
        [
            new Orc("Gorbag"),
            new Elf("Elandor")
        ];
        List<Point> points =
        [
            new(2, 2),
            new(3, 1)
        ];
        string moves = "dlrludl";

        return (map, creatures, points, moves);
    }

    public static (Map, List<IMappable>, List<Point>, string) GetSim2()
    {
        SmallTorusMap map = new(8, 6);
        List<IMappable> mappables =
        [
            new Elf("Legolas"),
            new Orc("Gorbag"),
            new Animals { Description = "Rabbits", Size = 5 },
            new Birds { Description = "Eagles", Size = 3, CanFly = true },
            new Birds { Description = "Ostriches", Size = 4, CanFly = false }
        ];
        
        List<Point> points =
        [
            new(1, 1),
            new(5, 4),
            new(3, 2),
            new(6, 0),
            new(0, 5)
        ];
        
        string moves = "urdlurdlurdlurdlurdlurdlurdlurdlurdlurdlurdlurdlurdlurdlurdlurdlurdlurdlurdlurdlurdlurdlurdlurdlurdl";

        return (map, mappables, points, moves);
    }
    public static (Map, List<IMappable>, List<Point>, string) GetSim3()
    {
        SmallSquareMap map = new(10);
        List<IMappable> mappables =
        [
            new Birds { Description = "Eagle", Size = 5, CanFly = true },
            new Animals { Description = "Rabbits", Size = 3 },
            new Orc("Azog", 3, 5),
            new Elf("Galadriel", 5, 8),
            new Birds { Description = "Ostrich", Size = 4, CanFly = false }
        ];
        
        List<Point> points =
        [
            new(1, 1),
            new(2, 2),
            new(5, 5),
            new(4, 5),
            new(6, 6)
        ];
        
        string moves = "urdlurdlurdlurdlurdlurdlurdlurdlurdlurdlurdlurdlurdlurdlurdlurdlurdlurdl"; 
        return (map, mappables, points, moves);
    }

    public static (Map, List<IMappable>, List<Point>, string) GetGameDemo()
    {
        SmallSquareMap map = new(8);
        List<IMappable> mappables =
        [
            new Elf("Legolas"),
            new Orc("Azog"),
            new Animals { Description = "Rabbit" },
            new Elf("Legolas"),
            new Orc("Azog"),
            new Animals { Description = "Rabbit" },
            new Birds { Description = "Eagle", CanFly = true },
            new Cat("Mruczek"),
            new Princess("Bella")
        ];
        
        List<Point> points =
        [
            new(0, 0),
            new(0, 4),
            new(2, 2),
            new(2, 2),
            new(4, 4),
            new(5, 5)
        ];
        
        string moves = "urdlurdlurdlurdlurdlurdlurdlur"; 
        return (map, mappables, points, moves);
    }
}
