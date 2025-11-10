using ExceptionHandling.Extensions;
using ExceptionHandling.Sample;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new() { 
        Title = "Exception Handling Sample API", 
        Version = "v1",
        Description = "Sample API demonstrating the Exception Handling library"
    });
});

// Add exception handling based on environment
if (builder.Environment.IsDevelopment())
{
    builder.Services.AddExceptionHandlingForDevelopment();
}
else
{
    builder.Services.AddExceptionHandlingForProduction();
}

// Add sample services
builder.Services.AddScoped<IUserService, UserService>();

var app = builder.Build();

// Configure the HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Add exception handling middleware (should be early in pipeline)
app.UseExceptionHandling();

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();
