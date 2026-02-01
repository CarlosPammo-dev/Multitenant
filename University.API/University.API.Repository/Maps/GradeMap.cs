using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using University.API.Repository.Context;
using University.API.Repository.Entities;

namespace University.API.Repository.Maps
{
    public class GradeMap : IEntityTypeConfiguration<Grade>
    {
        public void Configure(EntityTypeBuilder<Grade> builder)
        {
            builder.ToTable("Grade", SqlContext.SCHEMA);

            builder.HasKey(p => p.Id);
            builder.Property(p => p.Id).ValueGeneratedOnAdd();

            builder.Property(p => p.Total).HasColumnType("decimal(3,2)");

            builder.Property(p => p.StudentId).IsRequired();
            builder.Property(p => p.SubjectId).IsRequired();


            builder.HasOne(p => p.Student).WithMany().HasForeignKey(p => p.StudentId);
            builder.HasOne(p => p.Subject).WithMany().HasForeignKey(p => p.SubjectId);
        }
    }
}
