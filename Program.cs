using CSE325_StudentAssignmentPlanner.Components;
using Microsoft.EntityFrameworkCore;
using StudentAssignmentPlanner.Data;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddDbContextFactory<PlannerDbContext>(
    options => options.UseSqlite(
        builder.Configuration.GetConnectionString(
            "DefaultConnection")));

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
}

app.UseStaticFiles();
app.UseAntiforgery();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
