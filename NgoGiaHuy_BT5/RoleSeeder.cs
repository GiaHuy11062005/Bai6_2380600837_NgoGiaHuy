using Microsoft.AspNetCore.Identity;
using NgoGiaHuy_BT5.Models;
using Microsoft.Extensions.DependencyInjection;

namespace NgoGiaHuy_BT5
{
    public static class RoleSeeder
    {
        public static async Task SeedRolesAndAdminAsync(IServiceProvider serviceProvider)
        {
            var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();

            // 1. Tạo 2 Role Admin và Member
            if (!await roleManager.RoleExistsAsync("Admin"))
                await roleManager.CreateAsync(new IdentityRole("Admin"));

            if (!await roleManager.RoleExistsAsync("Member"))
                await roleManager.CreateAsync(new IdentityRole("Member"));

            // 2. Xử lý tài khoản Admin
            var adminEmail = "admin@gmail.com";
            var adminUser = await userManager.FindByEmailAsync(adminEmail);

            if (adminUser == null)
            {
                adminUser = new ApplicationUser
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    FullName = "Quản trị viên",
                    Address = "Hệ thống"
                };
                await userManager.CreateAsync(adminUser, "Admin@123");
            }

            if (!await userManager.IsInRoleAsync(adminUser, "Admin"))
            {
                await userManager.AddToRoleAsync(adminUser, "Admin");
            }

            // 3. Xử lý tài khoản Member
            var memberEmail = "member@gmail.com";
            var memberUser = await userManager.FindByEmailAsync(memberEmail);

            if (memberUser == null)
            {
                memberUser = new ApplicationUser
                {
                    UserName = memberEmail,
                    Email = memberEmail,
                    FullName = "Thành viên thường",
                    Address = "Khách hàng"
                };
                await userManager.CreateAsync(memberUser, "Member@123");
            }

            if (!await userManager.IsInRoleAsync(memberUser, "Member"))
            {
                await userManager.AddToRoleAsync(memberUser, "Member");
            }

            // --- ĐOẠN CODE THÊM DANH MỤC SÁCH TỰ ĐỘNG ---
            var dbContext = serviceProvider.GetRequiredService<ApplicationDbContext>();

            // Kiểm tra xem trong DB đã có danh mục nào chưa
            if (!dbContext.Categories.Any())
            {
                dbContext.Categories.AddRange(
                    new Category { Name = "Sách Giáo Trình - IT" },
                    new Category { Name = "Tiểu Thuyết - Văn Học" },
                    new Category { Name = "Sách Kỹ Năng - Khởi Nghiệp" },
                    new Category { Name = "Truyện Tranh - Manga" },
                    new Category { Name = "Sách Ngoại Ngữ" }
                );
                await dbContext.SaveChangesAsync();
            }
        }
    }
}