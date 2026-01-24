using Simulator.Maps;

namespace Simulator;

/// <summary>
/// Manages simulation of creatures moving on a map.
/// </summary>
public class Simulation
{
    private int _currentMoveIndex = 0;

    /// <summary>
    /// Simulation's map.
    /// </summary>
    public Map Map { get; }

    /// <summary>
    /// Mappable objects moving on the map.
    /// </summary>
    public List<IMappable> Mappables { get; }

    /// <summary>
    /// Starting positions of creatures.
    /// </summary>
    public List<Point> Positions { get; }

    /// <summary>
    /// Cyclic list of creatures moves.
    /// Bad moves are ignored - use DirectionParser.
    /// First move is for first creature, second for second and so on.
    /// When all creatures make moves,
    /// next move is again for first creature and so on.
    /// </summary>
    public string Moves { get; }
    
    /// <summary>
    /// Log of simulation events.
    /// </summary>
    public List<string> HistoryLog { get; } = new();

    /// <summary>
    /// Has all moves been done?
    /// </summary>
    public bool Finished { get; private set; } = false;

    /// <summary>
    /// Mappable object which will be moving current turn.
    /// Throws InvalidOperationException if simulation finished.
    /// </summary>
    public IMappable CurrentMappable
    {
        get
        {
            if (Finished)
                throw new InvalidOperationException("Simulation has finished");
            
            return Mappables[_currentMoveIndex % Mappables.Count];
        }
    }

    /// <summary>
    /// Lowercase name of direction which will be used in current turn.
    /// Throws InvalidOperationException if simulation finished.
    /// </summary>
    public string CurrentMoveName
    {
        get
        {
            if (Finished)
                throw new InvalidOperationException("Simulation has finished");
            
            return Moves[_currentMoveIndex].ToString().ToLower();
        }
    }

    /// <summary>
    /// Simulation constructor.
    /// Places mappable objects on map at starting positions.
    /// </summary>
    /// <exception cref="ArgumentException">
    /// Thrown when mappables list is empty or when number of mappables
    /// differs from number of starting positions.
    /// </exception>
    public Simulation(Map map, List<IMappable> mappables, 
                      List<Point> positions, string moves)
    {
        // Validation
        if (mappables == null || mappables.Count == 0)
            throw new ArgumentException(
                "Mappables list cannot be empty", nameof(mappables));
        
        if (positions == null || mappables.Count != positions.Count)
            throw new ArgumentException(
                "Number of mappables must match number of positions");
        
        // Assignment
        Map = map;
        Mappables = mappables;
        Positions = positions;
        Moves = moves ?? "";
        
        // Initialize mappables on map
        for (int i = 0; i < mappables.Count; i++)
        {
            mappables[i].InitMapAndPosition(map, positions[i]);
        }
        
        // Check if no moves - simulation already finished
        if (Moves.Length == 0)
        {
            Finished = true;
        }
    }

