using BlazorCsvJsonDemo.Components;
using CsvHelper;
using System.Globalization;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// ✅ Register HttpClient with BaseAddress set
builder.Services.AddHttpClient("ServerAPI", client =>
{
    client.BaseAddress = new Uri(builder.Configuration["AppBaseUrl"] ?? "http://localhost:5271/");
});

builder.Services.AddScoped(sp =>
    sp.GetRequiredService<IHttpClientFactory>().CreateClient("ServerAPI"));

var app = builder.Build();

// Middleware
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseAntiforgery();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

// ✅ CSV → JSON API endpoint
app.MapGet("/api/csv-to-json", () =>
{
    var filePath = Path.Combine(Directory.GetCurrentDirectory(), "Data", "sample.csv");

    if (!System.IO.File.Exists(filePath))
        return Results.NotFound("CSV file not found.");

    using var reader = new StreamReader(filePath);
    using var csv = new CsvReader(reader, CultureInfo.InvariantCulture);

    var records = csv.GetRecords<dynamic>().ToList();

    return Results.Ok(records);
});

app.Run();
