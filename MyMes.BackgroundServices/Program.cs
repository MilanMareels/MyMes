using Microsoft.EntityFrameworkCore;
using MyMes.BackgroundServices.Services;
using MyMes.Domain.Mappings;
using MyMes.Infrastructure.Context;

namespace MyMes.BackgroundServices
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = Host.CreateApplicationBuilder(args);

            builder.Logging.ClearProviders();
            builder.Logging.AddConsole();

            builder.Services.AddDbContext<MyMesContext>(options => 
                options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

            builder.Services.AddHostedService<ExternalMessagesQueService>();

            builder.Services.AddSingleton<ProductMapper>();

            var host = builder.Build();
            host.Run();
        }
    }
}
