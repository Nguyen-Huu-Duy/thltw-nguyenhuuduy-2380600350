using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Webbanhang.Models;
using Webbanhang.Repositories;

var builder = WebApplication.CreateBuilder(args);

// Đăng ký kết nối SQL Server Express cho DbContext
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// =================================================================
// CẤU HÌNH IDENTITY HỖ TRỢ PHÂN QUYỀN (ROLE) VÀ APPLICATIONUSER
// =================================================================
builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
{
    // Cấu hình độ bảo mật mật khẩu đơn giản để dễ test bài
    options.SignIn.RequireConfirmedAccount = false; // Tắt xác thực email để dễ test
    options.Password.RequireDigit = false;
    options.Password.RequiredLength = 6;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequireUppercase = false;
    options.Password.RequireLowercase = false;

    // Cấu hình Khóa tài khoản (Lockout) khi nhập sai
    options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);
    options.Lockout.MaxFailedAccessAttempts = 5;
})
.AddEntityFrameworkStores<ApplicationDbContext>()
.AddDefaultTokenProviders();

// 🛠 KHỬ LỖI IEmailSender: Đăng ký dịch vụ gửi Mail giả lập (Bỏ qua bước gửi mail thật)
builder.Services.AddSingleton<Microsoft.AspNetCore.Identity.UI.Services.IEmailSender, FakeEmailSender>();

// Đường dẫn mặc định khi hệ thống chuyển hướng đăng nhập
builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = $"/Identity/Account/Login";
    options.LogoutPath = $"/Identity/Account/Logout";
    options.AccessDeniedPath = $"/Identity/Account/AccessDenied";
});

// Đăng ký các dịch vụ Controller, Razor Pages và Session
builder.Services.AddControllersWithViews();
builder.Services.AddRazorPages();

builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

// Đăng ký các dịch vụ Repository chạy bằng SQL Server thực tế
builder.Services.AddScoped<IProductRepository, EFProductRepository>();
builder.Services.AddScoped<ICategoryRepository, EFCategoryRepository>();

// KHỞI TẠO ỨNG DỤNG
var app = builder.Build();

// Cấu hình HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
}
app.UseStaticFiles();

app.UseRouting();
app.UseSession();

// Kích hoạt Xác thực quyền và Phân quyền (Bắt buộc đúng thứ tự)
app.UseAuthentication();
app.UseAuthorization();

app.MapRazorPages(); // Để chạy được các trang Login/Register của Identity

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Product}/{action=Index}/{id?}");

