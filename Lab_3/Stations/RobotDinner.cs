class RobotDinner(Logger logger) : IDineable
{
    public bool Accepts(Passengers passengers) => passengers == Passengers.Robots;
    public void ServeDinner(Car car) => logger.Info($"Serving dinner to robots in car {car.Id}.");
}
