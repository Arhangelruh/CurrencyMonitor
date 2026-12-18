using CurrencyMonitorService.Application.DTOModels;
using CurrencyMonitorService.Application.Interfaces;
using CurrencyMonitorService.Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace CurrencyMonitorService.Application.Services.EFServices
{
	public class NonStandartAvailabilityService(IApplicationDbContext db) : INonStandartAvailabilityService
	{

		private readonly IApplicationDbContext _db = db ?? throw new ArgumentNullException(nameof(db));

		public async Task AddNonStandartShiftsAvailabilityAsync(List<NonStandartAvailabilityDto> models, CancellationToken ct)
		{
			if (models.Count == 0)
				return;

			foreach (var model in models)
			{
				var newNonStandartShift = new NonStandartAvailability
				{
					DepartmentId = model.DepartmentId,
					Name = model.Name,
					FromDate = model.FromDate,
					ToDate = model.ToDate
				};

				_db.NonStandartAvailability.Add(newNonStandartShift);

				if (model.DaysAvailability != null && model.DaysAvailability.Count > 0)
				{
					foreach (var day in model.DaysAvailability)
					{
						_db.NonStandartAvailabilityDay.Add(new NonStandartAvailabilityDay
						{
							NonStandartAvailabilityId = newNonStandartShift.Id,
							DayCode = day.DayCode,
							OpeningTime = day.OpeningTime,
							ClosingTime = day.ClosingTime
						});
					}
				}
			}

			await _db.SaveChangesAsync(ct);
		}

		public async Task DeleteNonStandartShiftsAvailabilityAsync(List<NonStandartAvailabilityDto> models, CancellationToken ct)
		{
			if (models.Count == 0)
				return;

			var ids = models.Select(m => m.Id).ToList();

			await _db.NonStandartAvailability
				.Where(m => ids.Contains(m.Id))
				.ExecuteDeleteAsync(ct);
		}




		public async Task EditNonStandartAvailabilityAsync(List<NonStandartAvailabilityDto> models, CancellationToken ct)
		{
			if (models.Count == 0) return;

			var ids = models.Select(m => m.Id).ToList();

			var dbModels = await _db.NonStandartAvailability
				.AsNoTracking()
				.Where(x => ids.Contains(x.Id))
				.Include(x => x.NonStandartAvailabilityDays)
				.ToListAsync(ct);

			if(dbModels.Count == 0) return;

			foreach (var dbModel in dbModels)
			{
				var dto = models.First(x => x.Id == dbModel.Id);

				dbModel.Name = dto.Name;
				dbModel.FromDate = dto.FromDate;
				dbModel.ToDate = dto.ToDate;

				if(dto.DaysAvailability != null)
				UpdateDays(dbModel, dto.DaysAvailability);
			}

			await _db.SaveChangesAsync(ct);
		}

		private static void UpdateDays(
			NonStandartAvailability entity,
			List<NonStandartAvailabilityDayDto> days)
		{
			var newdaysByCode = days.ToDictionary(x => x.DayCode);

			if (entity.NonStandartAvailabilityDays == null)
				return;

			var daysToDelete = entity.NonStandartAvailabilityDays
				.Where(x => !newdaysByCode.ContainsKey(x.DayCode))
				.ToList();

			foreach (var day in daysToDelete)
				entity.NonStandartAvailabilityDays.Remove(day);

			foreach (var day in days)
			{
				var checkDay = entity.NonStandartAvailabilityDays.FirstOrDefault(x => x.DayCode == day.DayCode);

				if(checkDay is null)
				{
					entity.NonStandartAvailabilityDays.Add(new NonStandartAvailabilityDay
					{
						DayCode = day.DayCode,
						OpeningTime = day.OpeningTime,
						ClosingTime = day.ClosingTime
					});
				}
				else
				{
					if (checkDay.OpeningTime != day.OpeningTime)
						checkDay.OpeningTime = day.OpeningTime;

					if(checkDay.ClosingTime != day.ClosingTime)
						checkDay.ClosingTime = day.ClosingTime;
				}				
			}
		}
	}
}
