using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SmartParking.Data;
using SmartParking.Helpers;
using SmartParking.Models;

namespace SmartParking.Pages;

public class SlotsModel : PageModel
{
    [BindProperty(SupportsGet = true)]
    public string? Id { get; set; }

    [BindProperty(SupportsGet = true)]
    public string? Status { get; set; }

    public List<ParkingSlot> Slots => SlotStore.All;

    public ParkingSlot Selected { get; private set; } = null!;

    public int CountOf(SlotStatus status) => Slots.Count(s => s.Status == status);

    public bool IsDimmed(ParkingSlot slot)
        => !string.IsNullOrEmpty(Status) && Ui.SlotClass(slot.Status) != Status;

    public void OnGet()
    {
        Selected = (Id != null ? SlotStore.Find(Id) : null) ?? Slots[0];
    }

    public IActionResult OnPostToggleMaintenance(string id, string? status)
    {
        var slot = SlotStore.Find(id);
        if (slot != null && slot.Status != SlotStatus.Occupied)
        {
            slot.Status = slot.Status == SlotStatus.Maintenance ? SlotStatus.Free : SlotStatus.Maintenance;
        }
        return RedirectToPage(new { id, status });
    }
}
