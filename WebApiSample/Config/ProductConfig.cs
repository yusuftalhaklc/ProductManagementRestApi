using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WebApiSample.Models;

namespace WebApiSample.Config
{
    public class ProductConfig : IEntityTypeConfiguration<Product>
    {
        public void Configure(EntityTypeBuilder<Product> builder)
        {
            builder.HasKey(c => c.Id);

            builder.Property(c => c.CreatedDate)
                .HasDefaultValueSql("GETUTCDATE()");

            builder.HasQueryFilter(c => c.DeletedDate == null);

            builder.Property(p => p.Name)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(p => p.Description)
                .IsRequired(false);

            builder.Property(p => p.Price)
                .HasPrecision(18, 2);

            builder.Property(p => p.RowVersion)
                .IsRowVersion();
        }
    }
}
