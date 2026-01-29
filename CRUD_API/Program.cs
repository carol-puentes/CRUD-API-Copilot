//using System.Reflection.Metadata;

//var builder = WebApplication.CreateBuilder(args);
//// Add services to the container.
//builder.Services.AddControllers();
//// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
//builder.Services.AddOpenApi();

//var app = builder.Build();

//var blogs = new List<Blog>
//{
//    new Blog {Title="My first blog", Body="This my firts blog"},
//    new Blog {Title="My second blog", Body="This my second blog"}
//};

//app.MapGet("/", () => "I am not robot");


////VISUALIACION (R)
//app.MapGet("/blogs", () => { return blogs; });

////FILTRADO 
//app.MapGet("/blogs/{id}", (int id) => {
//    if (id < 0 || id > blogs.Count)
//    {
//        return Results.NotFound();
//    }
//    else
//    {
//        return Results.Ok(blogs[id]);
//    }
//});

////CREACION (C)  
//app.MapPost("/blogs", (Blog blog) =>
//{
//    blogs.Add(blog);
//    return Results.Created($"/blogs/{blogs.Count - 1}", blogs);
//});

////ELIMINACION (D)

//app.MapDelete("/blogs/{id}", (int id) => {

//    if (id < 0 || id > blogs.Count)
//    {
//        return Results.NotFound();
//    }
//    else
//    {
//        blogs.Remove(blogs[id]);
//        return Results.Ok(blogs);
//    }
//});

////ACTULIZACION (U)
//app.MapPut("/blogs/{id}", (int id, Blog blog) => {

//    if (id < 0 || id > blogs.Count)
//    {
//        return Results.NotFound();
//    }
//    else
//    {
//        blogs[id] = blog;
//        return Results.Ok(blogs);
//    }
//});



//// Configure the HTTP request pipeline.
//if (app.Environment.IsDevelopment())
//{
//    app.MapOpenApi();
//}

//app.UseHttpsRedirection();

//app.UseAuthorization();

//app.MapControllers();

//app.Run();


//public class Blog
//{
//    public string Title { get; set; }
//    public string Body { get; set; }
//}


using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Hosting;

var builder = WebApplication.CreateBuilder(args);

// Servicios
builder.Services.AddControllers();
builder.Services.AddOpenApi();

var app = builder.Build();

// --------------------
// Middleware de Logging
// --------------------
app.Use(async (context, next) =>
{
    Console.WriteLine($"[{DateTime.Now}] {context.Request.Method} {context.Request.Path}");
    await next();
});

// Datos en memoria (simula BD)
var blogs = new List<Blog>
{
    new Blog { Title = "My first blog", Body = "This is my first blog" },
    new Blog { Title = "My second blog", Body = "This is my second blog" }
};

// Endpoint raíz
app.MapGet("/", () => "I am not a robot");

// --------------------
// READ (GET)
// --------------------
app.MapGet("/blogs", () =>
{
    return Results.Ok(blogs);
});

app.MapGet("/blogs/{id}", (int id) =>
{
    if (id < 0 || id >= blogs.Count)
        return Results.NotFound("Blog not found");

    return Results.Ok(blogs[id]);
});

// --------------------
// CREATE (POST)
// --------------------
app.MapPost("/blogs", (Blog blog) =>
{
    if (string.IsNullOrWhiteSpace(blog.Title) ||
        string.IsNullOrWhiteSpace(blog.Body))
    {
        return Results.BadRequest("Title and Body are required");
    }

    blogs.Add(blog);
    return Results.Created($"/blogs/{blogs.Count - 1}", blog);
});

// --------------------
// UPDATE (PUT)
// --------------------
app.MapPut("/blogs/{id}", (int id, Blog blog) =>
{
    if (id < 0 || id >= blogs.Count)
        return Results.NotFound("Blog not found");

    if (string.IsNullOrWhiteSpace(blog.Title) ||
        string.IsNullOrWhiteSpace(blog.Body))
    {
        return Results.BadRequest("Invalid blog data");
    }

    blogs[id] = blog;
    return Results.Ok(blog);
});

// --------------------
// DELETE (DELETE)
// --------------------
app.MapDelete("/blogs/{id}", (int id) =>
{
    if (id < 0 || id >= blogs.Count)
        return Results.NotFound("Blog not found");

    blogs.RemoveAt(id);
    return Results.Ok(blogs);
});

// OpenAPI (Swagger)
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
app.Run();

// --------------------
// Modelo
// --------------------
public class Blog
{
    public string Title { get; set; }
    public string Body { get; set; }
}
