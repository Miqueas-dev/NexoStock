using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

using NexoStock.Data;
using NexoStock.Hubs;
using NexoStock.Models;
using NexoStock.Repository;

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddDbContext<AppDbContext>(
    opciones =>
        opciones.UseSqlServer(
            builder.Configuration
                .GetConnectionString(
                    "DefaultConnection"))
);


builder.Services
    .AddDefaultIdentity<ApplicationUser>(
        opciones =>
        {
            opciones.SignIn
                .RequireConfirmedAccount =
                false;

            opciones.Password
                .RequiredLength =
                6;

            opciones.Password
                .RequireDigit =
                true;

            opciones.Password
                .RequireUppercase =
                false;

            opciones.Password
                .RequireLowercase =
                true;

            opciones.Password
                .RequireNonAlphanumeric =
                false;
        })
    .AddRoles<IdentityRole>()
    .AddEntityFrameworkStores<AppDbContext>();


builder.Services
    .AddControllersWithViews();

builder.Services
    .AddRazorPages();


// REPOSITORIES
builder.Services
    .AddScoped<ProductoRepository>();

builder.Services
    .AddScoped<VentaRepository>();

builder.Services
    .AddScoped<ChatRepository>();


// WEB API / SWAGGER
builder.Services
    .AddEndpointsApiExplorer();

builder.Services
    .AddSwaggerGen();


// CORS
builder.Services.AddCors(
    options =>
    {
        options.AddPolicy(
            "PoliticaCors",
            policy =>
            {
                policy
                    .AllowAnyOrigin()
                    .AllowAnyHeader()
                    .AllowAnyMethod();
            });
    });


// SIGNALR
builder.Services
    .AddSignalR();

QuestPDF.Settings.License = QuestPDF.Infrastructure.LicenseType.Community;

var app =
    builder.Build();


await InicializadorDatos
    .InicializarAsync(
        app.Services);


// SWAGGER
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();

    app.UseSwaggerUI();
}


// PIPELINE
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler(
        "/Home/Error");

    app.UseHsts();
}


app.UseHttpsRedirection();

app.UseStaticFiles();

app.UseRouting();

app.UseCors(
    "PoliticaCors");

app.UseAuthentication();

app.UseAuthorization();


// MVC
app.MapControllerRoute(
    name: "default",
    pattern:
        "{controller=Home}/{action=Index}/{id?}");


// WEB API
app.MapControllers();


// IDENTITY
app.MapRazorPages();


// SIGNALR
app.MapHub<ChatHub>(
    "/chathub");


app.Run();