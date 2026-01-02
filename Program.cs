using ShippingService.Data;
using ShippingService.kafka;
using ShippingService.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddHostedService<KafkaConsumer>();
builder.Services.AddScoped< ShippingServiceCore>();

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

//builder.Services.AddDbContext<CustomerContext>(options =>
//    options.UseMySQL(connectionString, ServerVersion.AutoDetect(connectionString)));

builder.Services.AddDbContext<CustomerContext>(options =>
    options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString)));

builder.Services.AddDbContext<NotificationContext>(options =>
    options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString)));

builder.Services.AddDbContext<ShippingContext>(options =>
    options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString)));

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

//using (var serviceScope = app.Services.CreateScope())
//{
//    var services = serviceScope.ServiceProvider;

//    try
//    {
//        // Seed or do any initializations here if needed
//        var context = services.GetRequiredService<NotificationContext>();
//        context.Database.Migrate();
//    }
//    catch (Exception ex)
//    {
//        Console.WriteLine("An error occurred while migrating the database.");
//        Console.WriteLine(ex.Message);
//        // Log the error or handle it accordingly
//    }
//}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();

