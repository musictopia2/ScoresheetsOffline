using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using Scoresheets.CoreLibrary.Loader;
using Scoresheets.CoreLibrary.Services;
using ScoresheetsOffline;
var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<aa2>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");
builder.Services.RegisterBlazorBeginningClasses();


aa2.AppStyleName = "ScoresheetsOffline";

builder.Services.AddScoresheetBundle<MyScoresheetBundle>();
builder.Services.AddScoresheetsOptionalServices();

await builder.Build().RunAsync();
