namespace CurrencyMonitorService.Domain.Models
{
	public class Currencies
	{
		/// <summary>
		/// Currency Id.
		/// </summary>
		public int Id { get; set; }

		/// <summary>
		/// Currency name.
		/// </summary>
		public string CurrencyName { get; set; } = null!;

		/// <summary>
		/// Navigation to CurrencyHistory.
		/// </summary>
		public ICollection<CurrencyHistory> CurrenciesHistory { get; set; } = null!;
	}
}
