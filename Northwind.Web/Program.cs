using Northwind.Web.Components;
using Northwind.EntityModels;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddRazorComponents();
builder.Services.AddNorthwindContext();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseAntiforgery();
app.UseDefaultFiles();
app.MapStaticAssets();

app.MapRazorComponents<App>();

app.MapGet("/env", () => $"Environment is {app.Environment.EnvironmentName}");

app.Run();

WriteLine("This executes after the web server has stopped!");