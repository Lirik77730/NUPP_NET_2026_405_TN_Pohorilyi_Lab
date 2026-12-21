using Microsoft.EntityFrameworkCore;
using MusicStore.Infrastructure.Data;

var builder = WebApplication.CreateBuilder(args);

string dbPath = MusicStoreContext.ResolveDatabasePath("musicstore.db");
builder.Services.AddDbContext<MusicStoreContext>(options =>
    options.UseSqlite($"Data Source={dbPath}"));

builder.Services.AddControllersWithViews();

var app = builder.Build();

using (IServiceScope scope = app.Services.CreateScope())
{
    MusicStoreContext db = scope.ServiceProvider.GetRequiredService<MusicStoreContext>();
    db.Database.Migrate();
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
}

app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
