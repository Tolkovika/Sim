namespace Simulator.Maps;

public class SmallSquareMap : Map
{
    public SmallSquareMap(int size) : base(size, size)
    {
        if (size > 20)
        {
            throw new ArgumentOutOfRangeException(nameof(size), 
                "Size must not exceed 20 for SmallSquareMap");
        }
    }

    public override Point Next(Point p, Direction d)
    {
        var nextPoint = p.Next(d);
        return Exist(nextPoint) ? nextPoint : p;
    }

    public override Point NextDiagonal(Point p, Direction d)
    {
        var nextPoint = p.NextDiagonal(d);
        return Exist(nextPoint) ? nextPoint : p;
    }
}

