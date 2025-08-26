using EF.Data;
using EF.Repositories.Contract;
using EF.Repositories.Implementation;
using EF.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Add DbContext
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer("Server=(localdb)\\MSSQLLocalDB;Database=Test;Trusted_Connection=True;"));

// Register repositories and servicesbuilder.Services.AddScoped<ISpecSNoteRepository, SpecSNoteRepository>();
builder.Services.AddScoped<ISNoteVersionRepository, SNoteVersionRepository>();
builder.Services.AddScoped<SpecSNoteService>();
builder.Services.AddScoped<SNoteVersionService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
