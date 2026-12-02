class Dispatcher
{
    private readonly IReadOnlyList<CarStation> stations;
    private readonly int serveEvery;
    private readonly Logger logger;
    private int arrivals;

    public Dispatcher(IReadOnlyList<CarStation> stations, int serveEvery, Logger logger)
    {
        this.stations = stations;
        this.serveEvery = serveEvery;
        this.logger = logger;
    }

    public void Dispatch(Car car)
    {
        bool added = TryAddCar(car);
        arrivals ++;
        if(arrivals == serveEvery) Finish();
        if(!added) throw new NoStationException(car);
    }

    private bool TryAddCar(Car car)
    {
        foreach(CarStation station in stations)
        {
            if(!station.CanServe(car)) continue;
            if(station.IsFull)
            {
                logger.Warn($"Station {station.Name} is full for car {car.Id}. Trying the next station.");
                continue;
            }
            station.AddCar(car);
            return true;
        }
        return false;
    }

    public void Finish()
    {
        foreach(CarStation station in stations) station.ServeCars();
        arrivals = 0;
    }
}
