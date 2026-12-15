using CurrencyMonitorService.Domain.Models;
using CurrencyMonitorService.Infrastructure.Data.Constants;
using Microsoft.EntityFrameworkCore;

namespace CurrencyMonitorService.Infrastructure.Data.Configurations
{
	public class StandartAvailabilityConfiguration : IEntityTypeConfiguration<StandartAvailability>
	{
		public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<StandartAvailability> builder)
		{
			_ = builder ?? throw new ArgumentNullException(nameof(builder));

			builder.ToTable(TableConstants.standart_availability, SchemaConstants.Departments)
				.HasKey(s => s.Id);

			builder.Property(s => s.Id)
				.HasColumnName("id");

			builder.Property(s => s.DepartmentId)
				.HasColumnName("department_id")
				.IsRequired();

			builder.HasOne(d => d.Department)
				.WithMany(s => s.StandartAvailabilities)
				.HasForeignKey(d => d.DepartmentId)
				.OnDelete(DeleteBehavior.Cascade);

			builder.Property(s => s.DayCode)
				.HasColumnName("day_code")
				.IsRequired();

			builder.Property(s => s.OpeningTime)
				.HasColumnName("opening_time")
				.HasColumnType("time without time zone");

			builder.Property(s => s.ClosingTime)
				.HasColumnName("closing_time")
				.HasColumnType("time without time zone");
		}
	}
}
