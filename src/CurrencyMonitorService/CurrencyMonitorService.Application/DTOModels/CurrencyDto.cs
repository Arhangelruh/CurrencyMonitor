namespace CurrencyMonitorService.Application.DTOModels
{
	public class CurrencyDto
	{
		/// <summary>
		/// Currency Id.
		/// </summary>
		public int Id { get; set; }

		/// <summary>
		/// Currency name.
		/// </summary>
		public string CurrencyName { get; set; } = null!;
	}
}
