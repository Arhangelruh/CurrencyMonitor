using CurrencyMonitorService.Application.DTOModels;

namespace CurrencyMonitorService.Application.Interfaces
{
	public interface INonStandartAvailabilityService
	{
		/// <summary>
		/// Add non standart availability shifts.
		/// </summary>
		/// <param name="model">List of dto models nonstandart shifts availability</param>
		/// <returns></returns>
		Task AddNonStandartShiftsAvailabilityAsync(List<NonStandartAvailabilityDto> models, CancellationToken ct);

		/// <summary>
		/// Edit non standart availability shift.
		/// </summary>
		/// <param name="model">NonStandartAvailabilityDto dto model</param>
		/// <returns></returns>
		Task EditNonStandartAvailabilityAsync(List<NonStandartAvailabilityDto> models, CancellationToken ct);

		/// <summary>
		/// Delete non standart availability shifts by department.
		/// </summary>
		/// <param name="id">department id</param>
		/// <returns></returns>
		Task DeleteNonStandartShiftsAvailabilityAsync(List<NonStandartAvailabilityDto> models, CancellationToken ct);
	}
}
