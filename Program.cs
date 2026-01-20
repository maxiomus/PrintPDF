using Microsoft.EntityFrameworkCore;
using PrintPDF.Services;
using PrintPDF.Models;
using PrintPDF.Models.Contexts;

var builder = WebApplication.CreateBuilder(args);

builder.WebHost.UseIISIntegration();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowSpecificOrigin",
        builder => builder
        /*
            .WithOrigins(
                "http://localhost:8443", "http://27august-jake:8443", "http://theobjectrare.com:8443", "http://jirho.com",
                "https://localhost:7443", "https://27august-jake:7443", "https://theobjectrare.com:7443", "https://jirho.com"
            )  // Add your frontend URL
        */
            .AllowAnyOrigin()
            .AllowAnyMethod()
            .AllowAnyHeader());
});

// Add services to the container.
builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Register Singleton for Job Tracking
builder.Services.AddSingleton<PrintJobTracker>();
builder.Services.AddSingleton<PdfService>();

// Register the factory for the PrintBackgroundService
builder.Services.AddSingleton<PrintBackgroundServiceFactory>();

builder.Services.AddSingleton<PrintService>();

// Add your custom logic for creating PrintBackgroundService with parameters
builder.Services.AddHostedService<PrintBackgroundService>(provider =>
{
    var factory = provider.GetRequiredService<PrintBackgroundServiceFactory>();

    // Parameters
    List<string> order_types = new List<string> { "ER", "EF", "GL", "FR" };

    return factory.Create(order_types);
});

builder.Services.AddDbContext<N41Entities>(
    o => o.UseSqlServer(builder.Configuration.GetConnectionString("N41ConnectionString"))
);

// Register your DbContext with dependency injection
builder.Services.AddDbContext<AGEntities>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("AGConnectionString")));

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();    
}

app.UseCors("AllowSpecificOrigin");  // Enable CORS policy globally

app.UseHttpsRedirection();

app.UseDefaultFiles();

app.UseStaticFiles();


app.UseAuthorization();

app.MapControllers();

app.Run();