    /// <summary>
    /// Makes one move of current creature in current direction.
    /// Invalid moves (unparseable characters) are skipped.
    /// </summary>
    /// <exception cref="InvalidOperationException">
    /// Thrown when simulation is already finished.
    /// </exception>
    public void Turn()
    {
        if (Finished)
            throw new InvalidOperationException(
                "Cannot execute turn - simulation has finished");
        
        // Get current move character
        char moveChar = Moves[_currentMoveIndex];
        
        // Parse to Direction (returns empty array for invalid chars)
        Direction[] parsedDirections = DirectionParser.Parse(moveChar.ToString());
        
        // Track position before move
        var oldPosition = CurrentMappable.Position;
        bool movedAI = false;
        
        // === AI BEHAVIORS ===
        var unit = CurrentMappable;

        // === RABBIT MULTIPLICATION ===
        // Every 5 rabbit turns, spawn a baby on adjacent tile
        if (unit is Animals rabbit && rabbit.IsRabbit && rabbit.Position != null)
        {
            rabbit.TurnsSinceSpawn++;
            if (rabbit.TurnsSinceSpawn >= 3) // Accelerated breeding (3 turns)
            {
                rabbit.TurnsSinceSpawn = 0;
                var emptyTile = FindEmptyAdjacentTile(rabbit.Position.Value);
                if (emptyTile != null)
                {
                    var babyRabbit = new Animals { Description = $"BabyRabbit", Size = 3 };
                    babyRabbit.Carrots = 5;
                    babyRabbit.InitMapAndPosition(Map, emptyTile.Value);
                    Mappables.Add(babyRabbit);
                }
            }
        }

        // === ORC REINFORCEMENTS REMOVED ===

        // === CAT FLEE BEHAVIOR ===
        // Cat runs away from everything nearby
        if (!movedAI && unit is Cat cat && unit.Position != null)
        {
            var nearestThreat = Mappables
                .Where(m => m != unit && m.Position != null)
                .OrderBy(m => m.Position!.Value.DistanceTo(unit.Position.Value))
                .FirstOrDefault();
            
            if (nearestThreat?.Position != null && nearestThreat.Position.Value.DistanceTo(unit.Position.Value) <= 3)
            {
                var fleeDir = GetDirectionAway(unit.Position.Value, nearestThreat.Position.Value);
                var fleePos = Map.Next(unit.Position.Value, fleeDir);
                
                if (!fleePos.Equals(unit.Position.Value))
                {
                    Map.Move(unit, unit.Position.Value, fleePos);
                    unit.Position = fleePos;
                    movedAI = true;
                    HistoryLog.Add($"🐱 Kotek ucieka!");
                }
            }
        }

        // === PRINCESS ATTRACT BEHAVIOR ===
        // Princess moves toward Elves to help them
        if (!movedAI && unit is Princess princess && unit.Position != null)
        {
            var nearestElf = Mappables.OfType<Elf>()
                .Where(e => e.Position != null)
                .OrderBy(e => e.Position!.Value.DistanceTo(unit.Position.Value))
                .FirstOrDefault();
            
            if (nearestElf?.Position != null && !nearestElf.Position.Value.Equals(unit.Position.Value))
            {
                var dir = GetDirectionToward(unit.Position.Value, nearestElf.Position.Value);
                var nextPos = Map.Next(unit.Position.Value, dir);
                
                if (!nextPos.Equals(unit.Position.Value))
                {
                    Map.Move(unit, unit.Position.Value, nextPos);
                    unit.Position = nextPos;
                    movedAI = true;
                    HistoryLog.Add($"👸 Księżniczka podąża za Elfem!");
                }
            }
        }

        // === SKELETON HUNT BEHAVIOR ===
        // Skeleton hunts Elves like Orc but slower (every other turn)
        if (!movedAI && unit is Skeleton skeleton && unit.Position != null)
        {
            skeleton.TurnsSinceSpawn++;
            if (skeleton.TurnsSinceSpawn % 2 == 0) // Only move every 2nd turn (slower)
            {
                var targetElf = Mappables.OfType<Elf>()
                    .Where(e => e.Position != null)
                    .OrderBy(e => e.Position!.Value.DistanceTo(unit.Position.Value))
                    .FirstOrDefault();
                
                if (targetElf?.Position != null)
                {
                    var dir = GetDirectionToward(unit.Position.Value, targetElf.Position.Value);
                    var nextPos = Map.Next(unit.Position.Value, dir);
                    
                    if (!nextPos.Equals(unit.Position.Value))
                    {
                        Map.Move(unit, unit.Position.Value, nextPos);
                        unit.Position = nextPos;
                        movedAI = true;
                        HistoryLog.Add($"💀 Szkielet goni Elfa!");
                    }
                }
            }
            else
            {
                movedAI = true; // Skip turn (slower movement)
            }
        }

        // 1. OSTRICH PANIC
        if (unit is Birds bird && bird.IsOstrich)
        {
            var orcNear = Mappables.OfType<Orc>().Any(o => o.Position != null && o.Position.Value.DistanceTo(unit.Position.Value) <= 2);
            if (orcNear)
            {
                var randomDir = (Direction)(new Random().Next(4));
                var sprintPos = Map.NextDiagonal(unit.Position.Value, randomDir);
                
                if (!sprintPos.Equals(unit.Position.Value))
                {
                    Map.Move(unit, unit.Position.Value, sprintPos);
                    unit.Position = sprintPos;
                    // Map.AddDust(oldPosition.Value, 3);
                    movedAI = true;
                }
            }
        }

        // 2. ELF SEEK CARROTS (Global Search) WITH DODGE LOGIC
        if (!movedAI && unit is Elf seekingElf && unit.Position != null)
        {
            // === DODGE LOGIC: Check for nearby Orcs ===
            var nearestOrc = Mappables.OfType<Orc>()
                .Where(o => o.Position != null)
                .OrderBy(o => o.Position!.Value.DistanceTo(unit.Position.Value))
                .FirstOrDefault();
            
            bool shouldFlee = nearestOrc?.Position != null && 
                              nearestOrc.Position.Value.DistanceTo(unit.Position.Value) <= 2;
            
            if (shouldFlee)
            {
                // Flee in opposite direction from Orc
                var fleeDir = GetDirectionAway(unit.Position.Value, nearestOrc!.Position!.Value);
                var fleePos = Map.Next(unit.Position.Value, fleeDir);
                
                if (!fleePos.Equals(unit.Position.Value))
                {
                    Map.Move(unit, unit.Position.Value, fleePos);
                    unit.Position = fleePos;
                    movedAI = true;
                    HistoryLog.Add($"🏃 Elf ucieka przed Orkiem!");
                }
            }
            else
            {
                // Normal carrot seeking
                Point? bestCarrot = null;
                double bestDist = double.MaxValue;

                for (int x = 0; x < Map.SizeX; x++)
                {
                    for (int y = 0; y < Map.SizeY; y++)
                    {
                        var p = new Point(x, y);
                        if (Map.GetCarrots(p) > 0)
                        {
                            int dx = x - unit.Position.Value.X;
                            int dy = y - unit.Position.Value.Y;
                            double d = Math.Sqrt(dx*dx + dy*dy);
                            
                            if (d < bestDist)
                            {
                                bestDist = d;
                                bestCarrot = p;
                            }
                        }
                    }
                }

                if (bestCarrot != null)
                {
                    if (bestCarrot.Value.Equals(unit.Position.Value))
                    {
                        movedAI = true;
                    }
                    else
                    {
                        var dirToCarrot = GetDirectionToward(unit.Position.Value, bestCarrot.Value);
                        var nextPos = Map.Next(unit.Position.Value, dirToCarrot);
                        
                        if (!nextPos.Equals(unit.Position.Value))
                        {
                            Map.Move(unit, unit.Position.Value, nextPos);
                            unit.Position = nextPos;
                            movedAI = true;
                        }
                    }
                }
            }
        }

        // 3. EAGLE HUNT
        if (!movedAI && unit is Birds eagle && eagle.IsEagle && unit.Position != null)
        {
             var nearestRabbit = Mappables.OfType<Animals>()
                .Where(a => a.IsRabbit && a.Position != null)
                .OrderBy(a => a.Position!.Value.DistanceTo(unit.Position.Value))
                .FirstOrDefault();
            
            if (nearestRabbit != null)
            {
                var dirToRabbit = GetDirectionToward(unit.Position.Value, nearestRabbit.Position!.Value);
                var nextPos = Map.Next(unit.Position.Value, dirToRabbit);
                if (!nextPos.Equals(unit.Position.Value))
                {
                    Map.Move(unit, unit.Position.Value, nextPos);
                    unit.Position = nextPos;
                    movedAI = true;
                    
                    // === EAGLE SWOOP: Check if landed on rabbit ===
                    var victim = Mappables.OfType<Animals>()
                        .FirstOrDefault(a => a.IsRabbit && a.Position != null && a.Position.Value.Equals(unit.Position.Value));
                    
                    if (victim != null)
                    {
                        Map.Remove(victim, victim.Position.Value);
                        victim.Position = null;
                        HistoryLog.Add($"🦅 Orzeł złapał królika na polu {unit.Position.Value}!");
                        
                        // Spawn new rabbit at random empty location
                        var emptyTile = FindEmptyAdjacentTile(new Point(Map.SizeX / 2, Map.SizeY / 2));
                        if (emptyTile == null)
                        {
                            // Try harder to find ANY empty tile
                            for (int x = 0; x < Map.SizeX && emptyTile == null; x++)
                            {
                                for (int y = 0; y < Map.SizeY && emptyTile == null; y++)
                                {
                                    var p = new Point(x, y);
                                    if (Map.At(p.X, p.Y).Count == 0)
                                    {
                                        emptyTile = p;
                                    }
                                }
                            }
                        }
                        
                        if (emptyTile != null)
                        {
                            var newRabbit = new Animals { Description = "Rabbit", Size = 3 };
                            newRabbit.Carrots = 10;
                            newRabbit.InitMapAndPosition(Map, emptyTile.Value);
                            Mappables.Add(newRabbit);
                            HistoryLog.Add($"🐰 Nowy królik pojawił się na polu {emptyTile.Value}!");
                        }
                    }
                }
            }
        }

        // === RABBIT LOGIC (Movement) ===
        if (unit is Animals rabbitMove && rabbitMove.IsRabbit && rabbitMove.Position != null)
        {
             // Try to move carefully... (logic handled in PostMove for now)
        }

        // === ORC PURSUIT LOGIC (replaces random/trample) ===
        if (unit is Orc orcPursuit && orcPursuit.Position != null)
        {
            // Find nearest Elf
            var targetElf = Mappables.OfType<Elf>().OrderBy(e => e.Position?.DistanceTo(orcPursuit.Position.Value) ?? int.MaxValue).FirstOrDefault();
            
            if (targetElf?.Position != null)
            {
                // Calculate direction to Elf
                var bestDir = GetDirectionToward(orcPursuit.Position.Value, targetElf.Position.Value);
                
                // Override standard move instructions with AI move
                parsedDirections = new[] { bestDir }; 
                movedAI = true;
                
                // Execute move immediately
                var nextPos = Map.Next(orcPursuit.Position.Value, bestDir);
                if (!nextPos.Equals(orcPursuit.Position.Value))
                {
                    Map.Move(orcPursuit, orcPursuit.Position.Value, nextPos);
                    orcPursuit.Position = nextPos;
                }
            }
        }

        // === STANDARD MOVE (if not already moved by AI) ===
        if (!movedAI && parsedDirections.Length > 0)
        {
            CurrentMappable.Go(parsedDirections[0]);
        }
        
        // === POST MOVE LOGIC ===
        var currentUnit = CurrentMappable;
        var currentPos = currentUnit.Position;
        
        if (currentPos == null) return; // Should not happen

        // 1. RABBIT EFFECT
        if (currentUnit is Animals r && r.IsRabbit)
        {
            if (!currentPos.Equals(oldPosition) && r.Carrots > 0)
            {
                Map.AddCarrots(oldPosition.Value);
                r.Carrots--;
                HistoryLog.Add($"🐰 Zając zostawił marchewkę na polu {oldPosition.Value}");
            }
        }

        // 2. ELF EFFECT
        if (currentUnit is Elf e)
        {
            int foundCarrots = Map.GetCarrots(currentPos.Value);
            if (foundCarrots > 0)
            {
                e.CarrotsCarried += foundCarrots; // Map to Score
                Map.SetCarrots(currentPos.Value, 0);
                HistoryLog.Add($"🧝 Elf zebrał {foundCarrots} marchewek na polu {currentPos.Value}");
                
                // === ELF SPAWNING ===
                // Spawn a new Elf when a carrot is collected
                var emptyTile = FindEmptyAdjacentTile(currentPos.Value);
                if (emptyTile != null)
                {
                    var newElf = new Elf("Elf Friend");
                    newElf.InitMapAndPosition(Map, emptyTile.Value);
                    Mappables.Add(newElf);
                    HistoryLog.Add($"✨ Nowy Elf przybył na pole {emptyTile.Value}, skuszony marchewką!");
                }
                
                // === WIN CONDITION ===
                var totalElfCarrots = Mappables.OfType<Elf>().Sum(elf => elf.CarrotsCarried);
                if (totalElfCarrots >= 30)
                {
                    HistoryLog.Add("🎉 VICTORY! Elfy zebrały 30 marchewek!");
                    Finished = true;
                }
            }
        }

        // 3. ORC ATTACK EFFECT
        if (currentUnit is Orc o)
        {
            // Check if standing on Elf
            var elfOnTile = Map.At(currentPos.Value).OfType<Elf>().FirstOrDefault();
            if (elfOnTile != null)
            {
                elfOnTile.HP--;
                HistoryLog.Add($"👹 Ork zaatakował elfa na polu {currentPos.Value}! (Elf HP: {elfOnTile.HP})");
                
                if (elfOnTile.HP <= 0)
                {
                    HistoryLog.Add("💀 GAME OVER! Elf został pokonany.");
                    Finished = true; // End simulation
                }
            }
        }
        
        // 4. SKELETON KILLS PRINCESS EFFECT
        if (currentUnit is Skeleton skel)
        {
            var princessOnTile = Map.At(currentPos.Value).OfType<Princess>().FirstOrDefault();
            if (princessOnTile != null)
            {
                Map.Remove(princessOnTile, currentPos.Value);
                princessOnTile.Position = null;
                HistoryLog.Add($"💀 Szkielet zabił Księżniczkę na polu {currentPos.Value}!");
            }
        }
        
        // Increment turn index
        _currentMoveIndex++;
        if (_currentMoveIndex >= Moves.Length) Finished = true;
    }
    
