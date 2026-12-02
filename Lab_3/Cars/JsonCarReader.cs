using System.Text.Json;

class JsonCarReader : CarReader
{
    public JsonCarReader(StationStats stats, Logger logger) : base(stats, logger) {}

    public override IEnumerable<Car> Read(string path)
    {
        using FileStream file = File.OpenRead(path);
        using JsonDocument document = JsonDocument.Parse(file);
        JsonElement records = document.RootElement;
        if(records.ValueKind == JsonValueKind.Object && records.TryGetProperty("cars", out JsonElement cars)) records = cars;
        if(records.ValueKind != JsonValueKind.Array) throw new JsonException("The car file must contain a JSON array of cars.");

        int index = 0;
        foreach(JsonElement record in records.EnumerateArray())
        {
            index ++;
            string location = $"JSON entry {index}";
            if(record.ValueKind == JsonValueKind.Object && record.TryGetProperty("id", out JsonElement id) && id.ValueKind == JsonValueKind.Number) location += $", car {id.GetRawText()}";
            Car? car = ReadCar(location, () => Parse(record));
            if(car is not null) yield return car;
        }
    }

    private static Car Parse(JsonElement record)
    {
        if(record.ValueKind != JsonValueKind.Object) throw new InvalidCarException("expected a car object.");
        int id = ReadInteger(record, "id");
        string type = ReadString(record, "type");
        string passengers = ReadString(record, "passengers");
        JsonElement dining = ReadField(record, "isDining");
        if(dining.ValueKind is not (JsonValueKind.True or JsonValueKind.False)) throw new InvalidCarException("isDining must be true or false.");
        return CreateCar(id, type, passengers, dining.GetBoolean(), ReadInteger(record, "consumption"));
    }

    private static JsonElement ReadField(JsonElement record, string name)
    {
        if(!record.TryGetProperty(name, out JsonElement value)) throw new InvalidCarException($"missing field '{name}'.");
        if(value.ValueKind == JsonValueKind.Null) throw new InvalidCarException($"'{name}' is null.");
        return value;
    }

    private static int ReadInteger(JsonElement record, string name)
    {
        JsonElement value = ReadField(record, name);
        if(value.ValueKind == JsonValueKind.Number && value.TryGetInt32(out int number)) return number;
        throw new InvalidCarException($"'{name}' must be an integer.");
    }

    private static string ReadString(JsonElement record, string name)
    {
        JsonElement value = ReadField(record, name);
        if(value.ValueKind == JsonValueKind.String) return value.GetString()!;
        throw new InvalidCarException($"'{name}' must be a string.");
    }
}
