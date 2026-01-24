using Simulator.Maps;

namespace Simulator;

public class Birds : Animals
{
    public bool CanFly { get; set; } = true;

    public bool IsEagle => Description?.Contains("Eagle", StringComparison.OrdinalIgnoreCase) == true;
    public bool IsOstrich => Description?.Contains("Ostrich", StringComparison.OrdinalIgnoreCase) == true;

    public override char Symbol => CanFly ? 'B' : 'b';

    public override void Go(Direction direction)
    {
        if (Map == null || Position == null)
        {
            return;
        }

        Point currentPos = Position.Value;
        Point newPos;

        if (CanFly)
        {
            Point firstStep = Map.Next(currentPos, direction);
            newPos = Map.Next(firstStep, direction);
        }
        else
        {
            newPos = Map.NextDiagonal(currentPos, direction);
        }

        if (!newPos.Equals(currentPos))
        {
            Map.Move(this, currentPos, newPos);
            Position = newPos;
        }
    }

    public override string Info
    {
        get
        {
            string flyIndicator = CanFly ? "(fly+)" : "(fly-)";
            return $"{Description} {flyIndicator} <{Size}>";
        }
    }
}

