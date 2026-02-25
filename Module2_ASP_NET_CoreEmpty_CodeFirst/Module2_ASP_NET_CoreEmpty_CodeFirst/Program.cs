using Microsoft.EntityFrameworkCore;
using Module2_ASP_NET_CoreEmpty_CodeFirst.Models;

var builder = WebApplication.CreateBuilder(args);

// Bổ sung service MVC vào Container của web server
builder.Services.AddControllersWithViews();
// Add PRN222DBContext vào container của web server
builder.Services.AddDbContext<PRN222DBContext>(option =>
            option.UseSqlServer(builder.Configuration.GetConnectionString("default")));

var app = builder.Build();

// Chỉ định 1 số middleware kiểm soát hoạt động request/response cho ứng dụng
app.UseStaticFiles();
app.UseAuthorization();

app.UseRouting();

app.MapControllerRoute(
    name:"default",
    pattern: "{controller=Home}/{action=Index}/{id?}"
);

app.Run();
