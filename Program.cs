using Microsoft.EntityFrameworkCore;
using TodoList.Dbfolder;
using TodoList.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddDbContext<Tododbcontext>(options => options.UseSqlServer(builder.Configuration.GetConnectionString("tdbs")));
builder.Services.AddScoped<Tododservice>();
builder.Services.AddCors(option =>
{
    option.AddPolicy("any", policy => policy.
    AllowAnyHeader()
    .AllowAnyMethod()
    .AllowAnyOrigin());
});
var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();
app.UseCors("any");
app.MapControllers();

app.Run();
