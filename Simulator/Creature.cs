using Simulator.Maps;

namespace Simulator;

public abstract class Creature : IMappable
{
    private string _name = "Unknown";
    private int _level = 1;

    public string Name
    {
        get => _name;
        set
        {
            string validated = Validator.Shortener(value?.Trim() ?? "", 3, 25, '#');
            if (validated.Length > 0 && char.IsLetter(validated[0]))
            {
                validated = char.ToUpperInvariant(validated[0]) + validated.Substring(1);
            }
            _name = validated;
        }
    }

    public int Level
    {
        get => _level;
        set => _level = Validator.Limiter(value, 1, 10);
    }

    public Map? Map { get; private set; }

    public Point? Position { get; set; }

    public Creature(string name, int level)
    {
        Name = name;
        Level = level;
    }

    public void InitMapAndPosition(Map map, Point position)
    {
        if (Map != null)
        {
            throw new InvalidOperationException(
                $"{Name} is already on a map at position {Position}");
        }

        if (!map.Exist(position))
        {
            throw new ArgumentException(
                $"Position {position} is invalid for the map", 
                nameof(position));
        }

        Map = map;
        Position = position;
        map.Add(this, position);
    }

    public void Go(Direction direction)
    {
        if (Map == null || Position == null)
        {
            return;
        }

        Point currentPos = Position.Value;
        Point newPos = Map.Next(currentPos, direction);

        if (!newPos.Equals(currentPos))
        {
            Map.Move(this, currentPos, newPos);
            Position = newPos;
        }
    }

    public abstract string Greeting();

    public abstract int Power { get; }

    public abstract char Symbol { get; }

    public abstract string Info { get; }

    public override string ToString()
    {
        return $"{GetType().Name.ToUpper()}: {Info}";
    }

    public void Upgrade()
    {
        if (_level < 10) _level++;
    }
}