// =================================================================
// TỰ ĐỘNG CẬP NHẬT MIGRATION, SEED DATA (MOCK DATA) & IDENTITY ROLE
// =================================================================
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var context = services.GetRequiredService<ApplicationDbContext>();
    var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
    var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();

    try
    {
        // Đảm bảo cập nhật cấu trúc bảng Migration mới nhất
        context.Database.Migrate();

        // 1. TỰ ĐỘNG KHỞI TẠO ROLE IDENTITY (ADMIN & USER)
        string[] roleNames = { "Admin", "User" };
        foreach (var roleName in roleNames)
        {
            if (!await roleManager.RoleExistsAsync(roleName))
            {
                await roleManager.CreateAsync(new IdentityRole(roleName));
            }
        }

        // 2. TỰ ĐỘNG TẠO TÀI KHOẢN ADMIN MẪU
        var adminEmail = "admin@webbanhang.com";
        var adminUser = await userManager.FindByEmailAsync(adminEmail);
        if (adminUser == null)
        {
            var newAdmin = new ApplicationUser
            {
                UserName = adminEmail,
                Email = adminEmail,
                FullName = "Quản Trị Viên",
                Address = "Hệ thống Webbanhang",
                Age = 25,
                EmailConfirmed = true
            };

            var createAdmin = await userManager.CreateAsync(newAdmin, "Admin@123");
            if (createAdmin.Succeeded)
            {
                await userManager.AddToRoleAsync(newAdmin, "Admin");
            }
        }

        // 3. Chèn danh mục thật nếu database trống
        if (!context.Categories.Any())
        {
            var categories = new List<Category>
            {
                new Category { Name = "Ferrari" },
                new Category { Name = "Lamborghini" },
                new Category { Name = "Porsche" },
                new Category { Name = "Rolls-Royce" },
                new Category { Name = "Mercedes-AMG" },
                new Category { Name = "Bentley" },
                new Category { Name = "BMW M-Series" },
                new Category { Name = "Tesla" }
            };
            context.Categories.AddRange(categories);
            context.SaveChanges();
        }

        // 4. Chèn sản phẩm thật nếu database trống
        if (!context.Products.Any())
        {
            var products = new List<Product>
            {
                new Product { Name = "Ferrari SF90 Stradale", CategoryId = 1, Price = 510000, Description = "Siêu xe Plug-in Hybrid đầu tiên của Ferrari.", ImageUrl = "https://images.unsplash.com/photo-1583121274602-3e2820c69888?auto=format&fit=crop&w=600&q=80" },
                new Product { Name = "Lamborghini Aventador SVJ", CategoryId = 2, Price = 560000, Description = "Động cơ V12 hút khí tự nhiên huyền thoại.", ImageUrl = "https://images.unsplash.com/photo-1621135802920-133df287f89c?auto=format&fit=crop&w=600&q=80" },
                new Product { Name = "Porsche 911 GT3 RS", CategoryId = 3, Price = 223000, Description = "Cỗ máy tối ưu hóa cho đường đua.", ImageUrl = "https://images.unsplash.com/photo-1705602492167-96a4a60cb7db?auto=format&fit=crop&w=600&q=80" },
                new Product { Name = "McLaren 720S Spider", CategoryId = 3, Price = 315000, Description = "Thiết kế khí động học siêu nhẹ.", ImageUrl = "https://images.unsplash.com/photo-1562591188-5284064da1f1?auto=format&fit=crop&w=600&q=80" },
                new Product { Name = "Aston Martin DBS Volante", CategoryId = 3, Price = 330000, Description = "Tuyệt tác thiết kế quý tộc Anh Quốc.", ImageUrl = "https://images.unsplash.com/photo-1606016159991-dfe4f2746ad5?auto=format&fit=crop&w=600&q=80" },
                new Product { Name = "Rolls-Royce Cullinan", CategoryId = 4, Price = 355000, Description = "Đỉnh cao của sự xa xỉ.", ImageUrl = "https://images.unsplash.com/photo-1632245889029-e406faaa34cd?auto=format&fit=crop&w=600&q=80" },
                new Product { Name = "Lamborghini Urus Performante", CategoryId = 2, Price = 260000, Description = "Siêu SUV mang DNA xe đua.", ImageUrl = "https://images.unsplash.com/photo-1676300194488-886ecffc3a50?auto=format&fit=crop&w=600&q=80" },
                new Product { Name = "Mercedes-AMG G63", CategoryId = 5, Price = 179000, Description = "Ông vua địa hình sang trọng.", ImageUrl = "https://images.unsplash.com/photo-1520050206274-a1ae446cb3cc?auto=format&fit=crop&w=600&q=80" },
                new Product { Name = "Range Rover SV Autobiography", CategoryId = 5, Price = 220000, Description = "Không gian nội thất thương gia.", ImageUrl = "https://images.unsplash.com/photo-1609521263047-f8f205293f24?auto=format&fit=crop&w=600&q=80" },
                new Product { Name = "Bentley Bentayga EWB", CategoryId = 6, Price = 230000, Description = "Phiên bản trục cơ sở kéo dài.", ImageUrl = "https://images.unsplash.com/photo-1627454820516-dc767bcb4d3e?auto=format&fit=crop&w=600&q=80" },
                new Product { Name = "Tesla Model S Plaid", CategoryId = 8, Price = 90000, Description = "Sức mạnh từ 3 động cơ điện.", ImageUrl = "https://images.unsplash.com/photo-1614162692292-7ac56d7f7f1e?auto=format&fit=crop&w=600&q=80" },
                new Product { Name = "Porsche Taycan Turbo S", CategoryId = 3, Price = 195000, Description = "Mẫu xe thuần điện Stuttgart.", ImageUrl = "https://images.unsplash.com/photo-1611245793484-fe45be8f8bd6?auto=format&fit=crop&w=600&q=80" },
                new Product { Name = "Audi e-tron GT", CategoryId = 3, Price = 105000, Description = "Vẻ đẹp đến từ tương lai.", ImageUrl = "https://images.unsplash.com/photo-1617788138017-80ad40651399?auto=format&fit=crop&w=600&q=80" },
                new Product { Name = "Lucid Air Sapphire", CategoryId = 8, Price = 250000, Description = "Siêu sedan điện hạng sang.", ImageUrl = "https://images.unsplash.com/photo-1695662137682-12502699318b?auto=format&fit=crop&w=600&q=80" },
                new Product { Name = "BMW i7 M70 xDrive", CategoryId = 7, Price = 168000, Description = "Công nghệ xe điện BMW.", ImageUrl = "https://images.unsplash.com/photo-1695664532279-bb7d110f0556?auto=format&fit=crop&w=600&q=80" },
                new Product { Name = "Mercedes-Maybach S680", CategoryId = 5, Price = 235000, Description = "Đỉnh cao thủ công Maybach.", ImageUrl = "https://images.unsplash.com/photo-1618843479313-40f8afb4b4d8?auto=format&fit=crop&w=600&q=80" },
                new Product { Name = "Rolls-Royce Ghost", CategoryId = 4, Price = 348000, Description = "Triết lý 'Post Opulence'.", ImageUrl = "https://images.unsplash.com/photo-1637936744837-18451b6a71cb?auto=format&fit=crop&w=600&q=80" },
                new Product { Name = "Bentley Flying Spur Speed", CategoryId = 6, Price = 260000, Description = "Sedan siêu sang thể thao.", ImageUrl = "https://images.unsplash.com/photo-1580273916550-e323be2ae537?auto=format&fit=crop&w=600&q=80" },
                new Product { Name = "BMW 8 Series Gran Coupe", CategoryId = 7, Price = 90000, Description = "Sự pha trộn giữa Sedan và Coupe.", ImageUrl = "https://images.unsplash.com/photo-1555215695-3004980ad54e?auto=format&fit=crop&w=600&q=80" },
                new Product { Name = "Maserati Quattroporte Trofeo", CategoryId = 7, Price = 155000, Description = "Trái tim mãnh thú nước Ý.", ImageUrl = "https://images.unsplash.com/photo-1610647752706-3bb12232b3ab?auto=format&fit=crop&w=600&q=80" }
            };
            context.Products.AddRange(products);
            context.SaveChanges();
        }
    }
    catch (Exception ex)
    {
        var logger = services.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "Có lỗi xảy ra trong quá trình khởi tạo dữ liệu.");
    }
}

app.Run();

// =================================================================
// ĐỊNH NGHĨA CLASS FAKE EMAILSENDER ĐỂ KHỬ LỖI IDENTITY
// =================================================================
public class FakeEmailSender : Microsoft.AspNetCore.Identity.UI.Services.IEmailSender
{
    public Task SendEmailAsync(string email, string subject, string htmlMessage)
    {
        return Task.CompletedTask; // Trả về tác vụ đã hoàn thành mà không xử lý gì thêm
    }
}