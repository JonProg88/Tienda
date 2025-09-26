using Tienda.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

//builder.Services.AddHttpClient<IProductApi, ImpProductApi>( client =>
//{
//    var baseUrl = builder.Configuration.GetValue<string>("ApiBaseUrl");
//    if (string.IsNullOrWhiteSpace(baseUrl))
//        throw new InvalidOperationException("Falta ApiBaseUrl en appsettings.json del MVC.");
//    client.BaseAddress = new Uri(baseUrl);
//    client.Timeout = TimeSpan.FromSeconds(30);
//});

//builder.Services.AddHttpClient<Tienda.Services.IProductApi, Tienda.Services.ImpProductApi>(client =>
//{
//    var baseUrl = builder.Configuration.GetValue<string>("ApiBaseUrl");
//    if (string.IsNullOrWhiteSpace(baseUrl))
//        throw new InvalidOperationException("Falta ApiBaseUrl en appsettings.json (MVC).");

//    // DEBE terminar en '/'
//    if (!baseUrl.EndsWith("/")) baseUrl += "/";

//    client.BaseAddress = new Uri(baseUrl); // ej. http://localhost:5088/api/Tienda/
//    client.Timeout = TimeSpan.FromSeconds(30);
//});

builder.Services.AddHttpClient<IProductApi, ImpProductApi>();





var app = builder.Build();






// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
}
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Products}/{action=Index}/{id?}");

app.Run();
