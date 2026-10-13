using SmartParking.Models;

namespace SmartParking.Data;

public static class BookingStore
{
    public static readonly List<Booking> All = new()
    {
        new() { Id = "BK1024", Plate = "30A-456.78", Customer = "Nguyễn Minh Anh", SlotCode = "A03", Time = new DateTime(2026, 10, 9, 11, 0, 0), Status = BookingStatus.Confirmed },
        new() { Id = "BK1023", Plate = "51H-123.45", Customer = "Trần Quang Huy",  SlotCode = "A08", Time = new DateTime(2026, 10, 9, 10, 20, 0), Status = BookingStatus.Parked },
        new() { Id = "BK1022", Plate = "59C-987.65", Customer = "Lê Thu Hà",       SlotCode = "B04", Time = new DateTime(2026, 10, 9, 9, 45, 0), Status = BookingStatus.CheckedOut },
        new() { Id = "BK1021", Plate = "50F-210.91", Customer = "Phạm Gia Bảo",    SlotCode = "C06", Time = new DateTime(2026, 10, 9, 9, 30, 0), Status = BookingStatus.Pending },
        new() { Id = "BK1020", Plate = "51K-445.12", Customer = "Vũ Ngọc Linh",    SlotCode = "A07", Time = new DateTime(2026, 10, 9, 9, 10, 0), Status = BookingStatus.Confirmed },
        new() { Id = "BK1019", Plate = "60A-781.24", Customer = "Đặng Quốc Nam",   SlotCode = "B09", Time = new DateTime(2026, 10, 9, 8, 50, 0), Status = BookingStatus.Parked },
        new() { Id = "BK1018", Plate = "51H-908.31", Customer = "Hoàng Yến Nhi",   SlotCode = "C02", Time = new DateTime(2026, 10, 9, 8, 30, 0), Status = BookingStatus.CheckedOut },
    };
}
