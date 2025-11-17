using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using IMS.Data;
using IMS.Interfaces;
using IMS.Repositories;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString))
    //.EnableSensitiveDataLogging() // show parameter values
    //       .LogTo(Console.WriteLine, LogLevel.Information)
    );
// builder.Logging.ClearProviders();
// builder.Logging.AddConsole();
// builder.Logging.AddFilter("Microsoft.EntityFrameworkCore.Database.Command", LogLevel.Information);
builder.Services.AddDatabaseDeveloperPageExceptionFilter();

builder.Services.AddDefaultIdentity<PMSUser>(options => options.SignIn.RequireConfirmedAccount = false)
    .AddEntityFrameworkStores<ApplicationDbContext>();
builder.Services.AddControllersWithViews();

builder.Services.AddScoped<IProduct, ProductRepo>();
builder.Services.AddScoped<ICurrency, CurrencyRepo>();
//builder.Services.AddAntiforgery(option =>
//{
//    option.HeaderName = "XSRF-TOKEN";
//    option.SuppressXFrameOptionsHeader = false;
//});
var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseMigrationsEndPoint();
}
else
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}
//app.Use(async (context, next) =>
//{
//    await next();
//    if(context.Response.StatusCode == 404)
//    {
//        context.Request.Path = "/Home/Error";
//        await next();
//    }
//});
//app.UseHttpsRedirection();
app.UseStatusCodePagesWithRedirects("/Home/AllError/{0}");
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");
app.MapRazorPages();

app.Run();
