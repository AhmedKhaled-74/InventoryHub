// InventoryHub - ClientApp (Blazor WebAssembly Front-End)
// This file was configured with assistance from Microsoft Copilot
// Copilot helped set up HttpClient dependency injection for API communication

using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using ClientApp;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

// HttpClient configuration for API communication
// Copilot suggested using Scoped lifetime for HttpClient in Blazor WebAssembly
builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri(builder.HostEnvironment.BaseAddress) });

await builder.Build().RunAsync();
