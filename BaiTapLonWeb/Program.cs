using BaiTapLonWeb.DAL;
using BaiTapLonWeb.Helper;
using Microsoft.AspNetCore.Authentication.Cookies;
using BaiTapLonWeb.DAL;
using BaiTapLonWeb.Helper;

var builder = WebApplication.CreateBuilder(args);

// Đăng ký các dịch vụ
builder.Services.AddTransient<MailHelper>();
builder.Services.AddTransient<EMailService>();
builder.Services.AddTransient<ProductDAL>();

// Cấu hình Cookie Authentication
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Customer/SignIn"; // Đường dẫn đăng nhập
        options.AccessDeniedPath = "/AccessDenied"; // Đường dẫn khi không có quyền truy cập
    });

// Cho phép Field Null trong Form (nullable reference types)
builder.Services.AddControllersWithViews(options =>
    options.SuppressImplicitRequiredAttributeForNonNullableReferenceTypes = true);

// Cấu hình Session
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30); // Thời gian session (sửa lại 30 phút)
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

// Thêm các dịch vụ MVC
builder.Services.AddControllersWithViews();

var app = builder.Build();

// Cấu hình HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();  // Hiển thị lỗi chi tiết trong môi trường phát triển
}
else
{
    app.UseExceptionHandler("/Home/Error"); // Xử lý lỗi trong môi trường sản xuất
    app.UseHsts();  // Kích hoạt HTTP Strict Transport Security
}

app.UseHttpsRedirection();  // Chuyển hướng từ HTTP sang HTTPS nếu cần thiết
app.UseStaticFiles(); // Cung cấp các file tĩnh

app.UseRouting(); // Thiết lập định tuyến
app.UseAuthentication(); // Xác thực người dùng
app.UseAuthorization(); // Kiểm tra quyền truy cập của người dùng

app.UseSession(); // Sử dụng session trong ứng dụng

// Cấu hình routing cho khu vực admin
app.MapControllerRoute(
    name: "admin",
    pattern: "{area:exists}/{controller=ProductAdmin}/{action=Index}/{id?}");

// Cấu hình routing mặc định
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
