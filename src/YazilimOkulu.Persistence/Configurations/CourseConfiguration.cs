using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using YazilimOkulu.Domain.Entities;

namespace YazilimOkulu.Persistence.Configurations;

public class CourseConfiguration : IEntityTypeConfiguration<Course>
{
    public void Configure(EntityTypeBuilder<Course> builder)
    {
        builder.Property(x => x.Title).IsRequired().HasMaxLength(200);
        builder.Property(x => x.Description).IsRequired().HasMaxLength(2000);
        builder.Property(x => x.UdemyUrl).HasMaxLength(500);
        builder.Property(x => x.MeetingUrl).HasMaxLength(500);
        
        builder.HasOne(x => x.Category)
               .WithMany(x => x.Courses)
               .HasForeignKey(x => x.CategoryId)
               .OnDelete(DeleteBehavior.Restrict);
    }
}
