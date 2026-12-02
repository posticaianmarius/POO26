interface IRefuelable
{
    bool Accepts(CarType type);
    void Refuel(Car car);
}
