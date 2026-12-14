namespace CurrencyMonitorService.Domain.Models
{
	public class NonStandartAvailability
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
		/// Navigate to department.
		/// </summary>
		public Departments Department { get; set; } = null!;

		/// <summary>
		/// Shifts name.
		/// </summary>
		public string Name { get; set; } = null!;

		/// <summary>
		/// Start non standart shift.
		/// </summary>
		public DateOnly FromDate { get; set; }

		/// <summary>
		/// End non standart shift
		/// </summary>
		public DateOnly ToDate { get; set; }
	}
}
