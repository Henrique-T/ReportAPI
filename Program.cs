using Microsoft.EntityFrameworkCore;
using ReportAPI.Data;
using ReportAPI.Secrets;

var builder = WebApplication.CreateBuilder(args);

// Register the secret provider (mock for demonstration)
builder.Services.AddSingleton<ISecretProvider, MockSecretProvider>();

// Retrieve the connection string from the secret provider
var secretProvider = builder.Services.BuildServiceProvider().GetRequiredService<ISecretProvider>();
var connectionString = secretProvider.GetSecretAsync("DbConnectionString").GetAwaiter().GetResult();

// Register the DbContext with the connection string
builder.Services.AddDbContext<ReportDbContext>(options =>
	options.UseSqlServer(connectionString));

// Register the repository
builder.Services.AddScoped<ReportRepository>();

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
	app.UseSwagger();
	app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
