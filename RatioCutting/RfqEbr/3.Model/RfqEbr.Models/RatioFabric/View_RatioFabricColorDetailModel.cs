using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RfqEbr.Models.RatioFabric
{
    public class View_RatioFabricColorDetailModel
    {

        public string OrderNo { get; set; }
        public string MatrClass { get; set; }
        public string MatrCode { get; set; }
        public string MatrItemNo { get; set; }
        public string Style { get; set; }
        public string UsageSpec { get; set; }
        public string MatrColor { get; set; }

        public decimal mrpUCons { get; set; }   // แนะนำให้ใช้ decimal เพราะเป็นค่าตัวเลขการใช้ผ้า
        public string Unit { get; set; }
        public int PerGmt { get; set; }     // ต่อชิ้นงาน

        public int ItemConfirm { get; set; }
        public string ColorGrp { get; set; }
        public int GmtColorID { get; set; }
        public string GmtColor { get; set; }
        public string ColorWay { get; set; }

    }
}
