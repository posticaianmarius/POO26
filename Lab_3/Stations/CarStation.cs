class CarStation
{
    private readonly IQueue<Car> queue;
    private readonly IRefuelable fuel;
    private readonly IDineable dining;
    private readonly StationStats stats;
    private readonly Logger logger;

    public string Name {get;}
    public bool IsFull => queue.IsFull;

    public CarStation(string name, IQueue<Car> queue, IRefuelable fuel, IDineable dining, StationStats stats, Logger logger)
    {
        Name = name;
        this.queue = queue;
        this.fuel = fuel;
        this.dining = dining;
        this.stats = stats;
        this.logger = logger;
    }

    public bool CanServe(Car car) => fuel.Accepts(car.Type) && (!car.IsDining || dining.Accepts(car.Passengers));

    public void AddCar(Car car)
    {
        queue.Enqueue(car);
        logger.Trace($"Added car {car.Id} to {Name}.");
    }

    public void ServeCars()
    {
        int count = queue.Size;
        while(!queue.IsEmpty)
        {
            Car car = queue.Dequeue();
            if(car.IsDining) dining.ServeDinner(car);
            fuel.Refuel(car);
            stats.RecordServed(car);
        }
        if(count > 0) logger.Info($"Station {Name} served {count} cars.");
    }
}
