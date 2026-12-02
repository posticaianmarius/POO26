using System.Text.Json;

class StationStats
{
    private long total;
    private long rejected;
    private long unserved;
    private long served;
    private long electric;
    private long electricConsumption;
    private long gasConsumption;
    private long people;
    private long peopleDining;
    private long robotsDining;

    public void RecordRead() => total ++;
    public void RecordRejected() => rejected ++;
    public void RecordUnserved() => unserved ++;

    public void RecordServed(Car car)
    {
        served ++;
        if(car.Type == CarType.Electric)
        {
            electric ++;
            electricConsumption += car.Consumption;
        }
        else gasConsumption += car.Consumption;

        if(car.Passengers == Passengers.People)
        {
            people ++;
            if(car.IsDining) peopleDining ++;
        }
        else if(car.IsDining) robotsDining ++;
    }

    public string ToJson(int? seed)
    {
        var result = new
        {
            SEED = seed,
            TOTAL = total,
            REJECTED = rejected,
            ELECTRIC = electric,
            GAS = served - electric,
            PEOPLE = people,
            ROBOTS = served - people,
            DINING = peopleDining + robotsDining,
            NOT_DINING = served - peopleDining - robotsDining,
            DINING_BY = new {PEOPLE = peopleDining, ROBOTS = robotsDining},
            CONSUMPTION = new {ELECTRIC = electricConsumption, GAS = gasConsumption},
            SERVED = served,
            UNSERVED = unserved
        };
        return JsonSerializer.Serialize(result);
    }
}
