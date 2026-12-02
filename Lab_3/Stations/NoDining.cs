class NoDining : IDineable
{
    public bool Accepts(Passengers passengers) => false;
    public void ServeDinner(Car car) {}
}
