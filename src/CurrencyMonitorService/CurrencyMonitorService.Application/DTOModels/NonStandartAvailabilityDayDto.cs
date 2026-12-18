namespace CurrencyMonitorService.Application.DTOModels
{
	public class NonStandartAvailabilityDayDto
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
