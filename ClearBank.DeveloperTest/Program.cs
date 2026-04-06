using ClearBank.DeveloperTest.Data;
using ClearBank.DeveloperTest.Services;
using ClearBank.DeveloperTest.Types;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace ClearBank.DeveloperTest;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = Host.CreateDefaultBuilder(args);
        
        builder.ConfigureAppConfiguration((_, config) =>
            config
                .AddJsonFile("appsettings.json", optional: false));
        
        builder.ConfigureServices((hostContext, services) =>
            services
                .Configure<DataStoreOptions>(hostContext.Configuration.GetSection(DataStoreOptions.DataStoreOptionsName)));
        
        builder.ConfigureServices((_, services) =>
            services
                .AddTransient<IPaymentSchemeValidatorFactory, PaymentSchemeValidatorFactory>()
                .AddTransient<IDataStoreFactory, DataStoreFactory>()
                .AddTransient<IPaymentService, PaymentService>());

        var app = builder.Build();
        app.Run();
    }
}
