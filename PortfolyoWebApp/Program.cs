using Microsoft.EntityFrameworkCore;
using PortfolyoWebApp.Data.Context;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>();
builder.Services.AddControllersWithViews();

// Session kullanabilmek için gerekli servis kaydý
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    // Session'ýn ne kadar süre aktif kalacaðý (30 dakika iþlem yapýlmazsa oturum kapanýr)
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseSession();          // <-- YENÝ EKLENEN SATIR (UseRouting'ten sonra, UseAuthorization'dan önce olmalý)
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Default}/{action=Index}/{id?}");

app.Run();