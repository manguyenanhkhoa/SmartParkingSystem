using System.Text;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using SmartParking.Application;
using SmartParking.Application.Abstractions;
using SmartParking.Domain;
using SmartParking.Infrastructure;
using SmartParking.Infrastructure.Persistence;
using SmartParking.Web.Hubs;
using SmartParking.Web.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

builder.Services.AddRazorPages(options =>
{
    options.Conventions.AuthorizeFolder("/");
    options.Conventions.AllowAnonymousToPage("/Account/Login");
    options.Conventions.AllowAnonymousToPage("/Account/Register");
    options.Conventions.AllowAnonymousToPage("/Account/AccessDenied");
    options.Conventions.AuthorizeFolder("/Staff", "StaffOrAdmin");
    options.Conventions.AuthorizeFolder("/Admin", "AdminOnly");
    // Dashboard chứa doanh thu và thống kê toàn hệ thống: chỉ Admin được xem.
    options.Conventions.AuthorizePage("/Index", "AdminOnly");
    // Ví và danh sách xe là dữ liệu cá nhân của Customer.
    options.Conventions.AuthorizePage("/Bookings/Index", "CustomerOnly");
    options.Conventions.AuthorizePage("/Bookings/Vehicles", "CustomerOnly");
    options.Conventions.AuthorizePage("/Payments/Wallet", "CustomerOnly");
    // Tạo/sửa bãi, khu vực và vị trí đỗ là quyền quản trị; Staff chỉ vận hành phiên gửi xe.
    options.Conventions.AuthorizePage("/Staff/ManageParking", "AdminOnly");
});

builder.Services.AddControllers().AddJsonOptions(options =>
{
    options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
});

builder.Services
    .AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Account/Login";
        options.AccessDeniedPath = "/Account/AccessDenied";
    })
    .AddJwtBearer(JwtBearerDefaults.AuthenticationScheme, options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidAudience = builder.Configuration["Jwt:Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]!))
        };
    });

builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("AdminOnly", policy => policy.RequireRole(RoleNames.Admin));
    options.AddPolicy("StaffOrAdmin", policy => policy.RequireRole(RoleNames.Admin, RoleNames.Staff));
    options.AddPolicy("CustomerOnly", policy => policy.RequireRole(RoleNames.Customer));
});

builder.Services.AddHealthChecks();

builder.Services.AddSignalR();
builder.Services.AddSingleton<IRealtimeNotifier, SignalRNotifier>();
builder.Services.AddHostedService<SensorSimulator>();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo { Title = "SmartParking API", Version = "v1" });
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Dán access token (lấy từ /api/auth/login) vào đây"
    });
    options.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme { Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" } },
            Array.Empty<string>()
        }
    });
});

var app = builder.Build();

await DbSeeder.InitializeAsync(app.Services);

app.UseSwagger();
app.UseSwaggerUI();

app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

app.MapHealthChecks("/healthz").AllowAnonymous();
app.MapRazorPages();
app.MapControllers();
app.MapHub<ParkingHub>("/hubs/parking");

app.Run();
