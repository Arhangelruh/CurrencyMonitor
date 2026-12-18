using CurrencyMonitorService.Application.DTOModels;
using CurrencyMonitorService.Application.Interfaces;
using CurrencyMonitorService.Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace CurrencyMonitorService.Application.Services.EFServices
{
	public class StandartAvailabilityService(IApplicationDbContext db) : IStandartAvailabilityService
	{
		private readonly IApplicationDbContext _db = db ?? throw new ArgumentNullException(nameof(db));

		public async Task AddStandartAvailabilityDaysAsync(List<StandartAvailabilityDto> models, CancellationToken ct)
		{
			if (models.Count == 0)
				return;

			foreach (var model in models) {
				_db.StandartAvailability.Add( new StandartAvailability
				{
					DepartmentId = model.DepartmentId,
					DayCode = model.DayCode,
					OpeningTime = model.OpeningTime,
					ClosingTime = model.ClosingTime
				});
			}
			
			await _db.SaveChangesAsync(ct);
		}

		public async Task DeleteStandartAvailabilityByDepartmentIdAsync(int departmenId, CancellationToken ct)
		{

			await _db.StandartAvailability
				.Where(d => d.DepartmentId == departmenId)
				.ExecuteDeleteAsync(ct);
		}

		public async Task EditStandartAvailabilityDaysAsync(List<StandartAvailabilityDto> models, CancellationToken ct)
		{
			if(models.Count == 0) return;

			var ids = models.Select(m => m.Id).ToList();

			var dbModels = await _db.StandartAvailability
				.Where(x => ids.Contains(x.Id))
				.ToListAsync(ct);

			if (dbModels.Count == 0) return;

			foreach (var dbModel in dbModels) { 
			    var dto = models.First(x => x.Id == dbModel.Id );

				dbModel.OpeningTime = dto.OpeningTime;
				dbModel.ClosingTime = dto.ClosingTime;
			}

			await _db.SaveChangesAsync(ct);
		}

		public async Task<List<StandartAvailabilityDto>> GetStandartAvailabilityDaysByDepartmentIdAsync(int deparmentId, CancellationToken ct)
		{
			var result = await _db.StandartAvailability
				.Where(x => x.DepartmentId == deparmentId)
				.Select(x => new StandartAvailabilityDto
				{
					Id = x.Id,
					DepartmentId = deparmentId,
					DayCode = x.DayCode,
					OpeningTime = x.OpeningTime,
					ClosingTime = x.ClosingTime
				})
				.AsNoTracking()
				.ToListAsync(ct);

			return result;
		}
	}
}
