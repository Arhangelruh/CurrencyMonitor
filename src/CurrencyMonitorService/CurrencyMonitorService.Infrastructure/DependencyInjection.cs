using CurrencyMonitorService.Application.Interfaces;
using CurrencyMonitorService.Infrastructure.Data.Context;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace CurrencyMonitorService.Infrastructure
{
	public static class DependencyInjection
	{
		public static IServiceCollection AddInfrastructure(
			this IServiceCollection services,
			IConfiguration configuration)
		{
			var connectionString =
			configuration.GetConnectionString("CoinMonitor")
			?? Environment.GetEnvironmentVariable("CoinMonitor");

			if (string.IsNullOrWhiteSpace(connectionString))
				throw new InvalidOperationException("Connection string is not configured.");

			services.AddDbContext<CurrencyMonitorContext>(options =>
			options.UseNpgsql(connectionString));

			services.AddScoped<IApplicationDbContext>(sp =>
				sp.GetRequiredService<CurrencyMonitorContext>());

			return services;
		}
	}
}
