using System.Data.Entity;
using System.Data.Entity.ModelConfiguration.Conventions;

namespace RfqEbr.Data.Core
{
    public class ContextCore : DbContext
    {
        //public static string ConnectionString = "MyDb";
        public static string ConnectionString = "MyDbYPT";
        static ContextCore()
        {
            Database.SetInitializer<Context>(null);
        }
        public ContextCore()
            : base(nameOrConnectionString: ConnectionString)
        {
            Configuration.AutoDetectChangesEnabled = false;
        }
        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            modelBuilder.Conventions.Remove<PluralizingTableNameConvention>();
        }
    }
}