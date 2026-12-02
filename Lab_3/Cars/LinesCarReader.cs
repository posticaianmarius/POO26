using System.Globalization;

class LinesCarReader : CarReader
{
    public LinesCarReader(StationStats stats, Logger logger) : base(stats, logger) {}

    public override IEnumerable<Car> Read(string path)
    {
        int lineNumber = 0;
        foreach(string line in File.ReadLines(path))
        {
            lineNumber ++;
            if(string.IsNullOrWhiteSpace(line)) continue;
            
            string[] fields = line.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
            Car? car = ReadCar($"Line {lineNumber}, car '{fields[0]}'", () => Parse(fields));
            if(car is not null) yield return car;
        }
    }

    private static Car Parse(string[] fields)
    {
        if(fields.Length != 5) throw new InvalidCarException($"expected five fields, got {fields.Length}.");
        if(!int.TryParse(fields[0], NumberStyles.Integer, CultureInfo.InvariantCulture, out int id)) throw new InvalidCarException("id must be an integer.");
        if(!bool.TryParse(fields[3], out bool isDining)) throw new InvalidCarException($"isDining must be true or false, got '{fields[3]}'.");
        if(!int.TryParse(fields[4], NumberStyles.Integer, CultureInfo.InvariantCulture, out int consumption)) throw new InvalidCarException($"consumption must be an integer, got '{fields[4]}'.");
        return CreateCar(id, fields[1], fields[2], isDining, consumption);
    }
}
