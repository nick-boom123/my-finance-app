using ExpenseTracker.EntityFramework;
using Microsoft.EntityFrameworkCore;


var builder = WebApplication.CreateBuilder(args);

// ✅ Add services
builder.Services.AddControllersWithViews();
builder.Services.AddSession();

builder.Services.AddDbContext<ProjectContext>(options =>
{
    var connectionString = builder.Configuration.GetConnectionString("DefaultConnection"); // ✅ FIXED
    options.UseSqlServer(connectionString);
});

var app = builder.Build();

// ✅ Developer exception page (correct place)
if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}
else
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseStaticFiles();

app.UseRouting();

app.UseSession(); // ✅ only once

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();