namespace CurrencyMonitorService.Domain.Models
{
	public class CurrencyHistory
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
		/// Navigate to Departments.
		/// </summary>
		public Department Department { get; set; } = null!;

		/// <summary>
		/// Currency identifier.
		/// </summary>
		public int CurrencyId { get; set; }

		/// <summary>
		/// Navigate to Currencies.
		/// </summary>
		public Currency Currency { get; set; } = null!;

		/// <summary>
		/// Request identifier.
		/// </summary>
		public long RequestId { get; set; }

		/// <summary>
		/// Navigate to Currencies.
		/// </summary>
		public Request Request { get; set; } = null!;
	}
}
