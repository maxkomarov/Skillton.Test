
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using Skillton.Test.Abstract;
using Skillton.Test.Console_Net48.Services;
using Skillton.Test.DataAccess;
using Skillton.Test.Logging;
using Skillton.Test.Settings;
using System.Linq;

namespace Skillton.Test.WebAPI
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            ConfigService configService = new();
            LogService logService = new(configService.Config.LogConfigParams);

            builder.Services.AddScoped<IConfigService, ConfigService>((a) => configService);
            builder.Services.AddScoped<Abstract.ILogger, LogService>((a) => logService);
            builder.Services.AddScoped<IDataBaseService, SqlCEDatabaseService>();
            builder.Services.AddScoped<IEmployeeRepository, EmployeeRepository>();

            builder.Services.AddControllers();
            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
            
            builder.Services.AddOpenApi();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
