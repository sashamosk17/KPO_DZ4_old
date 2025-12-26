using Microsoft.EntityFrameworkCore;
using OrdersService.Data;
using OrdersService.Hubs;
using OrdersService.Services;
using OrdersService.Services.Abstractions;
using SharedLibrary.RabbitMQ;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

builder.Services.AddSignalR();

builder.Services.AddDbContext<OrdersDbContext>(options =>
{
    var connectionString = builder.Configuration.GetConnectionString("OrdersDb");
    options.UseNpgsql(connectionString);
});

builder.Services.AddScoped<IOrderService, OrderService>();
builder.Services.AddScoped<IOutboxPublisher, OutboxPublisher>();

builder.Services.AddSingleton<IMessagePublisher>(sp =>
    new RabbitMqPublisher("rabbitmq"));

builder.Services.AddSingleton<IMessageSubscriber>(sp =>
    new RabbitMqSubscriber("rabbitmq"));


builder.Services.AddSingleton<IPaymentResultSubscriber, PaymentResultSubscriber>();
builder.Services.AddHostedService<OutboxPublisherWorker>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// app.UseHttpsRedirection();
app.UseCors("AllowAll");
app.UseAuthorization();
app.MapControllers();

app.MapHub<OrderStatusHub>("/hubs/order-status");

var resultSubscriber = app.Services.GetRequiredService<IPaymentResultSubscriber>();
resultSubscriber.Start();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<OrdersDbContext>();
    db.Database.Migrate();
}

app.Run();
