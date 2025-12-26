using Microsoft.EntityFrameworkCore;
using PaymentsService.Data;
using PaymentsService.Services;
using PaymentsService.Services.Abstractions;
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

builder.Services.AddDbContext<PaymentsDbContext>(options =>
{
    var connectionString = builder.Configuration.GetConnectionString("PaymentsDatabase")
        ?? throw new InvalidOperationException("Connection string 'PaymentsDatabase' not found.");
    options.UseNpgsql(connectionString);
});

builder.Services.AddScoped<IAccountService, AccountService>();
builder.Services.AddScoped<IPaymentProcessor, PaymentProcessor>();
builder.Services.AddScoped<IOutboxPublisher, OutboxPublisher>();

builder.Services.AddSingleton<IMessagePublisher>(sp =>
    new RabbitMqPublisher("rabbitmq"));

builder.Services.AddSingleton<IMessageSubscriber>(sp =>
    new RabbitMqSubscriber("rabbitmq"));

builder.Services.AddSingleton<IPaymentCommandSubscriber, PaymentCommandSubscriber>();
builder.Services.AddHostedService<OutboxPublisherWorker>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors("AllowAll");
app.UseAuthorization();
app.MapControllers();

var commandSubscriber = app.Services.GetRequiredService<IPaymentCommandSubscriber>();
commandSubscriber.Start();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<PaymentsDbContext>();
    db.Database.Migrate();
}

app.Run();
