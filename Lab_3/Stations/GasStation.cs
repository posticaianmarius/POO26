class GasStation(Logger logger) : IRefuelable
{
    public bool Accepts(CarType type) => type == CarType.Gas;
    public void Refuel(Car car) => logger.Info($"Refueling gas car {car.Id} with {car.Consumption} units.");
}
