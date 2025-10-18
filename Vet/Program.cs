using Vet.Data;
using Microsoft.EntityFrameworkCore; 

// Uygulamanın yapılandırılmasını başlatır.
var builder = WebApplication.CreateBuilder(args);

//Controller çalıştıracak temel yapı 
builder.Services.AddControllersWithViews();

// VetDbContext'i (veritabanı))
builder.Services.AddDbContext<VetContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

var app = builder.Build();

// Ortam Kontrolü ve Hata Yönetimi
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
