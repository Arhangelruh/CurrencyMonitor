namespace CurrencyMonitorService.Domain.Models
{
	public class Requests
	{
		/// <summary>
		/// Request Id.
		/// </summary>
		public long Id { get; set; }

		/// <summary>
		/// Request time.
		/// </summary>
		public DateTimeOffset RequestTime { get; set; }

		/// <summary>
		/// Navigation to Currency history.
		/// </summary>
		public ICollection<CurrencyHistory> CurrenciesHistory { get; set; } = null!;
	}
}
