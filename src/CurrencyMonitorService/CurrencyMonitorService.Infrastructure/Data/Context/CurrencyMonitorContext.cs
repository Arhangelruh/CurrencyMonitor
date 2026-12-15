using CurrencyMonitorService.Application.Interfaces;
using CurrencyMonitorService.Domain.Models;
using CurrencyMonitorService.Infrastructure.Data.Configurations;
using Microsoft.EntityFrameworkCore;

namespace CurrencyMonitorService.Infrastructure.Data.Context
{
	public class CurrencyMonitorContext(DbContextOptions<CurrencyMonitorContext> options) : DbContext(options), IApplicationDbContext
	{
		public DbSet<Department> Department { get; set; } = null!;

		public DbSet<Currency> Currency { get; set; } = null!;

		public DbSet<Request> Request { get; set; } = null!;	

		public DbSet<CurrencyHistory> CurrencyHistory { get; set; } = null!;

		public DbSet<StandartAvailability> StandartAvailability { get; set; } = null!;

		public DbSet<NonStandartAvailability> NonStandartAvailability { get; set; } = null!;

		public DbSet<NonStandartAvailabilityDay> NonStandartAvailabilityDay { get; set; } = null!;

		protected override void OnModelCreating(ModelBuilder modelBuilder)
		{
			modelBuilder = modelBuilder ?? throw new ArgumentNullException(nameof(modelBuilder));

			modelBuilder.ApplyConfiguration(new CurrencyConfiguration());
			modelBuilder.ApplyConfiguration(new DepartmentConfiguration());
			modelBuilder.ApplyConfiguration(new CurrencyHistoryConfiguration());
			modelBuilder.ApplyConfiguration(new RequestConfiguration());
			modelBuilder.ApplyConfiguration(new StandartAvailabilityConfiguration());
			modelBuilder.ApplyConfiguration(new NonStandartAvailabilityConfiguration());
			modelBuilder.ApplyConfiguration(new NonStandartAvailabilityDaysConfiguration());

			base.OnModelCreating(modelBuilder);
		}
	}
}