    /// <summary>
    /// Find an empty adjacent tile for spawning new units.
    /// </summary>
    private Point? FindEmptyAdjacentTile(Point origin)
    {
        var directions = new[] { Direction.Up, Direction.Right, Direction.Down, Direction.Left };
        var rand = new Random();
        foreach (var dir in directions.OrderBy(_ => rand.Next()))
        {
            var pos = Map.Next(origin, dir);
            if (!pos.Equals(origin) && Map.At(pos.X, pos.Y).Count == 0)
            {
                return pos;
            }
        }
        return null;
    }
    
    /// <summary>
    /// Get the best direction to move from 'from' toward 'to'.
    /// </summary>
    private Direction GetDirectionToward(Point from, Point to)
    {
        int dx = to.X - from.X;
        int dy = to.Y - from.Y;
        
        if (Math.Abs(dx) >= Math.Abs(dy))
        {
            return dx > 0 ? Direction.Right : Direction.Left;
        }
        else
        {
            return dy > 0 ? Direction.Up : Direction.Down;
        }
    }
    
    /// <summary>
    /// Get the best direction to move from 'from' AWAY from 'threat'.
    /// </summary>
    private Direction GetDirectionAway(Point from, Point threat)
    {
        int dx = from.X - threat.X;
        int dy = from.Y - threat.Y;
        
        if (Math.Abs(dx) >= Math.Abs(dy))
        {
            return dx > 0 ? Direction.Right : Direction.Left;
        }
        else
        {
            return dy > 0 ? Direction.Up : Direction.Down;
        }
    }
}
