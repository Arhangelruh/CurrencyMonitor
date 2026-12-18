using CurrencyMonitorService.Application.DTOModels;

namespace CurrencyMonitorService.Application.Interfaces
{
	public interface IStandartAvailabilityService
	{
		/// <summary>
		/// Add standart shift.
		/// </summary>
		/// <param name="models">Standart shift of availability by days</param>
		/// <returns></returns>
		Task AddStandartAvailabilityDaysAsync(List<StandartAvailabilityDto> models, CancellationToken ct);

		/// <summary>
		/// Get standart shift by department id.
		/// </summary>
		/// <param name="departmenId"></param>
		/// <returns>List of days and working hours</returns>
		Task<List<StandartAvailabilityDto>> GetStandartAvailabilityDaysByDepartmentIdAsync(int departmenId, CancellationToken ct);

		/// <summary>
		/// Edit standart shifts.
		/// </summary>
		/// <param name="models"></param>
		/// <returns></returns>
		Task EditStandartAvailabilityDaysAsync(List<StandartAvailabilityDto> models, CancellationToken ct);

		/// <summary>
		/// Delete standart shift by department id.
		/// </summary>
		/// <param name="departmentId">department id</param>
		/// <returns></returns>
		Task DeleteStandartAvailabilityByDepartmentIdAsync(int departmenId, CancellationToken ct);
	}
}
