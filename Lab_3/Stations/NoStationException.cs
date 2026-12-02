class NoStationException : Exception
{
    public NoStationException(Car car) : base($"No station for car {car.Id} ({car.Type}, {car.Passengers}, dining {car.IsDining}).") {}
}
