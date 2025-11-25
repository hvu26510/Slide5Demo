using InputValidationDemo.Models;
using System.ComponentModel.DataAnnotations;
using FluentValidation.AspNetCore;
using FluentValidation;
using InputValidationDemo.Validator;
using Ganss.Xss;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

//Them validation
builder.Services.AddFluentValidationAutoValidation();
builder.Services.AddValidatorsFromAssemblyContaining<ProductValidator>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

List<Product> products = new List<Product>();

app.MapPost("/productFluentValidate", async (Product p, IValidator<Product> validator) =>
{
    var results = await validator.ValidateAsync(p);

    if (!results.IsValid)
    {
        return Results.BadRequest(results.Errors);
    }

    products.Add(p);
    return Results.Created($"/product/{p.Id}", p);
});

app.MapPost("/productDAValidate", (Product p) =>
{
    // Validate
    var errors = ValidateMethod(p);

    if (errors.Any())
    {
        return Results.BadRequest(errors);
    }
    products.Add(p);
    return Results.Created($"/product/{p.Id}", p);

});

app.MapGet("/age/{age:int:range(0,100)}", (int age) =>$"Age hop le:{age}");

app.MapPost("/PostBaiViet", (Post post) =>
{
    //Khoi tao
    var sanitizer = new HtmlSanitizer();
    //Lam sach
    post.Title = sanitizer.Sanitize(post.Title);
    post.Content = sanitizer.Sanitize(post.Content);

    // tra ve ket qua
    return Results.Ok(post);
});

app.Run();


//Phuong thuc dung de validate theo DataAnotation
static Dictionary<string, string[]> ValidateMethod(object model)
{
    var results = new List<ValidationResult>();
    var context = new ValidationContext(model);

    Validator.TryValidateObject(model, context, results, true);

    return results
        .GroupBy(r => r.MemberNames.FirstOrDefault() ?? string.Empty)
        .ToDictionary(
            g=>g.Key,
            g=>g.Select(r=>r.ErrorMessage ?? "Khong hop le").ToArray()
        );

}

public class Post
{
    public string Title {  get; set; }
    public string Content { get; set; }
}

