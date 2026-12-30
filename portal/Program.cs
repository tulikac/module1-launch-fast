using Caldova.PartnerPortal.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorPages();
builder.Services.AddHealthChecks();
builder.Services.AddSingleton<ProductRepository>();
builder.Services.AddSingleton<OrderStore>();
builder.Services.AddSingleton<RuntimeInfo>();
builder.Services.AddHttpClient<CatalogClient>(client => client.Timeout = TimeSpan.FromSeconds(5));

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
}

// Lets the load script show which instance served each request during the scale-out scene.
var runtime = app.Services.GetRequiredService<RuntimeInfo>();
app.Use(async (context, next) =>
{
    context.Response.Headers["X-Caldova-Instance"] = runtime.InstanceId;
    context.Response.Headers["X-Caldova-Environment"] = runtime.EnvironmentLabel;
    await next();
});

app.UseRouting();
app.UseAuthorization();

app.MapHealthChecks("/healthz");
app.MapStaticAssets();
app.MapRazorPages()
   .WithStaticAssets();

app.Run();
