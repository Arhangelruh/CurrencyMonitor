using CurrencyMonitorService.Domain.Models;
using CurrencyMonitorService.Infrastructure.Data.Constants;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CurrencyMonitorService.Infrastructure.Data.Configurations
{
	public class CurrencyHistoryConfiguration : IEntityTypeConfiguration<CurrencyHistory>
	{		
		public void Configure(EntityTypeBuilder<CurrencyHistory> builder)
		{
			_ = builder ?? throw new ArgumentNullException(nameof(builder));

			builder.ToTable(TableConstants.currency_history, SchemaConstants.Currencies).HasKey(c => c.Id);

			builder.Property(c => c.Id)
				.HasColumnName("id");

			builder.Property(c => c.DepartmentId)
				.HasColumnName("department_id")
				.IsRequired();

			builder.Property(c=>c.CurrencyId)
				.HasColumnName("currency_id")
				.IsRequired();

			builder.Property(c => c.RequestId)
				.HasColumnName("request_id")
				.IsRequired();

			builder.HasOne(c => c.Currency)
				.WithMany(h => h.CurrenciesHistory)
				.HasForeignKey(c => c.CurrencyId)
				.OnDelete(DeleteBehavior.Restrict);

			builder.HasOne(d => d.Department)
				.WithMany(h => h.CurrenciesHistory)
				.HasForeignKey(d => d.DepartmentId)
				.OnDelete(DeleteBehavior.Restrict);

			builder.HasOne(d => d.Department)
				.WithMany(h => h.CurrenciesHistory)
				.HasForeignKey(d => d.DepartmentId)
				.OnDelete(DeleteBehavior.Restrict);

			builder.HasOne(r => r.Request)
				.WithMany(h => h.CurrenciesHistory)
				.HasForeignKey(r => r.RequestId)
				.OnDelete(DeleteBehavior.Restrict);
		}
	}
}
