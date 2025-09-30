using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RfqEbr.Data.POConfig;
using RfqEbr.Models.Table;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity;


namespace RfqEbr.Data
{

    public class DynamicDbContext : DbContext
    {
        public DynamicDbContext(string connectionString)
            : base(connectionString)
        {
        }

        public DbSet<AuthUser> AuthUsers { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            // ถ้าใช้ Fluent API
            modelBuilder.Entity<AuthUser>().HasKey(u => u.UserId);

            // หรือถ้าใช้ Config แบบแยก
            modelBuilder.Configurations.Add(new AuthUserConfig());

            base.OnModelCreating(modelBuilder);
        }
    }

}
