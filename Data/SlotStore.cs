using SmartParking.Models;

namespace SmartParking.Data;

public static class SlotStore
{
    public static readonly List<ParkingSlot> All = Build();

    public static ParkingSlot? Find(string code) => All.FirstOrDefault(s => s.Code == code);

    private static List<ParkingSlot> Build()
    {
        var zones = new Dictionary<string, string>
        {
            ["A"] = "ffoofforfm",
            ["B"] = "foofrofoff",
            ["C"] = "ooffmfofro"
        };
        var plates = new[] { "51H-123.45", "30A-456.78", "59C-987.65", "50F-210.91", "51K-445.12", "60A-781.24" };
        var list = new List<ParkingSlot>();
        var next = 0;

        foreach (var (zone, pattern) in zones)
        {
            for (var i = 0; i < pattern.Length; i++)
            {
                var status = pattern[i] switch
                {
                    'f' => SlotStatus.Free,
                    'o' => SlotStatus.Occupied,
                    'r' => SlotStatus.Reserved,
                    _ => SlotStatus.Maintenance
                };
                var occupied = status == SlotStatus.Occupied;

                list.Add(new ParkingSlot
                {
                    Code = $"{zone}{i + 1:00}",
                    Zone = zone,
                    Status = status,
                    Plate = occupied ? plates[next++ % plates.Length] : null,
                    EntryTime = occupied ? new DateTime(2026, 10, 9, 8 + i % 3, 10 + i * 4, 0) : null,
                    Sensor = zone == "A" ? "S3-01" : zone == "B" ? "S3-02" : "S3-03"
                });
            }
        }

        return list;
    }
}
