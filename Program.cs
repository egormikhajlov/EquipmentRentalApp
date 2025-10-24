using EquipmentRentalApp.Models;
using EquipmentRentalApp.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// EF Core
builder.Services.AddDbContext<Db30528Context>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Session + Cache
builder.Services.AddDistributedMemoryCache();
builder.Services.AddMemoryCache();
builder.Services.AddSession();

// Сервис
builder.Services.AddScoped<ICachedDataService, CachedDataService>();

var app = builder.Build();

app.UseSession();
app.UseRouting();

// Кэширование
app.Use(async (context, next) =>
{
    var cache = context.RequestServices.GetRequiredService<ICachedDataService>();
    cache.EnsureCached();
    await next();
});

// === Главная ===
app.MapGet("/", async c => await c.Response.WriteAsync("""
    <!DOCTYPE html>
    <html><head><meta charset='utf-8'><title>Главная</title></head>
    <body>
        <h1>Лаба 3 — Database-First</h1>
        <ul>
            <li><a href='/table/clients'>Клиенты</a></li>
            <li><a href='/table/damages'>Повреждения</a></li>
            <li><a href='/table/equipment'>Техника</a></li>
            <li><a href='/table/equipmenttypes'>Типы техники</a></li>
            <li><a href='/table/maintenanceschedules'>ТО</a></li>
            <li><a href='/table/rentalcontracts'>Контракты</a></li>
            <li><a href='/form1'>Форма 1 (Cookies)</a></li>
            <li><a href='/form2'>Форма 2 (Session)</a></li>
        </ul>
    </body></html>
    """));

// === Таблицы ===
app.MapGet("/table/{name}", async context =>
{
    var name = context.GetRouteValue("name")?.ToString()?.ToLower();
    var cache = context.RequestServices.GetRequiredService<ICachedDataService>();

    IEnumerable<object>? data = null;

    data = name switch
    {
        "clients" => cache.GetClients().Cast<object>().ToList(),
        "damages" => cache.GetDamages().Cast<object>().ToList(),
        "equipment" => cache.GetEquipment().Cast<object>().ToList(),
        "equipmenttypes" => cache.GetEquipmentTypes().Cast<object>().ToList(),
        "maintenanceschedules" => cache.GetMaintenanceSchedules().Cast<object>().ToList(),
        "rentalcontracts" => cache.GetRentalContracts().Cast<object>().ToList(),
        _ => null
    };

    if (data == null || !data.Any())
    {
        context.Response.StatusCode = 404;
        await context.Response.WriteAsync("Таблица пуста или не найдена");
        return;
    }

    var first = data.First();
    var props = first.GetType().GetProperties();

    // Исключаем навигационные свойства (ICollection<>)
    var displayProps = props.Where(p =>
        !p.PropertyType.IsGenericType ||
        p.PropertyType.GetGenericTypeDefinition() != typeof(ICollection<>))
        .Take(5);

    var headers = string.Join("", displayProps.Select(p => $"<th>{p.Name}</th>"));
    var rows = string.Join("", data.Take(20).Select(item =>
        "<tr>" + string.Join("", displayProps.Select(p =>
            $"<td>{HtmlEncode(p.GetValue(item))}</td>")) + "</tr>"));

    await context.Response.WriteAsync($"""
        <!DOCTYPE html>
        <html><head><meta charset='utf-8'><title>{name}</title></head>
        <body>
            <h2>Таблица: {name}</h2>
            <table border='1' cellpadding='5'>{headers}{rows}</table>
            <br><a href='/'>Назад</a>
        </body></html>
        """);
});

// === Форма 1: Cookies ===
app.MapGet("/form1", async c =>
{
    var val = c.Request.Cookies["val"] ?? "";
    await c.Response.WriteAsync($"""
        <!DOCTYPE html>
        <html><head><meta charset='utf-8'></head><body>
        <h3>Форма 1 → Cookies</h3>
        <form method='post'>
            Значение: <input name='val' value='{val}'><br><br>
            <button>Сохранить</button>
        </form>
        <br><a href='/'>Назад</a>
        </body></html>
        """);
});

app.MapPost("/form1", async c =>
{
    var form = await c.Request.ReadFormAsync();
    c.Response.Cookies.Append("val", form["val"]);
    c.Response.Redirect("/form1");
});

// === Форма 2: Session ===
app.MapGet("/form2", async c =>
{
    var val = c.Session.GetString("val") ?? "";
    await c.Response.WriteAsync($"""
        <!DOCTYPE html>
        <html><head><meta charset='utf-8'></head><body>
        <h3>Форма 2 → Session</h3>
        <form method='post'>
            Значение: <input name='val' value='{val}'><br><br>
            <button>Сохранить</button>
        </form>
        <br><a href='/'>Назад</a>
        </body></html>
        """);
});

app.MapPost("/form2", async c =>
{
    var form = await c.Request.ReadFormAsync();
    c.Session.SetString("val", form["val"]);
    c.Response.Redirect("/form2");
});

app.Run();

// Безопасный HTML
static string HtmlEncode(object? value) =>
    System.Net.WebUtility.HtmlEncode(value?.ToString() ?? "");