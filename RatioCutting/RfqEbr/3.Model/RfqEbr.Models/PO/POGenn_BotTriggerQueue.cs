using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RfqEbr.Models.PO
{
    public class POGenn_BotTriggerQueue
    {
        public int Id { get; set; }

        public string TriggerFileName { get; set; }

        public DateTime TriggerTime { get; set; }

        public string Status { get; set; }

        public string ResultMessage { get; set; }

        public string TriggerBy { get; set; }

        public DateTime? CompletedTime { get; set; } // Nullable เพราะอาจยังไม่เสร็จ
    }
}
