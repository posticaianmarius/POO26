using System.Text.Json;

if(args is ["--check-queues"]) {CheckQueues(); return 0;}
if(args.Length != 1) {Console.Error.WriteLine("Usage: dotnet run -- <stations.conf> | --check-queues"); return 1;}

try
{
    string stats = Run(args[0]);
    Console.WriteLine(stats);
    return 0;
}
catch(Exception exception) when(exception is ConfigException or IOException or UnauthorizedAccessException or JsonException)
{
    Console.Error.WriteLine($"ERROR: {exception.Message}");
    return 1;
}

static string Run(string configPath)
{
    Config config = Config.Load(configPath);

    string inputPath = config.ResolvePath(config["input"] ?? throw new ConfigException("The input setting is required."));
    int serveEvery = config.GetInteger("serve.every") ?? 5;

    if(serveEvery < 1) throw new ConfigException("serve.every must be positive.");
    
    int? seed = config.GetInteger("seed");

    using LoggerFactory loggerFactory = new LoggerFactory(config);
    Logger logger = loggerFactory.Create("Dispatcher");
    
    StationStats stats = new StationStats();
    ICarReader reader = Path.GetExtension(inputPath).ToLowerInvariant() switch
    {
        ".txt" => new LinesCarReader(stats, loggerFactory.Create("LinesCarReader")),
        ".json" => new JsonCarReader(stats, loggerFactory.Create("JsonCarReader")),
        _ => throw new ConfigException("The input file must have a .txt or .json extension.")
    };
    
    StationFactory stationFactory = new StationFactory(loggerFactory, stats);
    Dispatcher dispatcher = new Dispatcher(stationFactory.BuildStations(config), serveEvery, logger);
    foreach(Car car in reader.Read(inputPath))
    {
        try {dispatcher.Dispatch(car);}
        catch(NoStationException exception)
        {
            logger.Error(exception.Message);
            stats.RecordUnserved();
        }
    }
    dispatcher.Finish();

    string result = stats.ToJson(seed);
    logger.Info($"Final statistics: {result}");
    return result;
}

static void CheckQueues()
{
    IQueue<int>[] queues = [new CircularQueue<int>(2), new LinkedQueue<int>(), new ArrayQueue<int>(2)];

    foreach(IQueue<int> queue in queues)
    {
        queue.Enqueue(1);
        queue.Enqueue(2);

        if(queue.IsFull)
        {
            try
            {
                queue.Enqueue(3);
                throw new InvalidOperationException("A full queue accepted another item.");
            }
            catch(QueueFullException) {}
        }
        else queue.Enqueue(3);

        int first = queue.Dequeue();
        if(queue.Size == 1) queue.Enqueue(3);

        if(first != 1 || queue.Dequeue() != 2 || queue.Dequeue() != 3 || !queue.IsEmpty) throw new InvalidOperationException($"{queue.GetType().Name} failed the FIFO check.");

        try {queue.Dequeue();}
        catch(InvalidOperationException) when(queue.IsEmpty) {continue;}

        throw new InvalidOperationException("An empty queue returned an item.");
    }
    
    Console.WriteLine("All three queue implementations passed.");
}
