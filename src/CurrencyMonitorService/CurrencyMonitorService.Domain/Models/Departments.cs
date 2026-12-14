namespace CurrencyMonitorService.Domain.Models
{
	public class Departments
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
		/// Navigation to Currency history.
		/// </summary>
		public ICollection<CurrencyHistory> CurrenciesHistory { get; set; } = null!;

		/// <summary>
		/// Navigation to standart shift.
		/// </summary>
		public ICollection<StandartAvailability>? StandartAvailabilities { get; set; }

		/// <summary>
		/// Navigation to non standart shift.
		/// </summary>
		public ICollection<NonStandartAvailability>? NonStandartAvailabilities { get; set; }
	}
}
