using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Hosting;
using Microsoft.AspNetCore.Authentication.Cookies;
using Interfaces;
using ManagerClasses;
using System;
using DataAccessLayer;
using Classes;
using DataAnalyzer;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<TicketManager>();
builder.Services.AddScoped<IDBTicket, DBTicket>();
builder.Services.AddScoped<IDBFestival, DBFestival>();
builder.Services.AddScoped<DAL>();
builder.Services.AddScoped<DBFestival>();
builder.Services.AddScoped<DBUser>();
builder.Services.AddScoped<DBRestaurant>();
builder.Services.AddScoped<DBLocationSpace>();

// Register the missing DBPaymentTransaction
builder.Services.AddScoped<DBPaymentTransaction>();

// Add services to the container.
builder.Services.AddRazorPages();
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(5);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

// Configure authentication
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = new Microsoft.AspNetCore.Http.PathString("/Authorization");
        options.AccessDeniedPath = new Microsoft.AspNetCore.Http.PathString("/Index");
    });

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();
app.UseSession();

app.UseEndpoints(endpoints =>
{
    endpoints.MapRazorPages();
});

app.Run();