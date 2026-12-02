class PeopleDinner(Logger logger) : IDineable
{
    public bool Accepts(Passengers passengers) => passengers == Passengers.People;
    public void ServeDinner(Car car) => logger.Info($"Serving dinner to people in car {car.Id}.");
}
