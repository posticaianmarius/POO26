enum CarType {Electric, Gas}
enum Passengers {People, Robots}

record Car(int Id, CarType Type, Passengers Passengers, bool IsDining, int Consumption)
{
    public static CarType ParseType(string value) => value.ToUpperInvariant() switch
    {
        "ELECTRIC" => CarType.Electric,
        "GAS" => CarType.Gas,
        _ => throw new InvalidCarException($"unknown fuel type '{value}'.")
    };

    public static Passengers ParsePassengers(string value) => value.ToUpperInvariant() switch
    {
        "PEOPLE" => Passengers.People,
        "ROBOTS" => Passengers.Robots,
        _ => throw new InvalidCarException($"unknown passenger type '{value}'.")
    };
}
