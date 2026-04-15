using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using SnakeAI;
using SnakeAI.Services;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

builder.Services.AddSingleton<AStarService>();
builder.Services.AddSingleton<GreedyBFSService>();
builder.Services.AddSingleton<BfsService>();
builder.Services.AddSingleton<HillClimbingService>();

await builder.Build().RunAsync();
