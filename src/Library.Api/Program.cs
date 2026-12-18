using Library.BLL;
using Library.DAL;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Слой доступа к данным: SQLite-файл library.db, Unit of Work с репозиториями
builder.Services.AddDbContext<LibraryDbContext>(o =>
    o.UseSqlite(builder.Configuration.GetConnectionString("Library") ?? "Data Source=library.db"));
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

// Слой бизнес-логики
builder.Services.AddSingleton<IClock, SystemClock>();
builder.Services.AddSingleton(new FineCalculator(ratePerDay: 10m, maxFine: 500m));
builder.Services.AddSingleton<IPasswordHasher, Pbkdf2PasswordHasher>();
builder.Services.AddScoped<UserService>();
builder.Services.AddScoped<LoanService>();
builder.Services.AddScoped<CatalogService>();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
    c.SwaggerDoc("v1", new() { Title = "Library API", Version = "v1", Description = "ИС «Библиотека»: пользователи, книги, выдачи" }));

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<LibraryDbContext>();
    db.Database.EnsureCreated();
    DbSeeder.Seed(db);
}

// Единая обработка ошибок: исключения бизнес-логики -> HTTP-коды и JSON
app.UseExceptionHandler(err => err.Run(async ctx =>
{
    var ex = ctx.Features.Get<IExceptionHandlerFeature>()?.Error;
    ctx.Response.StatusCode = ex switch
    {
        NotFoundException => StatusCodes.Status404NotFound,
        BusinessRuleException => StatusCodes.Status409Conflict,
        ArgumentException => StatusCodes.Status400BadRequest,
        _ => StatusCodes.Status500InternalServerError
    };
    await ctx.Response.WriteAsJsonAsync(new { error = ex?.Message });
}));

app.UseSwagger();
app.UseSwaggerUI();
app.MapControllers();
app.Run();

public partial class Program { }
