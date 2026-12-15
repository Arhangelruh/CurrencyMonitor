using CurrencyMonitorService.Domain.Models;
using CurrencyMonitorService.Infrastructure.Data.Constants;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CurrencyMonitorService.Infrastructure.Data.Configurations
{
	public class CurrencyConfiguration: IEntityTypeConfiguration<Currency>
	{
		public void Configure(EntityTypeBuilder<Currency> builder)
		{
			_ = builder ?? throw new ArgumentNullException(nameof(builder));

			builder.ToTable(TableConstants.currency, SchemaConstants.Currencies)
			   .HasKey(c => c.Id);

			builder.Property(c => c.Id)
				.HasColumnName("id");

			builder.Property(c => c.CurrencyName)
				.HasColumnName("currency_name")
				.HasMaxLength(3)
				.IsRequired();
		}
	}
}
