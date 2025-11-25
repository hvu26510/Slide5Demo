using Microsoft.AspNetCore.RateLimiting;
using Microsoft.OpenApi.Writers;
using System.Threading.RateLimiting;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

//Cấu hình Rate Limitter
builder.Services.AddRateLimiter(options =>
{
    options.AddFixedWindowLimiter("fixed", opt =>
    {
        opt.PermitLimit = 5; //Gioi han so luong request
        opt.Window = TimeSpan.FromSeconds(5);// gioi han thoi gian 10s
        opt.QueueLimit = 0;
        opt.QueueProcessingOrder = QueueProcessingOrder.OldestFirst;
    });

    options.OnRejected = async (context, token) =>
    {
        context.HttpContext.Response.StatusCode = StatusCodes.Status429TooManyRequests;
        context.HttpContext.Response.ContentType = "application/json";
        await context.HttpContext.Response.WriteAsync(

            """
            {
                "error": "Qua nhieu yeu cau",
                "message": "Qua gioi han",
                "status": 429
            }
            """,
            token
            );

    };

});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

//them limiter
app.UseRateLimiter();
//Su dung ratelimiter trong Minimal API
app.MapGet("/hello",()=>"Xin chao").RequireRateLimiting("fixed");


app.UseHttpsRedirection();


app.Run();

