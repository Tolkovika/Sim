using Simulator.Maps;

namespace Simulator;

public class Animals : IMappable
{
    private string _description = string.Empty;
    private bool _descriptionSetOnce = false;

    public string Description
    {
        get => _description;
        set
        {
            if (_descriptionSetOnce) return;
            _description = Normalize(value);
            _descriptionSetOnce = true;
        }
    }

    public uint Size { get; set; } = 3;

    public Map? Map { get; private set; }

    public Point? Position { get; set; }

    public virtual char Symbol => 'A';
    
    public int Carrots { get; set; } = 10;
    
    public int TurnsSinceSpawn { get; set; } = 0;
    
    public bool IsRabbit => Description?.Contains("Rabbit", StringComparison.OrdinalIgnoreCase) == true 
        || Description?.Contains("Bunny", StringComparison.OrdinalIgnoreCase) == true;

    public void InitMapAndPosition(Map map, Point position)
    {
        if (Map != null)
        {
            throw new InvalidOperationException(
                $"Animal is already on a map at position {Position}");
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

    public virtual void Go(Direction direction)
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

    public virtual string Info => $"{Description} <{Size}>";

    public override string ToString()
    {
        return $"{GetType().Name.ToUpper()}: {Info}";
    }

    private static string Normalize(string? input)
    {
        string s = (input ?? string.Empty).Trim();

        s = Validator.Shortener(s, 3, 15, '#');

        if (s.Length > 0 && char.IsLetter(s[0]))
        {
            s = char.ToUpperInvariant(s[0]) + s.Substring(1).ToLowerInvariant();
        }

        return s;
    }
}

