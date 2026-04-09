using DepoApp.Data;
using Microsoft.EntityFrameworkCore;
using System.IO;

var builder = WebApplication.CreateBuilder(args);

// 🔥 MVC + Views
builder.Services.AddControllersWithViews();

// 🔥 API Controllers
builder.Services.AddControllers();

// 🔥 CORS (Flutter için)
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll",
        policy => policy.AllowAnyOrigin()
                        .AllowAnyMethod()
                        .AllowAnyHeader());
});

// 🔥 SQLite (TEK DB garanti)
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite($"Data Source={Path.Combine(Directory.GetCurrentDirectory(), "depo.db")}"));

var app = builder.Build();

// 🔥 Hata yönetimi
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

//app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

// 🔥 CORS aktif
app.UseCors("AllowAll");

app.UseAuthorization();

// 🔥 MVC route
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Product}/{action=Index}/{id?}");

// 🔥 API route
app.MapControllers();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated(); // 🔥 tablo yoksa oluşturur
}

app.Run();