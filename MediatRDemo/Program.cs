using MediatRDemo.Features.Users.Repository;

var builder = WebApplication.CreateBuilder(args);

// Add services
builder.Services.AddControllers();

// Add Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// MediatR
builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssemblyContaining<Program>());
builder.Services.AddSingleton<UserRepository>();

var app = builder.Build();

// Enable Swagger (only in dev is common, but for demo keep it ON)
app.UseSwagger();
app.UseSwaggerUI();

app.MapControllers();

app.Run();