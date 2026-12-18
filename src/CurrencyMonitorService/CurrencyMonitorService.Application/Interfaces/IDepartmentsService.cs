using CurrencyMonitorService.Application.DTOModels;

namespace CurrencyMonitorService.Application.Interfaces
{
	public interface IDepartmentsService
	{
		/// <summary>
		/// Add new department.
		/// </summary>
		/// <param name="model"></param>
		/// <returns></returns>
		Task AddDepartmentAsync(DepartmentDto model, CancellationToken ct);

		/// <summary>
		/// Get all departments.
		/// </summary>
		/// <returns>List of departments</returns>
		Task<List<DepartmentDto>> GetAllDepartmentsAsync(CancellationToken ct);

		/// <summary>
		/// Edit department.
		/// </summary>
		/// <returns></returns>
		Task EditDepartmentAsync(DepartmentDto model, CancellationToken ct);
	}
}
