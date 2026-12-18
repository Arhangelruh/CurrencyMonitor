namespace CurrencyMonitorService.Application.DTOModels
{
	public class NonStandartAvailabilityDto
	{
		/// <summary>
		/// Id.
		/// </summary>
		public long Id { get; set; }

		/// <summary>
		/// Department identifier.
		/// </summary>
		public int DepartmentId { get; set; }

		/// <summary>
		/// Shifts name.
		/// </summary>
		public string? Name { get; set; }

		/// <summary>
		/// Start non standart shift.
		/// </summary>
		public DateOnly FromDate { get; set; }

		/// <summary>
		/// End non standart shift
		/// </summary>
		public DateOnly ToDate { get; set; }

		/// <summary>
		/// Days shifts.
		/// </summary>
		public List<NonStandartAvailabilityDayDto>? DaysAvailability { get; set; }
	}
}
