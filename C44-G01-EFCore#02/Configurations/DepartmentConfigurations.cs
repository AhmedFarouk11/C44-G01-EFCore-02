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
    internal class DepartmentConfigurations : IEntityTypeConfiguration<Department>
    {
        public void Configure(EntityTypeBuilder<Department> d)
        {
            d.HasKey(d => d.Id);
            d.Property(d => d.Id).UseIdentityColumn(10, 10);
            d.Property(d => d.Name)
                .HasMaxLength(50)
                .HasDefaultValue("Hr");

            d.HasOne(dep => dep.Manger)          
             .WithMany()                          
             .HasForeignKey(dep => dep.Ins_id)  
             .OnDelete(DeleteBehavior.NoAction);
        }
    }
}
