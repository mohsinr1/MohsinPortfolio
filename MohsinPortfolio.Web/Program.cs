using MohsinPortfolio.Web.Components;
using MohsinPortfolio.Web.Services;
using System.Net;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddHttpClient("PortfolioAPI", client =>
{
    client.BaseAddress = new Uri(
        builder.Configuration["PortfolioApi:BaseUrl"]
        ?? "https://localhost:7247/");
    client.Timeout = TimeSpan.FromSeconds(2);
}).ConfigurePrimaryHttpMessageHandler(() => new HttpClientHandler
{
    UseCookies = true,
    CookieContainer = new CookieContainer()
});
builder.Services.AddScoped<AdminSession>();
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

app.UseStaticFiles();
app.UseAntiforgery();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
