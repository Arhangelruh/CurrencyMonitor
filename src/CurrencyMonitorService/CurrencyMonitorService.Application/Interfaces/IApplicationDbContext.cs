using CurrencyMonitorService.Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace CurrencyMonitorService.Application.Interfaces
{
	public interface IApplicationDbContext
	{
		/// <summary>
		/// Departments.
		/// </summary>
		DbSet<Department> Department { get; }

		/// <summary>
		/// Currencies.
		/// </summary>
		DbSet<Currency> Currency { get; }

		/// <summary>
		/// Requests.
		/// </summary>
		DbSet<Request> Request { get; }

		/// <summary>
		/// CurrencyHistory.
		/// </summary>
		DbSet<CurrencyHistory> CurrencyHistory { get; }

		/// <summary>
		/// Standart availability.
		/// </summary>
		DbSet<StandartAvailability> StandartAvailability { get; }

		/// <summary>
		/// Non standart availability.
		/// </summary>
		DbSet<NonStandartAvailability> NonStandartAvailability { get; }

		/// <summary>
		/// Non standart availability days.
		/// </summary>
		DbSet<NonStandartAvailabilityDay> NonStandartAvailabilityDay { get; }

		Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
	}
}
