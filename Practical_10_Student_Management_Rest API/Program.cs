
var builder = WebApplication.CreateBuilder(args);

// 1. Controller Registration
builder.Services.AddControllers();

// 2. Swagger / OpenAPI Registration
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// 3. Request Logging Middleware
app.Use(async (context, next) =>
{
    string method = context.Request.Method;
    string path = context.Request.Path;

    Console.WriteLine(
        $"[Incoming Request] {method} {path} - Time: {DateTime.Now:yyyy-MM-dd HH:mm:ss}");

    await next();
});

// 4. Swagger Middleware
app.UseSwagger();
app.UseSwaggerUI();

// 5. HTTPS Redirection Middleware
app.UseHttpsRedirection();

// 6. Authorization Middleware
app.UseAuthorization();

// 7. Controller Endpoint Mapping
app.MapControllers();

app.Run();
