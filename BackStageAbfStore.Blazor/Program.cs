using BackStageAbfStore.Api.Models;
using BackStageAbfStore.Blazor.Components;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddHttpClient();

builder.WebHost.UseWebRoot("wwwroot").UseStaticWebAssets(); 
builder.Services.AddBlazorBootstrap();

var baseUrl = builder.Configuration["BaseUrl"] ?? "localhost";
builder.Services.AddSingleton(new AppSettings { BaseUrl = baseUrl! });

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();