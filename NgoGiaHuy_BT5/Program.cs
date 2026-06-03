using NgoGiaHuy_BT5.Models;
using NgoGiaHuy_BT5.Repository;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using NgoGiaHuy_BT5; // Namespace chứa RoleSeeder

var builder = WebApplication.CreateBuilder(args);

// Cấu hình Database (Đã thêm CommandTimeout để chống Timeout)
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection"),
        sqlOptions => sqlOptions.CommandTimeout(120)
    ));

// Cấu hình Identity bắt buộc phải có cả ApplicationUser và IdentityRole
builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options => {
    options.SignIn.RequireConfirmedAccount = false;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequireDigit = false;
    options.Password.RequireUppercase = false;
})
.AddEntityFrameworkStores<ApplicationDbContext>()
.AddDefaultUI()
.AddDefaultTokenProviders();

// Đăng ký Repository
builder.Services.AddScoped<IProductRepository, EFProductRepository>();
builder.Services.AddScoped<ICategoryRepository, EFCategoryRepository>();

builder.Services.AddControllersWithViews();
builder.Services.AddRazorPages(); // Cần thiết cho Identity UI

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication(); // BẮT BUỘC CÓ KHI DÙNG IDENTITY
app.UseAuthorization();

// Routing cho Area (Admin)
app.MapControllerRoute(
    name: "areas",
    pattern: "{area:exists}/{controller=Product}/{action=Index}/{id?}");

// Routing mặc định
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Product}/{action=Index}/{id?}");

app.MapRazorPages(); // Map Razor Pages cho các trang Đăng nhập/Đăng ký

// --- ĐOẠN GỌI SEEDER ĐÃ ĐƯỢC CHUYỂN XUỐNG ĐÂY ---
// Đặt đoạn này NGAY TRƯỚC dòng app.Run();
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        // Gọi hàm Seeder bằng await để tránh gây Deadlock khi khởi động
        await RoleSeeder.SeedRolesAndAdminAsync(services);
    }
    catch (Exception ex)
    {
        // In ra lỗi cụ thể nếu có vấn đề thay vì crash thẳng
        Console.WriteLine("Lỗi khi chạy Seeder: " + ex.Message);
    }
}

app.Run();