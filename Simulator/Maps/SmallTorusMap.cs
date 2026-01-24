namespace Simulator.Maps;

public class SmallTorusMap : Map
{
    public SmallTorusMap(int size) : base(size, size)
    {
        if (size > 20)
        {
            throw new ArgumentOutOfRangeException(nameof(size),
                "Size must not exceed 20 for SmallTorusMap");
        }
    }

    public SmallTorusMap(int sizeX, int sizeY) : base(sizeX, sizeY)
    {
        if (sizeX > 20)
        {
            throw new ArgumentOutOfRangeException(nameof(sizeX),
                "Width must not exceed 20 for SmallTorusMap");
        }
        if (sizeY > 20)
        {
            throw new ArgumentOutOfRangeException(nameof(sizeY),
                "Height must not exceed 20 for SmallTorusMap");
        }
    }

    public override Point Next(Point p, Direction d)
    {
        var nextPoint = p.Next(d);
        return new Point(WrapX(nextPoint.X), WrapY(nextPoint.Y));
    }

    public override Point NextDiagonal(Point p, Direction d)
    {
        var nextPoint = p.NextDiagonal(d);
        return new Point(WrapX(nextPoint.X), WrapY(nextPoint.Y));
    }

    private int WrapX(int x)
    {
        return (x % SizeX + SizeX) % SizeX;
    }

    private int WrapY(int y)
    {
        return (y % SizeY + SizeY) % SizeY;
    }
}

