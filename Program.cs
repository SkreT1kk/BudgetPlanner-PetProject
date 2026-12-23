using Microsoft.EntityFrameworkCore;


var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorPages();
builder.Services.AddControllers(); // Добавляем поддержку контроллеров

builder.Services.AddDbContext<BudgetPlanerWeb.Data.BudgetContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("BudgetDb"))); // использование SQLite в качестве базы данных
var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();
app.MapRazorPages()
   .WithStaticAssets();

app.MapControllers(); // Добавляем маршрутизацию для контроллеров
app.Run();
