using RegistroTic_Tac_Toe.Components;
using Microsoft.EntityFrameworkCore;
using RegistroTic_Tac_Toe.Data;

var builder = WebApplication.CreateBuilder(args);

// Configura ApplicationDbContext para usar SQL Server
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseAntiforgery();
app.MapStaticAssets();
app.MapRazorComponents<RegistroTic_Tac_Toe.Components.App>()
    .AddInteractiveServerRenderMode();

app.Run();
