namespace CurrencyMonitorService.Application.DTOModels
{
	public class StandartAvailabilityDto
	{
		/// <summary>
		/// Standart shift Id.
		/// </summary>
		public long Id { get; set; }

		/// <summary>
		/// Department identifier.
		/// </summary>
		public int DepartmentId { get; set; }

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
