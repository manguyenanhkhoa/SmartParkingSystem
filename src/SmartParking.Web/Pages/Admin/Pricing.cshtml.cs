using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartParking.Application.Abstractions;
using SmartParking.Domain;

namespace SmartParking.Web.Pages.Admin;

public class PricingModel : AppPageModel
{
    private readonly IAppDbContext _db;

    public PricingModel(IAppDbContext db)
    {
        _db = db;
    }

    public class RuleInput
    {
        public VehicleType Type { get; set; }
        public decimal PricePerHour { get; set; } = 10000;
        public decimal MaxPerDay { get; set; } = 100000;
    }

    public class PromoInput
    {
        public string Code { get; set; } = "";
        public string Description { get; set; } = "";
        public int DiscountPercent { get; set; } = 10;
        public DateTime ValidFrom { get; set; }
        public DateTime ValidTo { get; set; }
    }

    public class MethodInput
    {
        public string Code { get; set; } = "";
        public string Name { get; set; } = "";
    }

    [BindProperty]
    public RuleInput NewRule { get; set; } = new();

    [BindProperty]
    public PromoInput NewPromo { get; set; } = new();

    [BindProperty]
    public MethodInput NewMethod { get; set; } = new();

    public List<PricingRule> Rules { get; private set; } = new();
    public List<Promotion> Promotions { get; private set; } = new();
    public List<PaymentMethod> Methods { get; private set; } = new();

    public async Task OnGetAsync()
    {
        NewPromo.ValidFrom = DateTime.Today;
        NewPromo.ValidTo = DateTime.Today.AddDays(30);
        await LoadAsync();
    }

    public async Task<IActionResult> OnPostAddRuleAsync()
    {
        if (NewRule.PricePerHour <= 0)
        {
            FlashError("Giá theo giờ phải lớn hơn 0.");
            return RedirectToPage();
        }

        _db.PricingRules.Add(new PricingRule { VehicleType = NewRule.Type, PricePerHour = NewRule.PricePerHour, MaxPerDay = NewRule.MaxPerDay });
        await _db.SaveChangesAsync();
        FlashOk("Đã thêm bảng giá. Lưu ý: nếu có nhiều bảng giá đang bật cho cùng loại xe, hệ thống lấy bảng đầu tiên.");
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostToggleRuleAsync(int id)
    {
        var rule = await _db.PricingRules.FindAsync(id);
        if (rule != null)
        {
            rule.IsActive = !rule.IsActive;
            await _db.SaveChangesAsync();
        }
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostAddPromoAsync()
    {
        var code = (NewPromo.Code ?? "").Trim().ToUpperInvariant();
        if (code.Length == 0 || NewPromo.DiscountPercent < 1 || NewPromo.DiscountPercent > 100 || NewPromo.ValidTo < NewPromo.ValidFrom)
        {
            FlashError("Thông tin khuyến mãi không hợp lệ.");
            return RedirectToPage();
        }
        if (await _db.Promotions.AnyAsync(p => p.Code == code))
        {
            FlashError("Mã khuyến mãi đã tồn tại.");
            return RedirectToPage();
        }

        _db.Promotions.Add(new Promotion
        {
            Code = code,
            Description = NewPromo.Description ?? "",
            DiscountPercent = NewPromo.DiscountPercent,
            ValidFrom = NewPromo.ValidFrom,
            ValidTo = NewPromo.ValidTo.Date.AddDays(1).AddSeconds(-1)
        });
        await _db.SaveChangesAsync();
        FlashOk("Đã thêm khuyến mãi " + code);
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostTogglePromoAsync(int id)
    {
        var promo = await _db.Promotions.FindAsync(id);
        if (promo != null)
        {
            promo.IsActive = !promo.IsActive;
            await _db.SaveChangesAsync();
        }
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostAddMethodAsync()
    {
        var code = (NewMethod.Code ?? "").Trim().ToUpperInvariant();
        if (code.Length == 0 || string.IsNullOrWhiteSpace(NewMethod.Name))
        {
            FlashError("Vui lòng nhập mã và tên phương thức.");
            return RedirectToPage();
        }
        if (await _db.PaymentMethods.AnyAsync(m => m.Code == code))
        {
            FlashError("Mã phương thức đã tồn tại.");
            return RedirectToPage();
        }

        _db.PaymentMethods.Add(new PaymentMethod { Code = code, Name = NewMethod.Name.Trim() });
        await _db.SaveChangesAsync();
        FlashOk("Đã thêm phương thức thanh toán.");
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostToggleMethodAsync(int id)
    {
        var method = await _db.PaymentMethods.FindAsync(id);
        if (method != null)
        {
            method.IsActive = !method.IsActive;
            await _db.SaveChangesAsync();
        }
        return RedirectToPage();
    }

    private async Task LoadAsync()
    {
        Rules = await _db.PricingRules.OrderBy(r => r.VehicleType).ThenBy(r => r.Id).AsNoTracking().ToListAsync();
        Promotions = await _db.Promotions.OrderByDescending(p => p.ValidTo).AsNoTracking().ToListAsync();
        Methods = await _db.PaymentMethods.OrderBy(m => m.Id).AsNoTracking().ToListAsync();
    }
}
