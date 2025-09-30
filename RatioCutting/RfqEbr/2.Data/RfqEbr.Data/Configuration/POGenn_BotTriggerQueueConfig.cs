using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RfqEbr.Models.PO;
using static iTextSharp.text.pdf.events.IndexEvents;

namespace RfqEbr.Data.Configuration
{
    public class POGenn_BotTriggerQueueConfig : EntityTypeConfiguration<POGenn_BotTriggerQueue>
    {

        public POGenn_BotTriggerQueueConfig()
        {
            ToTable("BotTriggerQueue");

            HasKey(e => e.Id);

            Property(e => e.TriggerFileName);
            Property(e => e.Status);
            Property(e => e.ResultMessage);
            Property(e => e.TriggerBy);
        }
    }
}
