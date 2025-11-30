using Microsoft.EntityFrameworkCore;
using StudentCrudMvc.Data;
var builder = WebApplication.CreateBuilder(args);
// Ajout du service DbContext avec la chaîne de connexion
builder.Services.AddDbContext<ApplicationDbContext>(options =>
 options.UseSqlServer(
 builder.Configuration.GetConnectionString("DefaultConnection")));
// Ajout des services MVC (controllers + views)
builder.Services.AddControllersWithViews();
var app = builder.Build();
// Pipeline HTTP
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}
app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();
// Route par défaut : /Home/Index
app.MapControllerRoute(
 name: "default",
 pattern: "{controller=Home}/{action=Index}/{id?}");
app.Run();