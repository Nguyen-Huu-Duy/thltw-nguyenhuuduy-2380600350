using Webbanhang.Models;
using Webbanhang.Repositories; // Đảm bảo namespace này trùng với thư mục Repositories của bạn
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// ==========================================
// BƯỚC 4: ĐĂNG KÝ CÁC DỊCH VỤ REPOSITORY (MOCK DATA)
// ==========================================
builder.Services.AddScoped<IProductRepository, EFProductRepository>();
builder.Services.AddScoped<ICategoryRepository, EFCategoryRepository>();
// ==========================================

builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30); // Giỏ hàng tồn tại trong 30 phút clear
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
}
app.UseStaticFiles();

app.UseRouting();
app.UseSession();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Product}/{action=Index}/{id?}"); // Thay đổi để chạy thẳng vào trang Sản phẩm khi mở web

// =================================================================
// TỰ ĐỘNG CHUYỂN DỮ LIỆU MOCK THÀNH DỮ LIỆU THẬT TRONG DATABASE
// =================================================================
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var context = services.GetRequiredService<ApplicationDbContext>();

    // Đảm bảo Database đã được tạo thông qua Migration
    context.Database.EnsureCreated();

    // 1. CHÈN DANH MỤC THẬT (Xóa bỏ Id gán cứng để tránh lỗi Identity)
    if (!context.Categories.Any())
    {
        var categories = new List<Category>
        {
            new Category { Name = "Ferrari" },       // Sẽ tự động lấy Id = 1
            new Category { Name = "Lamborghini" },   // Sẽ tự động lấy Id = 2
            new Category { Name = "Porsche" },       // Sẽ tự động lấy Id = 3
            new Category { Name = "Rolls-Royce" },   // Sẽ tự động lấy Id = 4
            new Category { Name = "Mercedes-AMG" },   // Sẽ tự động lấy Id = 5
            new Category { Name = "Bentley" },       // Sẽ tự động lấy Id = 6
            new Category { Name = "BMW M-Series" },  // Sẽ tự động lấy Id = 7
            new Category { Name = "Tesla" }          // Sẽ tự động lấy Id = 8
        };

        context.Categories.AddRange(categories);
        context.SaveChanges(); // Chạy mượt mà, không bao giờ lỗi!
    }

    // 2. CHÈN SẢN PHẨM THẬT (Giữ nguyên CategoryId khớp với danh mục trên)
    if (!context.Products.Any())
    {
        var products = new List<Product>
        {
            // Phân khúc Siêu xe Thể thao
            new Product { Name = "Ferrari SF90 Stradale", CategoryId = 1, Price = 510000, Description = "Siêu xe Plug-in Hybrid đầu tiên của Ferrari.", ImageUrl = "https://images.unsplash.com/photo-1583121274602-3e2820c69888?auto=format&fit=crop&w=600&q=80" },
            new Product { Name = "Lamborghini Aventador SVJ", CategoryId = 2, Price = 560000, Description = "Động cơ V12 hút khí tự nhiên huyền thoại.", ImageUrl = "https://images.unsplash.com/photo-1621135802920-133df287f89c?auto=format&fit=crop&w=600&q=80" },
            new Product { Name = "Porsche 911 GT3 RS", CategoryId = 3, Price = 223000, Description = "Cỗ máy tối ưu hóa cho đường đua.", ImageUrl = "https://images.unsplash.com/photo-1705602492167-96a4a60cb7db?auto=format&fit=crop&w=600&q=80" },
            new Product { Name = "McLaren 720S Spider", CategoryId = 3, Price = 315000, Description = "Thiết kế khí động học siêu nhẹ.", ImageUrl = "https://images.unsplash.com/photo-1562591188-5284064da1f1?auto=format&fit=crop&w=600&q=80" },
            new Product { Name = "Aston Martin DBS Volante", CategoryId = 3, Price = 330000, Description = "Tuyệt tác thiết kế quý tộc Anh Quốc.", ImageUrl = "https://images.unsplash.com/photo-1606016159991-dfe4f2746ad5?auto=format&fit=crop&w=600&q=80" },

            // Phân khúc SUV Hạng Sang & Siêu Sang
            new Product { Name = "Rolls-Royce Cullinan", CategoryId = 4, Price = 355000, Description = "Đỉnh cao của sự xa xỉ.", ImageUrl = "https://images.unsplash.com/photo-1632245889029-e406faaa34cd?auto=format&fit=crop&w=600&q=80" },
            new Product { Name = "Lamborghini Urus Performante", CategoryId = 2, Price = 260000, Description = "Siêu SUV mang DNA xe đua.", ImageUrl = "https://images.unsplash.com/photo-1676300194488-886ecffc3a50?auto=format&fit=crop&w=600&q=80" },
            new Product { Name = "Mercedes-AMG G63", CategoryId = 5, Price = 179000, Description = "Ông vua địa hình sang trọng.", ImageUrl = "https://images.unsplash.com/photo-1520050206274-a1ae446cb3cc?auto=format&fit=crop&w=600&q=80" },
            new Product { Name = "Range Rover SV Autobiography", CategoryId = 5, Price = 220000, Description = "Không gian nội thất thương gia.", ImageUrl = "https://images.unsplash.com/photo-1609521263047-f8f205293f24?auto=format&fit=crop&w=600&q=80" },
            new Product { Name = "Bentley Bentayga EWB", CategoryId = 6, Price = 230000, Description = "Phiên bản trục cơ sở kéo dài.", ImageUrl = "https://images.unsplash.com/photo-1627454820516-dc767bcb4d3e?auto=format&fit=crop&w=600&q=80" },

            // Phân khúc Xe Điện
            new Product { Name = "Tesla Model S Plaid", CategoryId = 8, Price = 90000, Description = "Sức mạnh từ 3 động cơ điện.", ImageUrl = "https://images.unsplash.com/photo-1614162692292-7ac56d7f7f1e?auto=format&fit=crop&w=600&q=80" },
            new Product { Name = "Porsche Taycan Turbo S", CategoryId = 3, Price = 195000, Description = "Mẫu xe thuần điện Stuttgart.", ImageUrl = "https://images.unsplash.com/photo-1611245793484-fe45be8f8bd6?auto=format&fit=crop&w=600&q=80" },
            new Product { Name = "Audi e-tron GT", CategoryId = 3, Price = 105000, Description = "Vẻ đẹp đến từ tương lai.", ImageUrl = "https://images.unsplash.com/photo-1617788138017-80ad40651399?auto=format&fit=crop&w=600&q=80" },
            new Product { Name = "Lucid Air Sapphire", CategoryId = 8, Price = 250000, Description = "Siêu sedan điện hạng sang.", ImageUrl = "https://images.unsplash.com/photo-1695662137682-12502699318b?auto=format&fit=crop&w=600&q=80" },
            new Product { Name = "BMW i7 M70 xDrive", CategoryId = 7, Price = 168000, Description = "Công nghệ xe điện BMW.", ImageUrl = "https://images.unsplash.com/photo-1695664532279-bb7d110f0556?auto=format&fit=crop&w=600&q=80" },

            // Phân khúc Sedan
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
// =================================================================
app.Run();