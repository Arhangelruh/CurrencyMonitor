using CurrencyMonitorService.Domain.Models;
using CurrencyMonitorService.Infrastructure.Data.Constants;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CurrencyMonitorService.Infrastructure.Data.Configurations
{
	public class NonStandartAvailabilityConfiguration : IEntityTypeConfiguration<NonStandartAvailability>
	{
		public void Configure(EntityTypeBuilder<NonStandartAvailability> builder)
		{
			_ = builder ?? throw new ArgumentNullException(nameof(builder));

			builder.ToTable(TableConstants.non_standart_availability, SchemaConstants.Departments)
			   .HasKey(s => s.Id);

			builder.Property(s => s.Id)
				.HasColumnName("id");

			builder.Property(s => s.DepartmentId)
				.HasColumnName("department_id");

			builder.Property(s => s.Name)
				.HasColumnName("name");

			builder.HasOne(d => d.Department)
				.WithMany(s => s.NonStandartAvailabilities)
				.HasForeignKey(s => s.DepartmentId)
				.OnDelete(DeleteBehavior.Cascade);

			builder.Property(s => s.FromDate)
				.HasColumnName("from_date")
				.HasColumnType("date");

			builder.Property(s => s.ToDate)
				.HasColumnName("to_date")
				.HasColumnType("date");
		}
	}
}
