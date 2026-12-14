namespace CurrencyMonitorService.Domain.Models
{
	public class NonStandartAvailabilityDay
	{
		/// <summary>
		/// Id.
		/// </summary>
		public long Id { get; set; }

		/// <summary>
		/// Non standart shift identifier.
		/// </summary>
		public long NonStandartAvailabilityId { get; set; }

		/// <summary>
		/// Nafigate to NonStandartAvailability.
		/// </summary>
		public NonStandartAvailability NonStandartAvailability { get; set; } = null!;

		/// <summary>
		/// Day of week code.
		/// </summary>
		public int DayCode { get; set; }

		/// <summary>
		/// Openning time.
		/// </summary>
		public TimeOnly OpeningTime { get; set; }

		/// <summary>
		/// Closing time.
		/// </summary>
		public TimeOnly ClosingTime { get; set; }
	}
}
