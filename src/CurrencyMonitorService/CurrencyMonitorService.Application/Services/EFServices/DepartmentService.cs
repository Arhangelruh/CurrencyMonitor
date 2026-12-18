using CurrencyMonitorService.Application.DTOModels;
using CurrencyMonitorService.Application.Interfaces;
using CurrencyMonitorService.Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace CurrencyMonitorService.Application.Services.EFServices
{
	internal class DepartmentService(IApplicationDbContext db) : IDepartmentsService
	{
		private readonly IApplicationDbContext _db = db ?? throw new ArgumentNullException(nameof(db));

		public async Task AddDepartmentAsync(DepartmentDto model, CancellationToken ct)
		{
			ArgumentNullException.ThrowIfNull(model);

			_db.Department.Add(new Department
			{
				DepartmentCode = model.DepartmentCode,
				CashCode = model.CashCode,
				DepartmentName = model.DepartmentName,
				DepartmentAddress = model.DepartmentAddress,
			});

			await _db.SaveChangesAsync(ct);
		}

		public async Task EditDepartmentAsync(DepartmentDto model, CancellationToken ct)
		{
			ArgumentNullException.ThrowIfNull(model);

			var department = await _db.Department.FindAsync(model.Id);
			if (department != null)
			{
				department.CashCode = model.CashCode;
				department.DepartmentName = model.DepartmentName;
				department.DepartmentAddress = model.DepartmentAddress;
				department.DepartmentCode = model.DepartmentCode;
				
				await _db.SaveChangesAsync(ct);
			}

			return;
		}

		public async Task<List<DepartmentDto>> GetAllDepartmentsAsync(CancellationToken ct)
		{
			var departments = await _db.Department
				.AsNoTracking()
				.Select(x => new DepartmentDto
				{
					Id = x.Id,
					DepartmentCode = x.DepartmentCode,
					DepartmentName = x.DepartmentName,
					DepartmentAddress = x.DepartmentAddress,
					CashCode= x.CashCode
				})
				.ToListAsync(ct);

			return departments;
		}
	}
}
