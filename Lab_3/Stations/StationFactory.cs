using System.Globalization;

class StationFactory
{
    private readonly LoggerFactory loggerFactory;
    private readonly StationStats stats;

    public StationFactory(LoggerFactory loggerFactory, StationStats stats)
    {
        this.loggerFactory = loggerFactory;
        this.stats = stats;
    }

    public IReadOnlyList<CarStation> BuildStations(Config config)
    {
        List<CarStation> stations = [];
        Logger logger = loggerFactory.Create("StationFactory");
        foreach(var entry in config.Stations)
        {
            string name = entry.Key["station.".Length..];
            try {stations.Add(Create(name, entry.Value));}
            catch(ConfigException exception) {logger.Error($"{entry.Key}: {exception.Message}");}
        }
        return stations;
    }

    private CarStation Create(string name, string value)
    {
        if(name.Length == 0) throw new ConfigException("A station name is required.");
        
        string[] fields = value.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
        if(fields.Length is < 3 or > 4) throw new ConfigException("Expected fuel, restaurant, queue and optional capacity.");

        Logger logger = loggerFactory.Create(name);
        IRefuelable fuel = fields[0].ToUpperInvariant() switch
        {
            "ELECTRIC" => new ElectricStation(logger),
            "GAS" => new GasStation(logger),
            _ => throw new ConfigException($"Unknown fuel type '{fields[0]}'.")
        };

        IDineable dining = fields[1].ToUpperInvariant() switch
        {
            "PEOPLE" => new PeopleDinner(logger),
            "ROBOTS" => new RobotDinner(logger),
            "NONE" => new NoDining(),
            _ => throw new ConfigException($"Unknown restaurant type '{fields[1]}'.")
        };
        
        IQueue<Car> queue = CreateQueue(fields[2], fields.Length == 4 ? fields[3] : null);
        logger.Info($"Built station {name}: fuel {fields[0]}, restaurant {fields[1]}, queue {fields[2]}.");
        return new CarStation(name, queue, fuel, dining, stats, logger);
    }

    private static IQueue<Car> CreateQueue(string type, string? capacityText)
    {
        int? capacity = null;
        if(capacityText is not null)
        {
            if(!int.TryParse(capacityText, NumberStyles.Integer, CultureInfo.InvariantCulture, out int value) || value < 0 || value > Array.MaxLength) throw new ConfigException($"Invalid queue capacity '{capacityText}'.");
            capacity = value;
        }
        
        return type.ToLowerInvariant() switch
        {
            "circular" when capacity > 0 => new CircularQueue<Car>(capacity.Value),
            "circular" => throw new ConfigException("A circular queue requires a positive capacity."),
            "linked" when capacity is null or 0 => new LinkedQueue<Car>(),
            "linked" => throw new ConfigException("A linked queue has no capacity. Omit it or use 0."),
            "array" when capacity is null => new ArrayQueue<Car>(),
            "array" when capacity > 0 => new ArrayQueue<Car>(capacity.Value),
            "array" => throw new ConfigException("An array queue requires a positive initial capacity."),
            _ => throw new ConfigException($"Unknown queue type '{type}'.")
        };
    }
}
