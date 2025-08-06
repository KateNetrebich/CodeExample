using KaterynaNetrebychTestTaskShopService.WebApi.Extensions;
using ShopService.Domain.Services.Mapping;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.ConfigureInAppServices();
builder.ConfigureOptions();
builder.ConfigureApi();
builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddAutoMapper(typeof(MappingProfile));

var app = builder.Build();
await app.RunMigrations();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
