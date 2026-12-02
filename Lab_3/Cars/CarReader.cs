abstract class CarReader : ICarReader
{
    private readonly StationStats stats;
    private readonly Logger logger;

    protected CarReader(StationStats stats, Logger logger)
    {
        this.stats = stats;
        this.logger = logger;
    }

    public abstract IEnumerable<Car> Read(string path);

    // Handle one record at a time so a broken car never stops the reader.
    protected Car? ReadCar(string location, Func<Car> parse)
    {
        stats.RecordRead();
        try
        {
            Car car = parse();
            logger.Trace($"Read car {car.Id}.");
            return car;
        }
        catch(InvalidCarException exception)
        {
            stats.RecordRejected();
            logger.Error($"{location}: {exception.Message}");
            return null;
        }
    }

    protected static Car CreateCar(int id, string type, string passengers, bool isDining, int consumption)
    {
        if(id < 1) throw new InvalidCarException("id must be a positive integer.");
        if(consumption < 0) throw new InvalidCarException($"car {id} has negative consumption.");
        return new Car(id, Car.ParseType(type), Car.ParsePassengers(passengers), isDining, consumption);
    }
}
