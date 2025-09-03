using C44_G01_EFCore_02.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;

namespace C44_G01_EFCore_02.Configurations
{
    public class CourseConfigurations : IEntityTypeConfiguration<Course>
    {
        public void Configure(EntityTypeBuilder<Course> e)
        {
            e.HasKey(c => c.Id);
            e.HasOne(c => c.Topic)
                .WithMany(t => t.courses)
                .HasForeignKey(c => c.Top_ID)
                  .OnDelete(DeleteBehavior.NoAction);
        }
    }
}
