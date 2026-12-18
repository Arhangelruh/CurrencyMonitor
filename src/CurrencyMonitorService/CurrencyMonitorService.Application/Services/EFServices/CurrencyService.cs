using CurrencyMonitorService.Application.DTOModels;
using CurrencyMonitorService.Application.Interfaces;
using CurrencyMonitorService.Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace CurrencyMonitorService.Application.Services.EFServices
{
	public class CurrencyService(IApplicationDbContext db) : ICurrencyService
	{
		private readonly IApplicationDbContext _db = db ?? throw new ArgumentNullException(nameof(db));
		
		public async Task AddCurrencyAsync(CurrencyDto model, CancellationToken ct)
		{
			ArgumentNullException.ThrowIfNull(model);

			_db.Currency.Add(new Currency
			{
				CurrencyName = model.CurrencyName
			});

			await _db.SaveChangesAsync(ct);
		}

		public async Task<List<CurrencyDto>> GetCurrenciesAsync(CancellationToken ct)
		{
			var currencies = await _db.Currency
				.AsNoTracking()
				.Select(x => new CurrencyDto { 
				   Id = x.Id,
				   CurrencyName = x.CurrencyName
				})
				.ToListAsync(ct);

			return currencies;
		}
	}
}
