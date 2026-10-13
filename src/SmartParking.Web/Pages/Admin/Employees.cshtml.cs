using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartParking.Application.Abstractions;
using SmartParking.Domain;

namespace SmartParking.Web.Pages.Admin;

public class EmployeesModel : AppPageModel
{
    private readonly IAppDbContext _db;

    public EmployeesModel(IAppDbContext db)
    {
        _db = db;
    }

    public class EmployeeInput
    {
        public string FullName { get; set; } = "";
        public string Position { get; set; } = "";
        public string Phone { get; set; } = "";
    }

    public class ShiftInput
    {
        public int EmployeeId { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public string? Note { get; set; }
    }

    [BindProperty]
    public EmployeeInput NewEmployee { get; set; } = new();

    [BindProperty]
    public ShiftInput NewShift { get; set; } = new();

    public List<Employee> Employees { get; private set; } = new();
    public List<Shift> Shifts { get; private set; } = new();

    public async Task OnGetAsync()
    {
        var start = DateTime.Today.AddHours(6);
        NewShift.StartTime = start;
        NewShift.EndTime = start.AddHours(8);
        await LoadAsync();
    }

    public async Task<IActionResult> OnPostAddEmployeeAsync()
    {
        if (string.IsNullOrWhiteSpace(NewEmployee.FullName))
        {
            FlashError("Vui lòng nhập họ tên nhân viên.");
            return RedirectToPage();
        }

        _db.Employees.Add(new Employee
        {
            FullName = NewEmployee.FullName.Trim(),
            Position = NewEmployee.Position ?? "",
            Phone = NewEmployee.Phone ?? ""
        });
        await _db.SaveChangesAsync();
        FlashOk("Đã thêm nhân viên.");
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostToggleEmployeeAsync(int id)
    {
        var employee = await _db.Employees.FindAsync(id);
        if (employee != null)
        {
            employee.IsActive = !employee.IsActive;
            await _db.SaveChangesAsync();
        }
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostAddShiftAsync()
    {
        if (NewShift.EndTime <= NewShift.StartTime)
        {
            FlashError("Giờ kết thúc phải sau giờ bắt đầu.");
            return RedirectToPage();
        }
        if (!await _db.Employees.AnyAsync(e => e.Id == NewShift.EmployeeId))
        {
            FlashError("Vui lòng chọn nhân viên.");
            return RedirectToPage();
        }

        var lot = await _db.ParkingLots.OrderBy(l => l.Id).FirstOrDefaultAsync();
        _db.Shifts.Add(new Shift
        {
            EmployeeId = NewShift.EmployeeId,
            ParkingLotId = lot?.Id,
            StartTime = NewShift.StartTime,
            EndTime = NewShift.EndTime,
            Note = NewShift.Note ?? ""
        });
        await _db.SaveChangesAsync();
        FlashOk("Đã thêm ca làm.");
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostDeleteShiftAsync(int id)
    {
        var shift = await _db.Shifts.FindAsync(id);
        if (shift != null)
        {
            _db.Shifts.Remove(shift);
            await _db.SaveChangesAsync();
        }
        return RedirectToPage();
    }

    private async Task LoadAsync()
    {
        Employees = await _db.Employees.OrderBy(e => e.FullName).AsNoTracking().ToListAsync();
        Shifts = await _db.Shifts
            .Include(s => s.Employee).Include(s => s.ParkingLot)
            .OrderByDescending(s => s.StartTime)
            .Take(30)
            .AsNoTracking()
            .ToListAsync();
    }
}
