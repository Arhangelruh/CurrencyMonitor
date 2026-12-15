using CurrencyMonitorService.Domain.Models;
using CurrencyMonitorService.Infrastructure.Data.Constants;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CurrencyMonitorService.Infrastructure.Data.Configurations
{
	/// <summary>
	/// EF Configuration for Departments.
	/// </summary>
	public class DepartmentConfiguration : IEntityTypeConfiguration<Department>
	{
		public void Configure(EntityTypeBuilder<Department> builder)
		{
			_ = builder ?? throw new ArgumentNullException(nameof(builder));
			

			builder.ToTable(TableConstants.department, SchemaConstants.Departments)
			   .HasKey(department => department.Id);

			builder.Property(d => d.Id)
				.HasColumnName("id");			

			builder.Property(department => department.DepartmentCode)
				.HasColumnName("department_code")
				.IsRequired();

			builder.Property(d => d.CashCode)
				.HasColumnName("cash_code");

			builder.Property(d => d.DepartmentName)
				.HasColumnName("department_name");

			builder.Property(d => d.DepartmentAddress)
				.HasColumnName("department_address");
		}
	}
}
