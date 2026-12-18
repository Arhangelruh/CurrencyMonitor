using CurrencyMonitorService.Application.DTOModels;

namespace CurrencyMonitorService.Application.Interfaces
{
	public interface ICurrencyService
	{
		/// <summary>
		/// Add currency.
		/// </summary>
		/// <param name="model">Dto model</param>
		/// <returns></returns>
		Task AddCurrencyAsync(CurrencyDto model, CancellationToken ct);

		/// <summary>
		/// Get all currencies.
		/// </summary>
		/// <returns>List of currency</returns>
		Task <List<CurrencyDto>> GetCurrenciesAsync(CancellationToken ct);
	}
}
