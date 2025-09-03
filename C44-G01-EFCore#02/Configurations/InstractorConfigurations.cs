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
    public class InstractorConfigurations : IEntityTypeConfiguration<Instractor>
    {
        public void Configure(EntityTypeBuilder<Instractor> I)
        {
            I.HasKey(i => i.Id);
            I.HasOne(i => i.Department)
                .WithMany(d => d.instractors)
                .HasForeignKey(i => i.Dept_id)
                  .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
