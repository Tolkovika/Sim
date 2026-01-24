using Simulator;
using Simulator.Maps;

namespace SimWeb.Services;

/// <summary>
/// Singleton service managing simulation state across requests.
/// </summary>
public class GameService
{
    private Simulation? _simulation;
    private readonly object _lock = new();
    
    public int CurrentTurn { get; private set; } = 0;
    public List<string> EventLog { get; } = new();
    
    public Simulation? Simulation
    {
        get
        {
            lock (_lock)
            {
                return _simulation;
            }
        }
    }
    
    public bool IsInitialized => _simulation != null;

    public void EnsureInitialized()
    {
        lock (_lock)
        {
            if (_simulation == null)
            {
                Reset();
            }
        }
    }
    
    public void Reset()
    {
        lock (_lock)
        {
            var (map, mappables, points, moves) = SimulationScenarios.GetGameDemo();
            _simulation = new Simulation(map, mappables, points, moves);
            CurrentTurn = 0;
            EventLog.Clear();
            EventLog.Add("🎮 Symulacja rozpoczęta! (Tryb Gry)");
        }
    }
    
    /// <summary>
    /// Starts a custom game with selected characters.
    /// </summary>
    public void StartCustomGame(List<(string Type, string Name)> characters)
    {
        lock (_lock)
        {
            SmallSquareMap map = new(8);
            List<IMappable> mappables = new();
            List<Point> points = new();
            
            int index = 0;
            var positions = new Point[] {
                new(0, 0), new(7, 0), new(0, 7), new(7, 7),
                new(3, 3), new(4, 4), new(2, 5), new(5, 2)
            };
            
            foreach (var (type, name) in characters)
            {
                IMappable? creature = null;
                try
                {
                    creature = type switch
                    {
                        "Elf" => new Elf(name ?? "Elf"),
                        "Orc" => new Orc(name ?? "Orc"),
                        "Rabbit" => new Animals { Description = name ?? "Rabbit", Size = 3, Carrots = 10 },
                        "Eagle" => new Birds { Description = name ?? "Eagle", Size = 3, CanFly = true },
                        "Ostrich" => new Birds { Description = name ?? "Ostrich", Size = 4, CanFly = false },
                        "Cat" => new Cat(name ?? "Cat"),
                        "Princess" => new Princess(name ?? "Princess"),
                        "Skeleton" => new Skeleton(name ?? "Skeleton"),
                        _ => null
                    };
                }
                catch
                {
                    // Skip invalid characters
                }
                
                if (creature != null && index < positions.Length)
                {
                    mappables.Add(creature);
                    points.Add(positions[index]);
                    index++;
                }
            }
            
            if (mappables.Count < 2)
            {
                Reset();
                return;
            }
            
            string moves = "urdlurdlurdlurdlurdlurdlurdlur"; // 30 moves
            _simulation = new Simulation(map, mappables, points, moves);
            CurrentTurn = 0;
            EventLog.Clear();
            EventLog.Add("🎮 Symulacja niestandardowa rozpoczęta!");
        }
    }
    
    /// <summary>
    /// Advances simulation by one turn. Returns true if successful, false if finished.
    /// </summary>
    public bool NextTurn()
    {
        lock (_lock)
        {
            if (_simulation == null || _simulation.Finished)
                return false;
            
            try
            {
                var mappable = _simulation.CurrentMappable.ToString();
                var direction = _simulation.CurrentMoveName;
                
                _simulation.Turn();
                CurrentTurn++;
                
                // Log the event
                string dirName = direction switch
                {
                    "u" => "↑ Góra",
                    "d" => "↓ Dół",
                    "l" => "← Lewo",
                    "r" => "→ Prawo",
                    _ => direction
                };
                // SimCore Logic logs most things now, but we can keep movement log if not redundant
                // EventLog.Add($"[T{CurrentTurn}] {mappable} → {dirName}");
                
                // Pull logs from Simulation history
                foreach (var log in _simulation.HistoryLog)
                {
                     if (!EventLog.Contains(log)) EventLog.Add(log);
                }
                
                // Keep last 20 entries
                
                // Keep last 20 entries
                while (EventLog.Count > 20)
                    EventLog.RemoveAt(0);
                
                return true;
            }
            catch
            {
                return false;
            }
        }
    }
    
    /// <summary>
    /// Gets current map state as a 2D array of symbol lists for JSON serialization.
    /// </summary>
    public object GetMapState()
    {
        lock (_lock)
        {
            if (_simulation == null)
                return new { error = "Not initialized" };
            
            var map = _simulation.Map;
            var cells = new List<object>();
            
            for (int y = map.SizeY - 1; y >= 0; y--)
            {
                for (int x = 0; x < map.SizeX; x++)
                {
                    var items = map.At(x, y);
                    var unitInfos = items.Select(m => new
                    {
                        symbol = m.Symbol.ToString(),
                        name = m.ToString(),
                        type = m.GetType().Name,
                        hp = (m as Elf)?.HP,
                        maxHp = (m is Elf) ? 3 : (int?)null
                    }).ToList();

                    var feathers = map.GetFeathers(new Point(x, y));
                    var dust = map.GetDust(new Point(x, y));
                    var footprints = map.GetFootprints(new Point(x, y));
                    var carrots = map.GetCarrots(new Point(x, y));
                    var meat = 0; // Meat not supported
                    
                    cells.Add(new { x, y, units = unitInfos, feathers, dust, footprints, carrots, meat });
                }
            }
            
            return new
            {
                turn = CurrentTurn,
                finished = _simulation.Finished,
                sizeX = map.SizeX,
                sizeY = map.SizeY,
                cells,
                events = EventLog.TakeLast(10).Reverse().ToList(),
                isDay = (CurrentTurn % 2 != 0), // Night on even turns, Day on odd
                elfCarrots = _simulation.Mappables.OfType<Elf>().FirstOrDefault()?.CarrotsCarried ?? 0,
                rabbitCarrots = _simulation.Mappables.OfType<Animals>().Where(a => a.IsRabbit).Sum(a => a.Carrots)
            };
        }
    }
}
