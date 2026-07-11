using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions; // NullLoggerFactory için şart
using AutoMapper;
using AutoMapper.Configuration;
using TPS.Domain.Interfaces;
using TPS.Infrastructure.Persistence;
using TPS.Infrastructure.Services;
using TPS.API.Mapping;

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));


builder.Services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
builder.Services.AddScoped<ITransactionAnalyticsService, TransactionAnalyticsService>();

var configExpression = new MapperConfigurationExpression();
configExpression.AddProfile<MappingProfile>();

var mapperConfig = new MapperConfiguration(configExpression, NullLoggerFactory.Instance);
IMapper mapper = mapperConfig.CreateMapper();

builder.Services.AddSingleton(mapper);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseAuthorization();
app.MapControllers();
app.Run();