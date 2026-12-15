using CurrencyMonitorService.Domain.Models;
using CurrencyMonitorService.Infrastructure.Data.Constants;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CurrencyMonitorService.Infrastructure.Data.Configurations
{
	public class NonStandartAvailabilityDaysConfiguration : IEntityTypeConfiguration<NonStandartAvailabilityDay>
	{
		public void Configure(EntityTypeBuilder<NonStandartAvailabilityDay> builder)
		{
			_ = builder ?? throw new ArgumentNullException(nameof(builder));

			builder.ToTable(TableConstants.non_standart_availability_day, SchemaConstants.Departments)
			   .HasKey(s => s.Id);

			builder.Property(s => s.Id)
				.HasColumnName("id");

			builder.Property(s => s.NonStandartAvailabilityId)
				.HasColumnName("nonstandart_availability_id");

			builder.HasOne(s => s.NonStandartAvailability)
			.WithMany(s => s.NonStandartAvailabilityDays)
			.HasForeignKey(s => s.NonStandartAvailabilityId)
			.OnDelete(DeleteBehavior.Cascade);

			builder.Property(s => s.DayCode)
				.HasColumnName("day_code")
				.HasMaxLength(2)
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
