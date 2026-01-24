namespace Simulator.Maps;

public abstract class Map
{
    private readonly Dictionary<Point, List<IMappable>> _fields = new();
    private readonly Rectangle area;

    public readonly int SizeX;
    public readonly int SizeY;

    protected Map(int sizeX, int sizeY)
    {
        if (sizeX < 5)
            throw new ArgumentOutOfRangeException(nameof(sizeX));
        if (sizeY < 5)
            throw new ArgumentOutOfRangeException(nameof(sizeY));

        SizeX = sizeX;
        SizeY = sizeY;
        area = new Rectangle(0, 0, SizeX - 1, SizeY - 1);
    }
    
    private readonly Dictionary<Point, int> _carrots = new();
    
    public int GetCarrots(Point pos) => _carrots.TryGetValue(pos, out var c) ? c : 0;
    
    public int GetCarrots(int x, int y) => GetCarrots(new Point(x, y));
    
    public void SetCarrots(Point pos, int count)
    {
        if (count <= 0)
            _carrots.Remove(pos);
        else
            _carrots[pos] = count;
    }
    
    public void AddCarrots(Point pos, int amount = 1) => SetCarrots(pos, GetCarrots(pos) + amount);

    private readonly Dictionary<Point, int> _feathers = new();
    private readonly Dictionary<Point, int> _dust = new();
    private readonly Dictionary<Point, int> _footprints = new();

    public int GetFeathers(Point pos) => _feathers.TryGetValue(pos, out var v) ? v : 0;
    public void AddFeathers(Point pos, int amount = 1) => _feathers[pos] = GetFeathers(pos) + amount;

    public int GetDust(Point pos) => _dust.TryGetValue(pos, out var v) ? v : 0;
    public void AddDust(Point pos, int amount = 1) => _dust[pos] = GetDust(pos) + amount;
    public void SetDust(Point pos, int count) { if (count <= 0) _dust.Remove(pos); else _dust[pos] = count; }

    public int GetFootprints(Point pos) => _footprints.TryGetValue(pos, out var v) ? v : 0;
    public void AddFootprints(Point pos, int amount = 1) => _footprints[pos] = GetFootprints(pos) + amount;
    public void SetFootprints(Point pos, int count) { if (count <= 0) _footprints.Remove(pos); else _footprints[pos] = count; }

    public virtual bool Exist(Point p) => area.Contains(p);

    public abstract Point Next(Point p, Direction d);

    public abstract Point NextDiagonal(Point p, Direction d);

    #region Mappable Object Management

    public void Add(IMappable mappable, Point position)
    {
        if (!Exist(position))
        {
            throw new ArgumentException(
                $"Position {position} is outside map bounds", 
                nameof(position));
        }

        if (!_fields.ContainsKey(position))
        {
            _fields[position] = new List<IMappable>();
        }

        _fields[position].Add(mappable);
    }

    public bool Remove(IMappable mappable, Point position)
    {
        if (!_fields.ContainsKey(position))
        {
            return false;
        }

        bool removed = _fields[position].Remove(mappable);

        if (_fields[position].Count == 0)
        {
            _fields.Remove(position);
        }

        return removed;
    }

    public void Move(IMappable mappable, Point oldPosition, Point newPosition)
    {
        if (!Exist(newPosition))
        {
            throw new ArgumentException(
                $"Position {newPosition} is outside map bounds", 
                nameof(newPosition));
        }

        if (!Remove(mappable, oldPosition))
        {
            throw new ArgumentException(
                $"Object not found at position {oldPosition}", 
                nameof(oldPosition));
        }

        Add(mappable, newPosition);
    }

    public IReadOnlyList<IMappable> At(Point position)
    {
        if (_fields.ContainsKey(position))
        {
            return _fields[position].AsReadOnly();
        }
        return new List<IMappable>().AsReadOnly();
    }

    public IReadOnlyList<IMappable> At(int x, int y)
    {
        return At(new Point(x, y));
    }

    #endregion
}
