using CurrencyMonitorService.Domain.Models;
using CurrencyMonitorService.Infrastructure.Data.Constants;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CurrencyMonitorService.Infrastructure.Data.Configurations
{
	public class RequestConfiguration : IEntityTypeConfiguration<Request>
	{
		public void Configure(EntityTypeBuilder<Request> builder)
		{
			_ = builder ?? throw new ArgumentNullException(nameof(builder));

			builder.ToTable(TableConstants.request, SchemaConstants.Currencies)
				.HasKey(r => r.Id);

			builder.Property(r => r.Id)
				.HasColumnName("id");

			builder.Property(r => r.RequestTime)
				.HasColumnName("request_time")
				.HasColumnType("timestamp with time zone")
				.IsRequired();
		}
	}
}
