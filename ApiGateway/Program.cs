var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddHttpClient("PaymentsService", client =>
{
    client.BaseAddress = new Uri("http://payments-service:8080");
    client.Timeout = TimeSpan.FromSeconds(30);
});

builder.Services.AddHttpClient("OrdersService", client =>
{
    client.BaseAddress = new Uri("http://orders-service:8080");
    client.Timeout = TimeSpan.FromSeconds(30);
});


builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseCors();
app.UseAuthorization();
app.MapControllers();
app.Run();
