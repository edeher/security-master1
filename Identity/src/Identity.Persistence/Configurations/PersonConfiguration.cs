using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Identity.Entities;

namespace Identity.Persistence.Configurations
{
    public class PersonConfiguration : IEntityTypeConfiguration<Person>
    {
        public void Configure(EntityTypeBuilder<Person> builder)
        {
            builder.Property(x => x.Email)
                .HasMaxLength(200)
                .IsUnicode(false);

            builder.Property(x => x.FullName)
                .HasMaxLength(200);

            builder.ToTable(nameof(Person));
        }
    }
}
