class ElectricStation(Logger logger) : IRefuelable
{
    public bool Accepts(CarType type) => type == CarType.Electric;
    public void Refuel(Car car) => logger.Info($"Charging electric car {car.Id} with {car.Consumption} units.");
}
