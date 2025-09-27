using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using BlazorProducts.Client;
using System;
using System.Net.Http;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;

var builder = WebAssemblyHostBuilder.CreateDefault(args);

// Use the new AddRootComponent method with generic type parameter
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

// Configure HttpClient with more explicit configuration
builder.Services.AddScoped(sp => new HttpClient
{
    BaseAddress = new Uri(builder.HostEnvironment.BaseAddress)
});

// Add any additional services here
// Example: builder.Services.AddScoped<IMyService, MyService>();

var app = builder.Build();

// Configure the app if needed (e.g., for localization)
// Example: await app.SetDefaultCulture();

await app.RunAsync();
