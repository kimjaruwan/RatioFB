
using RfqEbr.Models.PO;
using RfqEbr.Models.Table;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RfqEbr.Data.POConfig
{
    public class AuthUserConfig : EntityTypeConfiguration<AuthUser>
    {
        public AuthUserConfig()
        {
            ToTable("YMT_Users");
            HasKey(e => e.UserId);
            // Properties
            Property(e => e.Username);
            Property(e => e.PasswordHash);
            Property(e => e.FullName);
            Property(e => e.Email);
            Property(e => e.IsActive);             
        }
    }
}
