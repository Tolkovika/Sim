namespace Simulator;

public readonly struct Point
{
    public readonly int X, Y;
    public Point(int x, int y) => (X, Y) = (x, y);
    public override string ToString() => $"({X}, {Y})";

    public Point Next(Direction direction)
    {
        return direction switch
        {
            Direction.Up => new Point(X, Y - 1),
            Direction.Right => new Point(X + 1, Y),
            Direction.Down => new Point(X, Y + 1),
            Direction.Left => new Point(X - 1, Y),
            _ => this
        };
    }

    public Point NextDiagonal(Direction direction)
    {
        return direction switch
        {
            Direction.Up => new Point(X + 1, Y - 1),
            Direction.Right => new Point(X + 1, Y + 1),
            Direction.Down => new Point(X - 1, Y + 1),
            Direction.Left => new Point(X - 1, Y - 1),
            _ => this
        };
    }

    public int DistanceTo(Point other) => Math.Max(Math.Abs(X - other.X), Math.Abs(Y - other.Y));
    public bool IsAdjacent(Point other) => DistanceTo(other) == 1;
}
