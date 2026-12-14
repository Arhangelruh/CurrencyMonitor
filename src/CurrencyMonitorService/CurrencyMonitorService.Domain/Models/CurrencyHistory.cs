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
		public Departments Department { get; set; } = null!;

		/// <summary>
		/// Currency identifier.
		/// </summary>
		public int CurrencyId { get; set; }

		/// <summary>
		/// Navigate to Currencies.
		/// </summary>
		public Currencies Currency { get; set; } = null!;

		/// <summary>
		/// Request identifier.
		/// </summary>
		public int RequestId { get; set; }

		/// <summary>
		/// Navigate to Currencies.
		/// </summary>
		public Requests Request { get; set; } = null!;
	}
}
