using CryptoRatingAPI.Data;
using CryptoRatingAPI.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Register data fetch, rating services, and repositories.
builder.Services.AddSingleton<DataFetchService>();
builder.Services.AddSingleton<RatingService>();
builder.Services.AddSingleton<CoinRepository>();
builder.Services.AddControllers();
// Add swagger for API documentation
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    // Enable Swagger UI in development for easy API testing
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
