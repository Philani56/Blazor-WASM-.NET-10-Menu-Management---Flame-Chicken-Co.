using CRUD_API.DataAccess;
using CRUD_API.DataAccess.Repository;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddScoped<IAppDbContext, AppDbContext>();
builder.Services.AddScoped<IMenuRepository, MenuRepository>();

builder.Services.AddCors(o =>
{
    o.AddPolicy("BlazorWASM", 
        builder => builder.WithOrigins("https://localhost:7083")
        .AllowAnyHeader()
        .AllowAnyMethod()
     );
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.UseCors("BlazorWASM");

app.Run();
