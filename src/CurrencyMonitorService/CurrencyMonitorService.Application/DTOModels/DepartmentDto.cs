namespace CurrencyMonitorService.Application.DTOModels
{
	public class DepartmentDto
	{
		/// <summary>
		/// Department id.
		/// </summary>
		public int Id { get; set; }

		/// <summary>
		/// Department code.
		/// </summary>
		public int DepartmentCode { get; set; }

		/// <summary>
		/// Department cash code.
		/// </summary>
		public int CashCode { get; set; }

		/// <summary>
		/// Department name.
		/// </summary>
		public string? DepartmentName { get; set; }

		/// <summary>
		/// Department address.
		/// </summary>
		public string? DepartmentAddress { get; set; }

		/// <summary>
		/// Standart availability.
		/// </summary>
		public StandartAvailabilityDto? StandartAvailability { get; set; }

		/// <summary>
		/// Non standart availability shifts.
		/// </summary>
		public List<NonStandartAvailabilityDto>? NonStandartAvailabilities { get; set; }
	}
}
