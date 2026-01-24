namespace Simulator.Maps;

public interface IMappable
{
    Point? Position { get; set; }

    Map? Map { get; }

    char Symbol { get; }

    void InitMapAndPosition(Map map, Point position);

    void Go(Direction direction);

    string ToString();
}
