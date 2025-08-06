using FluentValidation;
using FluentValidation.AspNetCore;
using KaterynaNetrebychTestTaskShopService.WebApi.Swagger;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using ShopService.Data.Context.DataContext.Interface;
using ShopService.Data.Context.DataContext;
using ShopService.Data.Context.Options;
using KaterynaNetrebychTestTaskShopService.WebApi.Validators;
using System.Security.Claims;
using ShopService.Domain.Services.Interface;
using ShopService.Domain.Services.ControllerService;
using ShopService.Domain.Services.Repositories.Interface;
using ShopService.Domain.Services.Repositories;
using ShopService.WebApi.Validators;

namespace KaterynaNetrebychTestTaskShopService.WebApi.Extensions
{
    public static class ConfigurationExtension
    {
        public static void ConfigureOptions(this WebApplicationBuilder builder)
        {
            builder.Services.Configure<ConnectionOptions>(builder.Configuration.GetSection(nameof(ConnectionOptions)));
        }

        public static void ConfigureApi(this WebApplicationBuilder builder)
        {
            builder.Services.AddControllers(options => options.Filters.Add(typeof(ModelValidationFilter)));
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.Configure<ApiBehaviorOptions>(options =>
            {
                options.SuppressModelStateInvalidFilter = true;
            });

            builder.Services.AddFluentValidationAutoValidation();
            builder.Services.AddFluentValidationClientsideAdapters();
            builder.Services.AddValidatorsFromAssembly(typeof(CreateUserRequestValidator).Assembly);
            builder.Services.AddValidatorsFromAssembly(typeof(GetUserRequestValidator).Assembly);
            builder.Services.AddValidatorsFromAssembly(typeof(CreateProductRequestValidator).Assembly);
            builder.Services.AddValidatorsFromAssembly(typeof(CreatePurchaseRequestValidator).Assembly);
            builder.Services.AddValidatorsFromAssembly(typeof(GetUserPurchaseRequestValidator).Assembly);
            builder.Services.AddValidatorsFromAssembly(typeof(PurchaseItemRequestValidator).Assembly);
        }

        public static void ConfigureInAppServices(this WebApplicationBuilder builder)
        {
            builder.Services.AddSingleton<IConnectionOptions>(sp => sp.GetRequiredService<IOptions<ConnectionOptions>>().Value);

            builder.Services.AddDbContext<IDataContext, DataContext>((provider, options) =>
            {
                var connectionOptions = provider.GetRequiredService<IConnectionOptions>();

                var configuration = provider.GetRequiredService<IConfiguration>();
                var environment = builder.Environment.EnvironmentName;
                string connectionString = connectionOptions.ConnectionString;
                if (builder.Environment.IsDevelopment())
                {
                    options
                        .EnableDetailedErrors()
                        .EnableSensitiveDataLogging();
                }

                options
                    .UseLoggerFactory(provider.GetService<ILoggerFactory>())
                    .UseNpgsql(connectionString, x => x.MigrationsAssembly("ShopService.Data.Migrations"));
            });

            builder.Services.AddAutoMapper(AppDomain.CurrentDomain.GetAssemblies());
            builder.Services.AddScoped<IUserControllerService, UserControllerService>();
            builder.Services.AddScoped<IUserRepository, UserRepository>();
            builder.Services.AddScoped<IProductControllerІService, ProductControllerІService>();
            builder.Services.AddScoped<IPurchaseControllerService, PurchaseControllerService>();
            builder.Services.AddScoped<IProductRepository, ProductRepository>();
            builder.Services.AddScoped<IPurchaseRepository, PurchaseRepository>();
        }
    }
}
