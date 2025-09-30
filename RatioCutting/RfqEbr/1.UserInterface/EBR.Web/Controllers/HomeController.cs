 using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;
using DocumentFormat.OpenXml.EMMA;
using DocumentFormat.OpenXml.Office2016.Drawing.ChartDrawing;
using DocumentFormat.OpenXml.Spreadsheet;
using EBR.Web.Helpers;
using EBR.Web.Models;
using EBR.Web.Services;
using EISAuthorize.Common.Dto;
using iTextSharp.text;
using iTextSharp.text.pdf;
using Microsoft.Ajax.Utilities;
using Newtonsoft.Json;
using Ninject.Planning.Targets;
using NPOI.HSSF.UserModel;
using NPOI.SS.UserModel;
using OfficeOpenXml;
using OfficeOpenXml.FormulaParsing.Excel.Functions.DateTime;
using OfficeOpenXml.FormulaParsing.Excel.Functions.RefAndLookup;
using OfficeOpenXml.FormulaParsing.LexicalAnalysis;
using OfficeOpenXml.Style;
using Org.BouncyCastle.Asn1.X509;
using RfqEbr.Data;
using RfqEbr.Data.Configuration;
using RfqEbr.Data.Contracts;
using RfqEbr.Data.Core;
using RfqEbr.Models;
using RfqEbr.Models.PO;
using RfqEbr.Models.RatioFabric;
using RfqEbr.Models.Table;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.Common.CommandTrees.ExpressionBuilder;
using System.Data.Entity;
using System.Data.Entity.Infrastructure;
using System.Data.SqlClient;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.IO.Ports;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Mail;
using System.Net.Mime;
using System.Runtime.InteropServices;
using System.Runtime.Remoting.Messaging;
using System.Security.Policy;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Transactions;
using System.Web;
using System.Web.Hosting;
using System.Web.Http;
using System.Web.Http.Results;
using System.Web.Mvc;
using System.Web.Security;
using System.Web.UI.WebControls;
using System.Windows.Controls;
using System.Xml.Schema;
using zTools;
using zTools.Extensions;
using static iTextSharp.text.pdf.AcroFields;
using static RfqEbr.Data.Context;
using Context = RfqEbr.Data.Context;
using HttpGetAttribute = System.Web.Mvc.HttpGetAttribute;
using HttpPostAttribute = System.Web.Mvc.HttpPostAttribute;
 

namespace EBR.Web.Controllers
{
    public class HomeController : Controller
    {
        private readonly IUnitOfWork _uow;
        public HomeController(IUnitOfWork uow)
        {
            _uow = uow;
        }
        public ActionResult Index()
        {
            return RedirectToAction("Login", "Home");
        }
        public ActionResult Login()
        {
            return View();
        }
        public ActionResult LogOff()
        {
            Session.Clear();
            Session.Abandon();
            return RedirectToAction("Login", "Home");
        }
        public ActionResult GetEmployee(int EmployeeNo)
        {
            var getEmpDetail = _uow.YMTGUsers.GetAll().Where(x => x.Id == EmployeeNo).FirstOrDefault();
            return new JsonNetResult(getEmpDetail);
        }

        public ActionResult checkUser(string Emp_EmpNo, string Emp_Pass)
        {
            var connStr = ConfigurationManager.ConnectionStrings["MyDb"].ConnectionString;

            using (var conn = new SqlConnection(connStr))
            {
                conn.Open();

                var sql = @"SELECT   * 
                    FROM YMT_Users 
                    WHERE Username = @Username AND PasswordHash = @PasswordHash";

                using (var cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@Username", Emp_EmpNo);
                    cmd.Parameters.AddWithValue("@PasswordHash", Emp_Pass);

                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            var userId = Convert.ToInt32(reader["UserId"]);
                            var username = reader["Username"].ToString();

                            Session["EmpNo"] = userId;
                            Session["UserName"] = username;
                            return new JsonNetResult(new
                            {
                                Success = true,
                                UserId = userId,
                                Username = username
                            });
                        }
                        else
                        {
                            return new JsonNetResult(new
                            {
                                Success = false,
                                Message = "Invalid Username or Password"
                            });
                        }
                    }
                }
            }
        }



        public ActionResult MyProfile(int EmpNo)
        {
            int empSession = Convert.ToInt32(Session["EmpNo"]);
            if (empSession != EmpNo)
            {
                return RedirectToAction("Login", "Home");
            }
            var CheckRole = _uow.YMTGUsers.GetAll().Where(t => t.Id == EmpNo).FirstOrDefault();
            if (EmpNo == 0)
            {
                return RedirectToAction("Login", "Home");
            }
            else
            {
                if (CheckRole.Status == "0" || CheckRole.Status == "2" || CheckRole.Status == "33")
                {
                    return View(EmpNo);
                }
                else
                {
                    return RedirectToAction("Home", "Home", new { EmpNo = EmpNo });
                }
            }
        }

        [HttpPost]
        public ActionResult CheckLogin(string user, string pass)
        {
            if (user == "userdemo" && pass == "1234")
            {

                Session["EmpNo"] = user; // เก็บ Session
                return Json(new { success = true });
            }

            return Json(new { success = false });
        }


        public ActionResult Main()
        {
            if (Session["EmpNo"] == null)
            {
                return RedirectToAction("Login", "Home"); // หรือเปลี่ยน Controller ที่คุณใช้หน้า Login
            }

            ViewBag.UserName = Session["EmpNo"]; // ส่งชื่อผู้ใช้ไป View ได้
            return View();
        }


        public ActionResult DaoPro()
        {
            return View();
        }
        public ActionResult POApp()
        {
            return View();
        }

        public ActionResult POMain(int EmpNo)
        {

            GetFullUsername(EmpNo);

            return View(EmpNo);
        }
    


        public ActionResult GetFullUsername(int EmpNo)
        {
            var connStr = ConfigurationManager.ConnectionStrings["MyDb"].ConnectionString;

            using (var conn = new SqlConnection(connStr))
            {
                conn.Open();

                var sql = @"SELECT   * 
                    FROM YMT_Users 
                    WHERE UserId = @UserId";

                using (var cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@UserId", EmpNo);

                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            var userId = Convert.ToInt32(reader["UserId"]);
                            var username = reader["Username"].ToString();

                            Session["EmpNo"] = userId;
                            Session["UserName"] = username;


                            ViewBag.UserName = Session["UserName"];
                            return new JsonNetResult(new
                            {
                                Success = true,
                                UserId = userId,
                                Username = username
                            });
                        }
                        else
                        {
                            return new JsonNetResult(new
                            {
                                Success = false,
                                Message = "Invalid Username or Password"
                            });
                        }
                    }
                }
            }
        }
        public ActionResult QueSewingDataCloneNew()
        {
            var datas = _uow.SewingApps.GetAll()
                .Where(z => z.Status == 1)
                .OrderBy(z => z.Line)
                .ThenBy(z => z.SewStart)
                .ThenBy(z => z.OrderNo)
                .Take(100)
                .ToList();
            return new JsonNetResult(datas);
        }
        public ActionResult GetPlanningRequest()
        {
            var dataList = _uow.PlanningRequestModels.GetAll()
                .ToList();
            return new JsonNetResult(dataList);
        }

        //แก้ไข PO FB+ACC
        public ActionResult GetMatrPlanningNo(List<string> supp, string planningNo)
        {
            var supplierList = supp ?? new List<string>();
            var result = _uow.MatrInPlanningNoModels.GetAll()
                .Where(m => m.PlanningNo == planningNo && supplierList.Contains(m.SupplierCode))
                       .OrderBy(z => z.SupplierCode)
        .ThenBy(z => z.MatrClass)
        .ThenBy(z => z.MatrCode)
        .ThenBy(z => z.Color)
        .ThenBy(z => z.GroupSize)
        .ThenBy(z => z.SizeSortId)
        .ToList();



            //.OrderBy(z => z.SupplierCode)
            //.ToList();
            return new JsonNetResult(result);
        }
        //StkYPT = 0
        //FreeQty = 0
        //PoQty เอาจำนวน PurQty มาใส่
        //RatioFB -> ถ้า MatrClass = FB เอาจำนวน ReqQty มาใส่
        public ActionResult GetDataRatio()
        {
            var dataList = _uow.VPOGenn_Ratios.GetAll()
                 .OrderByDescending(z => z.RatioQty)
                 .ThenBy(z => z.PlanningNo)
                 .ThenBy(z => z.OrderNo)
                 .ThenBy(z => z.MatrCode).ThenBy(z => z.Color)
                .ToList();
            return new JsonNetResult(dataList);
        }
        public ActionResult GetOrderPlanningNo(string planningNo)
        {
            var dataList = _uow.OrderInPlanningNoModels.GetAll()
                 .Where(m => m.PlanningNo == planningNo)
                 .OrderBy(z => z.OrderNo)
                .ToList();
            return new JsonNetResult(dataList);
        }



        public ActionResult GetSuppForGenPO(string planningNo)
        {
            // ดึงข้อมูลจาก SuppInPlanning
            var rawList = _uow.SuppInPlanningModels.GetAll()
                .Where(m => m.Factory == "YPT" && m.PlanningNo == planningNo)
                .ToList();
            // ดึงข้อมูลสำหรับตรวจสอบ Confirm supplier
            var checkCfmSuppList = _uow.View_GenPO_CheckCfmSameSuppModels.GetAll()
                .Where(x => x.PlanningNo == planningNo)
                .Select(x => new
                {
                    x.PlanningNo,
                    x.Supplier,
                    x.CfmSameSupplier
                })
                .Distinct() // ป้องกันซ้ำหลายแถวของ Supplier เดียวกัน
                .ToList();
            // รวมข้อมูลและสร้างผลลัพธ์
            var result = rawList
                .OrderBy(x => x.Supplier)
                .Select(x =>
                {
                    // หา Supplier เดียวกันใน checkCfmSuppList
                    var match = checkCfmSuppList.FirstOrDefault(c =>
                        c.PlanningNo == x.PlanningNo && c.Supplier == x.Supplier);
                    return new View_SuppInPlanningModel
                    {
                        Id = x.Id,
                        Supplier = x.Supplier,
                        SupplierName = x.SupplierName,
                        Contact = x.Contact,
                        Currency = x.Currency,
                        Season = x.Season,
                        PlanningNo = x.PlanningNo,
                        Factory = x.Factory,
                        Country = x.Country,
                        ETDDate = DateTime.Now,
                        ETADate = DateTime.Now,
                        FinalETADate = DateTime.Now,
                        ExFacDate = DateTime.Now,
                        ETAYptDate = DateTime.Now,
                        PaymentTerm = x.PaymentTerm,
                        CreditDay = x.CreditDay,
                        WarehouseIN = x.WarehouseIN,
                        TypePO = x.TypePO,
                        TypeImport = x.TypeImport,
                        PaymentDetail = x.PaymentDetail,
                        PriceTerm = x.PriceTerm,
                        CheckSupp = match?.CfmSameSupplier ?? false
                    };
                })
                .Where(x => x.CheckSupp == true)
                .ToList();
            return new JsonNetResult(result);
        }

        [HttpPost]
        public ActionResult SavePOWithDetailsLog()
        {
            Request.InputStream.Position = 0;
            string json = new StreamReader(Request.InputStream).ReadToEnd();
            var models = JsonConvert.DeserializeObject<List<POGenn_SaveLogModel>>(json);

            if (models == null || !models.Any())
            {
                return Json(new { success = false, message = "ไม่พบข้อมูล PO" });
            }

            try
            {
                string year = DateTime.Now.ToString("yy");
                string prefixYear = $"PO-{year}-";

                string latestPONo = _uow.POGenn_Header_logModels
                    .GetAll()
                    .Where(x => x.PONo.StartsWith(prefixYear))
                    .OrderByDescending(x => x.PONo)
                    .Select(x => x.PONo)
                    .FirstOrDefault();

                int lastNumber = 0;
                if (!string.IsNullOrEmpty(latestPONo))
                {
                    var parts = latestPONo.Split('-');
                    if (parts.Length == 3)
                        int.TryParse(parts[2], out lastNumber);
                }

                List<string> generatedPOs = new List<string>();
                var PlanningNo = models[0].Header.PlanningNo;
                var disSuppCodes = models.Select(m => m.Header.SuppCode?.Trim()).Distinct().ToList();
                string yearPrefix = DateTime.Now.ToString("yy");
                int itemNo = 1;


                var userCreate = "";

                foreach (var model in models)
                {
                    var header = model.Header;
                    userCreate = models[0].Header.CreateBy;

                    var today = DateTime.Now.Date;
                    var etdList = new List<DateTime>();
                    var etaList = new List<DateTime>();
                    var finalEtaList = new List<DateTime>();

                    var planningData = _uow.PlanningRequestModels.GetAll()
                        .Where(p => p.PlanningNo == header.PlanningNo)
                        .Select(p => new { p.PlanningDate, p.Season })
                        .FirstOrDefault();

                    foreach (var matrgroup in model.Details)
                    {
                        string matrClass = matrgroup.MatrClass?.ToUpper() ?? "";
                        string qtyUnit = matrgroup.QtyUnit?.ToUpper() ?? "";
                        var cutDate = header.ETDDate ?? today;
                        var sewDate = header.FinalETADate ?? today;

                        DateTime etdDate, etaDate, finalEtaDate;

                        if ((matrClass == "FB" && qtyUnit != "PCS") || (matrClass == "PR" && qtyUnit != "PCS") || matrClass == "FA")
                        {
                            DateTime finalEtaBase = DateTime.Now;

                            if (planningData != null)
                            {
                                var season = planningData.Season?.Trim() ?? "";
                                var planningDate = planningData.PlanningDate;

                                var leadTimeRecord = _uow.View_GenPO_SuppLeadTime_DisplayModels.GetAll()
                                    .Where(x =>
                                         x.CompanyCode == "YPT" &&
                                         x.MatrClass == matrgroup.MatrClass &&
                                         x.MatrCode == matrgroup.MatrCode &&
                                         x.Season == season
                                        )
                                    .OrderByDescending(x => x.LT_FabricDays)
                                    .FirstOrDefault();

                                if (leadTimeRecord != null && leadTimeRecord.LT_FabricDays.HasValue)
                                {
                                    int leadTimeFB = leadTimeRecord.LT_FabricDays.Value;
                                    int transitDays = leadTimeRecord.TransitDays ?? 0;
                                    int clearanceDays = leadTimeRecord.ClearanceDays ?? 0;
                                    int ratio = leadTimeRecord.RatioDays ?? 0;

                                    etdDate = planningDate.AddDays(leadTimeFB);

                                    if (!string.IsNullOrEmpty(leadTimeRecord.ETDDay))
                                    {
                                        if (Enum.TryParse<DayOfWeek>(leadTimeRecord.ETDDay.Trim(), true, out DayOfWeek etdTargetDay))
                                        {
                                            etdDate = GetNextTargetDay(etdDate, etdTargetDay);
                                        }
                                    }

                                    etaDate = etdDate.AddDays(transitDays);
                                    finalEtaDate = etdDate.AddDays(transitDays + clearanceDays + ratio);

                                    if (finalEtaDate.DayOfWeek == DayOfWeek.Sunday)
                                    {
                                        finalEtaDate = finalEtaDate.AddDays(1);
                                    }
                                }
                                else
                                {
                                    etdDate = finalEtaBase.AddDays(-5);
                                    etaDate = etdDate;
                                    finalEtaDate = etdDate;
                                }
                            }
                            else
                            {
                                etdDate = finalEtaBase.AddDays(-5);
                                etaDate = etdDate;
                                finalEtaDate = etdDate;
                            }
                        }
                        else if (matrClass == "HF" || matrClass == "IL" || matrClass == "ET")
                        {
                            etdDate = cutDate;
                            etaDate = cutDate;
                            finalEtaDate = cutDate;
                        }
                        else if (matrClass == "OP" || matrClass == "CT")
                        {
                            //etdDate = sewDate.AddDays(3);
                            //etaDate = sewDate.AddDays(3);
                            //finalEtaDate = sewDate.AddDays(3);

                            //ไม่นับวันอาทิตย์ 
                            etdDate = AddDaysExcludeSunday(sewDate, 3);
                            etaDate = AddDaysExcludeSunday(sewDate, 3);
                            finalEtaDate = AddDaysExcludeSunday(sewDate, 3);


                        }
                        else
                        {
                            etdDate = sewDate.AddDays(-6);
                            etaDate = sewDate.AddDays(-6);
                            finalEtaDate = sewDate.AddDays(-6);
                        }

                        // ✅ เก็บลง list
                        etdList.Add(etdDate);
                        etaList.Add(etaDate);
                        finalEtaList.Add(finalEtaDate);
                    }

                    // ✅ ใช้ค่าน้อยที่สุดของแต่ละประเภท
                    header.PODate = today;
                    header.ETDDate = etdList.Min();
                    header.ETADate = etaList.Min();
                    header.FinalETADate = finalEtaList.Min();
                    header.DateCFYPT = today;
                    header.ExFacDate = null;
                    header.ETAYptDate = null;
                    header.ShipBy = "";
                    header.CreateDate = DateTime.Now;
                    header.CreateBy = userCreate;
                    header.StatusGenn = true;
                    header.PurchaseType = "";

                    lastNumber++;
                    string generatedPONo = $"PO-{yearPrefix}-{lastNumber:D5}";
                    header.PONo = generatedPONo;
                    generatedPOs.Add(generatedPONo);

                    int seqNo = 1;
                    foreach (var matrgroup in model.Details)
                    {
                        var detail = new POGenn_Detail_logModel
                        {
                            PONo = generatedPONo,
                            ItemNo = itemNo++,
                            SeqNo = seqNo++,
                            MatrClass = matrgroup.MatrClass ?? "",
                            MatrCode = matrgroup.MatrCode ?? "",
                            Color = matrgroup.Color ?? "",
                            Size = matrgroup.Size ?? "",
                            Unit = matrgroup.QtyUnit ?? "",
                            HasSize = !string.IsNullOrWhiteSpace(matrgroup.Size),
                            MasterPrice = matrgroup.MasterPrice ?? 0,
                            Price = matrgroup.MasterPrice ?? 0,
                            Qty = matrgroup.PurQty ?? 0,
                            ItemAmount = (matrgroup.PurQty ?? 0) * (matrgroup.MasterPrice ?? 0),
                            Description = matrgroup.Description ?? "",
                            Specification = matrgroup.Specification ?? ""
                        };
                        _uow.POGenn_Detail_logModels.Add(detail);
                    }

                    _uow.POGenn_Header_logModels.Add(header);
                }


                _uow.Commit();

                //ExportPurchaseOrderExcel(PlanningNo, disSuppCodes);

                //var triggerResult = TriggerNow();

                //if (triggerResult is ContentResult contentResult && contentResult.Content.Contains("❌"))
                //{
                //    return Json(new
                //    {
                //        success = false,
                //        message = "เกิดข้อผิดพลาดในการสร้าง Trigger: " + contentResult.Content
                //    });
                //}

                return Json(new
                {
                    success = true,
                    message = "✅ บันทึก PO ทั้งหมดเรียบร้อย",
                    generatedPOs = generatedPOs
                });
            }
            catch (DbUpdateException ex)
            {
                var inner = ex.InnerException?.InnerException?.Message;
                return Json(new
                {
                    success = false,
                    message = inner ?? ex.Message
                });
            }
        }

        [HttpPost]
        public ActionResult SavePOWithDetails(List<POGenn_SaveModel> models)
        {
            if (models == null || !models.Any())
                return Json(new { success = false, message = "ไม่มีข้อมูลสำหรับบันทึก" });

            try
            {
                // เก็บรหัส PO ล่าสุดที่ดึงจากฐานข้อมูล 1 ครั้งเท่านั้น
                string year = DateTime.Now.ToString("yy");
                string prefixYear = "PO-" + year + "-";

                string latestPONo = _uow.POGenn_HeaderModels
                    .GetAll()
                    .Where(x => x.PONo.StartsWith(prefixYear))
                    .OrderByDescending(x => x.PONo)
                    .Select(x => x.PONo)
                    .FirstOrDefault();

                int lastNumber = 0;
                if (!string.IsNullOrEmpty(latestPONo))
                {
                    var parts = latestPONo.Split('-'); // PO-25-0034
                    if (parts.Length == 3)
                        int.TryParse(parts[2], out lastNumber);
                }

                // ✅ เก็บ PO ทั้งหมดที่สร้าง
                List<string> generatedPOs = new List<string>();


                string yearPrefix = DateTime.Now.ToString("yy");

                foreach (var model in models)
                {
                    var header = model.Header;

                    // ✅ ใช้ตัวแปร lastNumber แล้ว +1
                    lastNumber++;
                    string generatedPONo = $"PO-{yearPrefix}-{lastNumber:D5}";
                    header.PONo = generatedPONo;
                    generatedPOs.Add(generatedPONo);


                    //YPTPODepartment


                    // ✅ วันที่ระบบกำหนด
                    var today = DateTime.Now.Date;
                    header.PODate = today;
                    header.ETDDate = null;
                    header.ETADate = null;
                    header.ExFacDate = null;
                    header.ETAYptDate = null;
                    header.FinalETADate = null;

                    header.DateCFYPT = today;

                    header.ShipBy = "";
                    header.CreateDate = DateTime.Now;
                    //header.ETDDate = today.AddDays(7);
                    //header.ETADate = header.ETDDate?.AddDays(14);
                    //header.ExFacDate = today.AddDays(5);
                    //header.ETAYptDate = header.ETADate?.AddDays(2);
                    //header.FinalETADate = header.ETADate?.AddDays(3);


                    //FinalETADate ถอยจาก shipDate

                    // ✅ ข้อมูลระบบ
                    //header.GennCreateDate = DateTime.Now;
                    header.CreateBy = "SYSTEM";
                    header.StatusGenn = true;

                    header.PurchaseType = "";
                    //header.Cancel = 0;

                    var detailList = model.Details ?? new List<POGenn_DetailModel>();
                    decimal totalAmount = 0;

                    // ✅ Group วัตถุดิบเพื่อ Gen ItemNo / SeqNo
                    var grouped = detailList
                        .GroupBy(d => new { d.MatrClass, d.MatrCode })
                        .ToList();

                    int itemNo = 1;
                    foreach (var group in grouped)
                    {
                        int seqNo = 1;
                        foreach (var detail in group)
                        {
                            detail.PONo = generatedPONo;
                            detail.ItemNo = itemNo;
                            detail.SeqNo = seqNo++;

                            detail.ETDDate = null;
                            detail.ETADate = null;
                            detail.EXFacDate = null;
                            detail.ETAYptDate = null;
                            detail.FinalETADate = null;

                            detail.POComplete = 0;
                            detail.Price = 0;
                            //detail.Price = detail.Price == 0 ? detail.MasterPrice : detail.Price;
                            //detail.ItemAmount = (detail.Qty ?? 0) * (detail.Price ?? 0);
                            //totalAmount += detail.ItemAmount ?? 0;
                            //detail.MasterPrice = 0;

                            detail.MatrClass = detail.MatrClass ?? "";
                            detail.MatrCode = detail.MatrCode ?? "";
                            //detail.MatrClass = detail.MatrClass ?? "";
                            //detail.MatrCode = detail.MatrCode ?? "";
                            detail.Color = detail.Color ?? "";
                            detail.Size = detail.Size ?? "";
                            detail.SuppColor = detail.SuppColor ?? "";
                            detail.Unit = detail.QtyUnit ?? "";
                            detail.HasSize = string.IsNullOrWhiteSpace(detail.Size) ? false : true;
                            detail.MasterPrice = detail.MasterPrice ?? 0;
                            detail.Price = detail.Price ?? detail.MasterPrice;
                            detail.Qty = (double)(detail.PurQty ?? 0);
                            detail.ItemAmount = (detail.Qty ?? 0) * (detail.MasterPrice ?? 0);

                            detail.Description = detail.Description ?? "";
                            detail.Specification = detail.Specification ?? "";

                            _uow.POGenn_DetailModels.Add(detail);
                        }

                        itemNo++;
                    }

                    header.Amount = totalAmount;
                    _uow.POGenn_HeaderModels.Add(header);
                }

                _uow.Commit();
                //return Json(new { success = true, message = "✅ บันทึก PO ทั้งหมดเรียบร้อย" });



                return Json(new
                {
                    success = true,
                    message = "✅ บันทึก PO ทั้งหมดเรียบร้อย",
                    generatedPOs = generatedPOs
                });
            }
            catch (DbUpdateException ex)
            {
                var inner = ex.InnerException?.InnerException?.Message;

                return Json(new
                {
                    success = false,
                    message = inner ?? ex.Message
                });
            }
        }
        private string GeneratePONumber()
        {
            // 2 หลักสุดท้ายของปีปัจจุบัน
            string yearPrefix = (DateTime.Now.Year % 100).ToString("D2");
            string prefix = "PO-" + yearPrefix + "-"; // <-- เตรียม string ธรรมดา

            var lastPO = _uow.POGenn_HeaderModels
                .GetAll()
                .Where(p => p.PONo.StartsWith(prefix))  // ✅ ใช้ตัวแปร prefix แทน string format
                .OrderByDescending(p => p.PONo)
                .Select(p => p.PONo)
                .FirstOrDefault();

            int nextNumber = 1;

            if (!string.IsNullOrEmpty(lastPO))
            {
                var parts = lastPO.Split('-'); // ex: PO-25-0003
                if (parts.Length == 3 && int.TryParse(parts[2], out int lastNumber))
                {
                    nextNumber = lastNumber + 1;
                }
            }

            string runNo = nextNumber.ToString("D5");
            string poNumber = $"PO-{yearPrefix}-{runNo}";


            return poNumber;

        }
        [HttpGet]
        public ActionResult GetPOLogList()
        {
            var logs = _uow.POGenn_Header_logModels.GetAll()
                .OrderByDescending(x => x.CreateDate)
                .Select(x => new
                {
                    x.PONo,
                    x.SuppCode,
                    x.PlanningNo,
                    x.PODate,
                    x.CreateBy,
                    x.StatusGenn,
                    x.CreateDate,
                    x.CancelPO,
                    x.CancelPOBy,
                    x.CancelPODate
                })
                .ToList();

            //return Json(logs, JsonRequestBehavior.AllowGet);
            return new JsonNetResult(logs);

        }
        [HttpPost]
        public ActionResult GetMissingSupplierByPlanningNo(string planningNo)
        {
            if (string.IsNullOrEmpty(planningNo))
                return Json(new { success = false, message = "Invalid PlanningNo" });

            var list = _uow.View_GenPO_NonSuppModels.GetAll()
                .Where(x => x.PlanningNo == planningNo)
                .Select(x => new
                {
                    x.PlanningNo,
                    x.OrderNo,
                    x.Shipdate,
                    x.Shipdest,
                    x.MatrClass,
                    x.MatrCode
                })
                .OrderBy(x => x.OrderNo)
                .ToList();

            return new JsonNetResult(list);
        }
        [HttpPost]
        public ActionResult GetMatrByOrder(string planningNo, string orderNo)
        {
            if (string.IsNullOrEmpty(planningNo))
                return Json(new { success = false, message = "Invalid PlanningNo" });

            if (string.IsNullOrEmpty(orderNo))
                return Json(new { success = false, message = "Invalid OrderNo" });

            var matr = _uow.View_GenPO_MartListMRPStatusModels.GetAll()
                .Where(x => x.PlanningNo == planningNo && x.OrderNo == orderNo)
                .Select(x => new
                {
                    x.PlanningNo,
                    x.OrderNo,
                    x.MatrClass,
                    x.MatrCode,
                    x.MatrConfirm,
                    x.Cover,
                    x.CoverBy,
                    x.Supplier,
                    x.SupplierName
                })
                .OrderBy(x => x.OrderNo)
                .ToList();

            return new JsonNetResult(matr);
        }
        [HttpPost]
        public JsonResult InsertMaterial(PoGenn_Ratio model)
        {
            try
            {
                var getdata = _uow.PoGenn_Ratios.GetAll().Where(z => z.OrderNo == model.OrderNo && z.MatrCode == model.MatrCode &&
                z.Color == model.Color
                ).FirstOrDefault();


                if (getdata == null)
                {

                    model.CreateDate = DateTime.Now;
                    model.IsActive = true;
                    model.CreateBy = "DaoOnly";

                    _uow.PoGenn_Ratios.Add(model);
                    _uow.Commit();
                }
                else
                {

                    _uow.PoGenn_Ratios.Delete(getdata.Id);
                    _uow.Commit();

                    model.CreateDate = DateTime.Now;
                    model.IsActive = true;
                    model.CreateBy = "DaoOnly";

                    _uow.PoGenn_Ratios.Add(model);
                    _uow.Commit();
                }



                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }
        public ActionResult TriggerNow()
        {
            string fileName = "genpo_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".trigger";
            string triggerBasePath = ConfigurationManager.AppSettings["TriggerPath"];
            string triggerPath = Path.Combine(triggerBasePath, fileName);
            try
            {
                System.IO.File.WriteAllText(triggerPath, "Triggered by WebApp at " + DateTime.Now);
                var triggerLog = new POGenn_BotTriggerQueue();
                triggerLog.TriggerFileName = fileName;
                triggerLog.TriggerTime = DateTime.Now;
                triggerLog.Status = "Waiting";
                triggerLog.TriggerBy = User.Identity.Name ?? "WebUser";
                _uow.POGenn_BotTriggerQueues.Add(triggerLog);
                _uow.Commit();

                return Content("✅ Trigger created: " + fileName);
            }
            catch (Exception ex)
            {
                return Content("❌ Error: " + ex.Message);
            }
        }
        public ActionResult ExportPurchaseOrderExcel(string planningNo, string suppCodes)
        {

            //แก้ไข 18082025

            //       var data = _uow.POGenn_TemplatePOs.GetAll().ToList()
            //.Where(z => z.PlanningNo == planningNo && SuppCode.Contains(z.SuppCode))
            //.OrderBy(z => z.PlanningNo)
            //.ThenBy(z => z.Prefix)
            //.ThenBy(z => z.SuppCode)
            //.ThenBy(z => z.MatrClass)
            //.ThenBy(z => z.MatrCode)
            //.ThenBy(z => z.ColorDetail)
            //.ThenBy(z => z.YPTSizeCode)
            //.ThenBy(z => z.OrderAlc)
            //.ToList();

            //แก้ไข 18082025


            if (string.IsNullOrWhiteSpace(planningNo) || string.IsNullOrWhiteSpace(suppCodes))
            {
                return new HttpStatusCodeResult(400, "Missing planningNo or suppCodes");
            }

            // แปลงจาก string → List<string>
            var SuppCodeList = suppCodes
                .Split(',')
                .Select(s => s.Trim())
                .Where(s => !string.IsNullOrEmpty(s))
                .ToList();

           

            // ดึงข้อมูลและกรองตาม SuppCodeList
            var data = _uow.POGenn_TemplatePOs.GetAll()
                .ToList() // ให้ EF ดึงมาก่อน เพื่อให้ใช้ .Contains() ได้
                .Where(z => z.PlanningNo == planningNo &&
                            z.SuppCode != null &&
                            SuppCodeList.Contains(z.SuppCode))
                .OrderBy(z => z.PlanningNo)
                .ThenBy(z => z.Prefix)
                .ThenBy(z => z.SuppCode)
                .ThenBy(z => z.MatrClass)
                .ThenBy(z => z.MatrCode)
                .ThenBy(z => z.ColorDetail)
                .ThenBy(z => z.YPTSizeCode)
                .ThenBy(z => z.OrderAlc)
                .ToList();


            //0125070037




            //    .ThenBy(z => z.GroupSize)
            //.ThenBy(z => z.SizeSortId)

            //.ThenBy(z => z.StyleAlc)

            //แก้ไข 18082025

            //string templatePath = Server.MapPath(ConfigurationManager.AppSettings["TemplatePath"]);
            //string exportPath = ConfigurationManager.AppSettings["ExportPath"];
            //string exportFileName = ConfigurationManager.AppSettings["ExportFileName"];
            //string fullExportPath = Path.Combine(exportPath, exportFileName);


            //แก้ไข 18082025

            // ตรวจสอบไฟล์ซ้ำ → ย้ายไป /PurchaseOrder/ พร้อม timestamp
            //if (System.IO.File.Exists(fullExportPath))
            //{
            //    string backupFolder = Path.Combine(exportPath, "PurchaseOrder");
            //    if (!Directory.Exists(backupFolder))
            //        Directory.CreateDirectory(backupFolder);
            //    string timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
            //    string backupFile = Path.Combine(backupFolder,
            //        Path.GetFileNameWithoutExtension(exportFileName) + "_" + timestamp + ".xlsx");
            //    System.IO.File.Move(fullExportPath, backupFile);
            //}



            string templatePath = Server.MapPath(ConfigurationManager.AppSettings["TemplatePath"]);
            //string exportFileName = "PO_" + planningNo + "_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".xlsx";

            string datePart = DateTime.Now.ToString("yyyyMMdd", System.Globalization.CultureInfo.InvariantCulture);     // เช่น 20250819
            string timePart = DateTime.Now.ToString("HHmmss", System.Globalization.CultureInfo.InvariantCulture);       // เช่น 123045

            string exportFileName = "PO_"+planningNo+"_"+datePart+"_"+timePart+".xls";




            using (var package = new ExcelPackage(new FileInfo(templatePath)))
            {
                var sheet = package.Workbook.Worksheets["Purchase Order"];
                int currentRow = 4;

                var groupedData = data
                .GroupBy(x => new { x.PONo, x.SuppCode });





                foreach (var group in groupedData)
                {
                    // ✅ ย้ายการกำหนด ItemNo มาไว้ที่นี่ เพื่อให้รันใหม่ในแต่ละ PO
                    int seq = 1;
                    var itemNoPerGroup = group
                        .GroupBy(x => new { x.MatrClass, x.MatrCode });



                    foreach (var subGroup in itemNoPerGroup)
                    {
                        string itemNo = seq.ToString("D3");
                        foreach (var item in subGroup)
                        {
                            item.ItemNo = itemNo;
                        }
                        seq++;
                    }

                    // ✅ เริ่ม Export ใน PO นี้
                    bool hasPrintedFirstItem001 = false;

                    foreach (var item in group)

                    {
                        if (item.ItemNo == "001" && !hasPrintedFirstItem001)
                        {
                            sheet.Cells[currentRow, 1].Value = item.PONo;
                            sheet.Cells[currentRow, 2].Value = item.Prefix;
                            sheet.Cells[currentRow, 3].Value = item.SuppCode;
                            sheet.Cells[currentRow, 4].Value = item.SupplierName;
                            sheet.Cells[currentRow, 5].Value = item.IssDate?.ToString("dd/MM/yyyy");
                            sheet.Cells[currentRow, 6].Value = item.Season;
                            sheet.Cells[currentRow, 7].Value = item.Currency;
                            sheet.Cells[currentRow, 8].Value = item.PaymentTerm;
                            sheet.Cells[currentRow, 9].Value = item.PriceTerm;
                            sheet.Cells[currentRow, 10].Value = item.ExtTerm1;
                            sheet.Cells[currentRow, 11].Value = item.ExtTerm2;
                            sheet.Cells[currentRow, 12].Value = item.ExtTerm3;
                            sheet.Cells[currentRow, 13].Value = item.ExtTerm4;
                            sheet.Cells[currentRow, 14].Value = item.ExtTerm5;
                            sheet.Cells[currentRow, 15].Value = item.ExtTerm6;
                            sheet.Cells[currentRow, 16].Value = item.ExtTerm7;
                            sheet.Cells[currentRow, 17].Value = item.ExtTerm8;
                            sheet.Cells[currentRow, 18].Value = item.ExtTerm9;
                            sheet.Cells[currentRow, 19].Value = item.ExtTerm10;
                            sheet.Cells[currentRow, 20].Value = item.VATRate;
                            sheet.Cells[currentRow, 21].Value = item.PriceIncVAT;
                            sheet.Cells[currentRow, 22].Value = item.SysOwner;
                            sheet.Cells[currentRow, 23].Value = item.ShipBy;
                            sheet.Cells[currentRow, 24].Value = item.ETDDate?.ToString("dd/MM/yyyy");
                            sheet.Cells[currentRow, 25].Value = item.ETADate?.ToString("dd/MM/yyyy");
                            sheet.Cells[currentRow, 26].Value = item.ShipTo;
                            sheet.Cells[currentRow, 27].Value = item.ShipToName;
                            sheet.Cells[currentRow, 28].Value = item.FinalTo;
                            sheet.Cells[currentRow, 29].Value = item.FinalToName;
                            sheet.Cells[currentRow, 30].Value = item.EtaFinal?.ToString("yyyy-MM-dd");
                            hasPrintedFirstItem001 = true;
                        }
                        else
                        {
                            for (int col = 1; col <= 30; col++)
                                sheet.Cells[currentRow, col].Value = "";
                        }

                        // ✅ แสดงคอลัมน์สินค้า และ Allocation ทุกแถว
                        sheet.Cells[currentRow, 31].Value = item.MatrClass;
                        sheet.Cells[currentRow, 32].Value = item.MatrCode;
                        sheet.Cells[currentRow, 33].Value = item.ItemNo;
                        sheet.Cells[currentRow, 34].Value = item.Description;
                        sheet.Cells[currentRow, 35].Value = item.Specification;
                        sheet.Cells[currentRow, 36].Value = item.Article;
                        sheet.Cells[currentRow, 37].Value = item.ExtendedPOTerm1;
                        sheet.Cells[currentRow, 38].Value = item.ExtendedPOTerm2;
                        sheet.Cells[currentRow, 39].Value = item.ExtendedPOTerm3;
                        sheet.Cells[currentRow, 40].Value = item.ExtendedPOTerm4;
                        sheet.Cells[currentRow, 41].Value = item.ExtendedPOTerm5;
                        sheet.Cells[currentRow, 42].Value = item.ExtendedPOTerm6;
                        sheet.Cells[currentRow, 43].Value = item.ExtendedPOTerm7;
                        sheet.Cells[currentRow, 44].Value = item.ExtendedPOTerm8;
                        sheet.Cells[currentRow, 45].Value = item.ExtendedPOTerm9;
                        sheet.Cells[currentRow, 46].Value = item.ExtendedPOTerm10;

                        sheet.Cells[currentRow, 47].Value = item.ColorDetail;
                        sheet.Cells[currentRow, 48].Value = item.SuppColorDetail;
                        sheet.Cells[currentRow, 49].Value = item.SizeDetail;
                        sheet.Cells[currentRow, 50].Value = item.QtyDetail;
                        sheet.Cells[currentRow, 51].Value = item.PriceDetail;
                        sheet.Cells[currentRow, 52].Value = item.ColorAlc;
                        sheet.Cells[currentRow, 53].Value = item.SizxAlc;
                        sheet.Cells[currentRow, 54].Value = item.OrderAlc;
                        sheet.Cells[currentRow, 55].Value = item.StyleAlc;
                        sheet.Cells[currentRow, 56].Value = item.QtyAlc;
                        sheet.Cells[currentRow, 57].Value = item.PriceAlc;

                        currentRow++;
                    }
                }

                //แก้ไข 18082025
                // package.SaveAs(new FileInfo(fullExportPath));


                // ✅ ส่งเป็นไฟล์ให้ดาวน์โหลด
                var stream = new MemoryStream();
                package.SaveAs(stream);
                stream.Position = 0;

                //return File(stream,
                //    "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                //    exportFileName);
                return File(stream,
                     "application/vnd.ms-excel", // ใช้ MIME ของ .xls
                        exportFileName); // แม้จะยังเป็น xlsx ภายใน

            }


            //แก้ไข 18082025
            //return Json(new { status = "success", message = "Exported and saved to network." }, JsonRequestBehavior.AllowGet);
        }

        public ActionResult ExportStockManagementExcel(string planningNo, List<String> SuppCode)
        {
            var dataAlcQty = _uow.MatrInPlanningNoModels.GetAll()
                .Where(z => z.PlanningNo == planningNo && SuppCode.Contains(z.SupplierCode) && z.PoQty == 0 && z.PONo == "")
                .ToList();



            // ใช้ IQueryable filter ด้วยเงื่อนไขที่แปลงได้ง่าย
            var data = _uow.POGenn_TemplateJobLots.GetAll().Where(z => z.OrderNo != "").ToList();

            // Template + Path
            string templatePath = Server.MapPath("~/App_Data/Template stock opening.xlsx");
            string exportPath = @"\\192.168.9.40\d$\";
            string exportFileName = "Template stock opening.xls";
            string fullExportPath = Path.Combine(exportPath, exportFileName);

            // ตรวจสอบไฟล์ซ้ำ → ย้ายไป /PurchaseOrder/ พร้อม timestamp
            if (System.IO.File.Exists(fullExportPath))
            {
                string backupFolder = Path.Combine(exportPath, "StockManagement");
                if (!Directory.Exists(backupFolder))
                    Directory.CreateDirectory(backupFolder);

                string timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
                string backupFile = Path.Combine(backupFolder,
                    Path.GetFileNameWithoutExtension(exportFileName) + "_" + timestamp + ".xlsx");

                System.IO.File.Move(fullExportPath, backupFile);
            }

            // สร้างไฟล์ Excel
            using (var package = new ExcelPackage(new FileInfo(templatePath)))
            {
                var sheet = package.Workbook.Worksheets["Inventory Document(Inventory)"];
                // var sheet = package.Workbook.Worksheets[0]; // ดึงแผ่นงานแรก
                int startRow = 4;

                foreach (var item in data)
                {
                    sheet.Cells[startRow, 1].Value = item.LotNo;
                    sheet.Cells[startRow, 2].Value = item.Warehouse;
                    sheet.Cells[startRow, 3].Value = DateTime.Now;
                    sheet.Cells[startRow, 3].Style.Numberformat.Format = "yyyy-mm-dd";
                    sheet.Cells[startRow, 4].Value = item.LotRef;
                    sheet.Cells[startRow, 5].Value = item.MatrClass;
                    sheet.Cells[startRow, 6].Value = item.MatrCode;
                    sheet.Cells[startRow, 7].Value = item.LotRemark;
                    sheet.Cells[startRow, 8].Value = item.Supp;
                    sheet.Cells[startRow, 9].Value = item.BinNumber;
                    sheet.Cells[startRow, 10].Value = item.QtyUnit;
                    sheet.Cells[startRow, 11].Value = item.SysOwner;
                    sheet.Cells[startRow, 12].Value = item.Color;
                    sheet.Cells[startRow, 13].Value = item.Sizx;
                    sheet.Cells[startRow, 14].Value = item.SuppColor;
                    sheet.Cells[startRow, 15].Value = item.Qty;
                    sheet.Cells[startRow, 16].Value = item.Amt;
                    sheet.Cells[startRow, 17].Value = item.OrderNo;
                    sheet.Cells[startRow, 18].Value = item.Style;
                    sheet.Cells[startRow, 19].Value = item.AlcColor;
                    sheet.Cells[startRow, 20].Value = item.AlcSize;
                    sheet.Cells[startRow, 21].Value = item.AlcQty;

                    startRow++;
                }
                package.SaveAs(new FileInfo(fullExportPath));
            }
            return Json(new { status = "success", message = "Exported and saved to network." }, JsonRequestBehavior.AllowGet);
        }

        // 22072025
        public ActionResult MasterLeadTime(int EmpNo)
        {
            GetFullUsername(EmpNo);
            return View(EmpNo);
        }
        public ActionResult GetMasterLeadTimeCountry()
        {
            var countryList = _uow.POGenn_CountryLeadTimeModels.GetAll()
                .Where(d => d.CompanyCode == "YPT" && d.IsActive == true)
                .OrderBy(c => c.CountryName)
                .ToList();
            return new JsonNetResult(countryList);
        }

        [HttpPost]
        public ActionResult UpdateTransitDays(string CountryCode, int TransitDays, string ETDDay, string UpdateBy, string CompanyCode)
        {
            try
            {
                var record = _uow.POGenn_CountryLeadTimeModels.GetAll().FirstOrDefault(c => c.CountryCode == CountryCode && c.CompanyCode == CompanyCode);
                if (record == null)
                {
                    return Json(new { success = false, message = "Country not found." });
                }
                record.TransitDays = TransitDays;
                record.ETDDay = ETDDay;
                record.LastUpdate = DateTime.Now;
                record.UpdateBy = UpdateBy;
                _uow.POGenn_CountryLeadTimeModels.Update(record);
                _uow.Commit();
                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpPost]
        public ActionResult GetSupplierLeadTimeList(string CompanyCode)
        {
            var dataList = _uow.View_GenPO_SuppLeadTime_DisplayModels.GetAll().Where(x => x.CompanyCode == CompanyCode).ToList();
            return new JsonNetResult(dataList);
        }
        public ActionResult GetSupplierLeadTimeFillter()
        {
            var dataList = _uow.View_GenPO_ForSuppLeadTimeModels.GetAll()
                  .OrderBy(x => x.SupplierCode)
                    .ThenBy(x => x.MatrClass)
                    .ThenBy(x => x.MatrCode)
                .ToList();
            return new JsonNetResult(dataList);
        }

        [HttpPost]
        public ActionResult SaveSupplierLeadTime(POGenn_Master_SupplierLeadTimeFBModel model, string user, string company)
        {
            try
            {
                // ✅ ตรวจสอบว่ามีข้อมูลซ้ำหรือไม่
                var isDuplicate = _uow.POGenn_Master_SupplierLeadTimeFBModels.GetAll()
                    .Any(x =>
                        x.SupplierCode == model.SupplierCode &&
                        x.CountryCode == model.CountryCode &&
                        x.MatrClass == model.MatrClass &&
                        x.MatrCode == model.MatrCode &&
                        x.Season == model.Season &&
                        x.CompanyCode == company &&
                        x.IsActive == true
                    );

                if (isDuplicate)
                {
                    return Json(new
                    {
                        success = false,
                        message = "มีข้อมูล Lead Time นี้อยู่แล้วในระบบ"
                    });
                }

                // ✅ เพิ่มข้อมูลใหม่
                model.CreateDate = DateTime.Now;
                model.LastUpdate = DateTime.Now;
                model.CreateBy = user;
                model.CompanyCode = company;
                model.IsActive = true;

                _uow.POGenn_Master_SupplierLeadTimeFBModels.Add(model);
                _uow.Commit();

                return new JsonNetResult(new { success = true });
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    success = false,
                    message = ex.InnerException?.Message ?? ex.Message
                });
            }
        }

        [HttpPost]
        public ActionResult UpdateSupplierLeadTime(POGenn_Master_SupplierLeadTimeFBModel model, string user, string company)
        {
            try
            {
                var existing = _uow.POGenn_Master_SupplierLeadTimeFBModels.GetAll()
                    .FirstOrDefault(x =>
                        x.SupplierCode == model.SupplierCode &&
                        x.MatrClass == model.MatrClass &&
                        x.MatrCode == model.MatrCode &&
                        x.Season == model.Season &&
                        x.CompanyCode == company
                    );

                if (existing == null)
                {
                    return Json(new { success = false, message = "ไม่พบข้อมูลเดิมสำหรับอัปเดต" });
                }
                existing.LT_FabricDays = model.LT_FabricDays;
                existing.LastUpdate = DateTime.Now;
                existing.UpdateBy = user;
                // ✅ ส่ง object ที่ถูกอัปเดตเข้า .Update()
                _uow.POGenn_Master_SupplierLeadTimeFBModels.Update(existing);
                _uow.Commit();

                return new JsonNetResult(new { success = true });
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    success = false,
                    message = ex.InnerException?.Message ?? ex.Message
                });
            }
        }



        public ActionResult GetShowPur(
             string planningNo,
             string supplierCode,
             string matrClass,
             string matrCode,
             string color,
             string size)
        {
            var dataList = _uow.View_GenPO_MatrByOrderInPlanningModels.GetAll()
                .Where(x =>
                    (string.IsNullOrEmpty(planningNo) || x.PlanningNo == planningNo) &&
                    (string.IsNullOrEmpty(supplierCode) || x.SupplierCode == supplierCode) &&
                    (string.IsNullOrEmpty(matrClass) || x.MatrClass == matrClass) &&
                    (string.IsNullOrEmpty(matrCode) || x.MatrCode == matrCode) &&
                    (string.IsNullOrEmpty(color) || x.Color == color) &&
                    (string.IsNullOrEmpty(size) || x.Size == size)
                )
                .Select(x => new
                {
                    x.PlanningNo,
                    x.OrderNo,
                    x.SupplierCode,
                    x.MatrClass,
                    x.MatrCode,
                    x.Color,
                    x.Size,
                    x.ReqQty,
                    x.QtyUnit
                })
                .ToList();

            return new JsonNetResult(dataList);
        }


        public ActionResult GetShowLot(
            string matrClass,
             string matrCode,
            string color,
                string sizx)
        {
            var dataList = _uow.View_INet_SumStockFreeQtyModels
                .GetAll()
                .Where(x =>
                    (string.IsNullOrEmpty(matrClass) || x.MatrClass == matrClass) &&
                    (string.IsNullOrEmpty(matrCode) || x.MatrCode == matrCode) &&
                    (string.IsNullOrEmpty(color) || x.Color == color) &&
                    (string.IsNullOrEmpty(sizx) || x.Sizx == sizx) &&
                    (x.StkFreeQty != 0)
                )

                .ToList();

            return new JsonNetResult(dataList);
        }


        //BOT
        public ActionResult Retry(int id)
        {

            var item = _uow.POGenn_BotTriggerQueues.GetAll().FirstOrDefault(q => q.Id == id && q.Status == "Failed");
            if (item != null)
            {
                string retryFile = @"\\192.168.4.19\AutoBotTrigger\" + item.TriggerFileName;
                System.IO.File.WriteAllText(retryFile, "Retry at " + DateTime.Now);
                item.Status = "Waiting";
                item.TriggerTime = DateTime.Now;
                _uow.POGenn_BotTriggerQueues.Update(item);
            }


            return RedirectToAction("Dashboard");
        }

        // Cal day

        public static DateTime GetNextTargetDay(DateTime date, DayOfWeek targetDay)
        {
            if (date.DayOfWeek == targetDay)
            {
                return date;
            }

            int daysToAdd = ((int)targetDay - (int)date.DayOfWeek + 7) % 7;
            return date.AddDays(daysToAdd);
        }


        // ไม่่นับวันอาทิตย์

        public static DateTime AddDaysExcludeSunday(DateTime startDate, int daysToAdd)
        {
            DateTime result = startDate;
            int added = 0;

            while (added < daysToAdd)
            {
                result = result.AddDays(1);

                // ถ้าไม่ใช่วันอาทิตย์ ค่อยนับ
                if (result.DayOfWeek != DayOfWeek.Sunday)
                {
                    added++;
                }
            }

            return result;
        }


        //RatioFabric


        //RatioDocument

        public ActionResult RatioMain(int EmpNo)
        {

            GetFullUsername(EmpNo);

            return View(EmpNo);
        }



        public ActionResult RatioDocument(int EmpNo)
        {

            GetFullUsername(EmpNo);

            return View(EmpNo);
        }



        public ActionResult GetRatioFabricData(string orderNo)
        {
       

            var colorDetail = _uow.View_RatioFabricColorDetailModels.GetAll()
                    .Where(x => x.OrderNo == orderNo)
                    .GroupBy(x => new { x.ColorWay, x.MatrColor, x.GmtColorID, x.GmtColor })
                    .Select(g => new
                    {
                        OrderNo = g.FirstOrDefault().OrderNo,
                        ColorWay = g.Key.ColorWay,
                        Part = g.Key.MatrColor,
                        GmtColorID = g.Key.GmtColorID,
                        GmtColor = g.Key.GmtColor
                    })
                    .ToList();

            var qtyDetail = _uow.View_RatioFabricQtyDetailModels.GetAll()
                .Where(x => x.OrderNo == orderNo)
                .OrderBy(x => x.ColorID).ThenBy(x => x.SizeID)
                .Select(x => new
                {
                    x.ColorID,
                    x.SizeID,
                    x.Sizx,
                    x.GarmentColor,
                    x.Qty,
                    x.ColorCode
                })
                .ToList();

            var result = new
            {
                ColorDetail = colorDetail,
                QtyDetail = qtyDetail
            };

            return new JsonNetResult(result);

        }




        public ActionResult GetRatioFabricPlan(string orderNo)
        {
            // ===== Step 1: ดึงข้อมูลจาก DB =====
            var colorDetail = _uow.View_RatioFabricColorDetailModels.GetAll()
                .Where(x => x.OrderNo == orderNo)
                .ToList() // *DbExpression error
                .GroupBy(x => new { x.ColorWay, x.MatrColor, x.GmtColorID, x.GmtColor })
                .Select(g => new
                {
                    OrderNo = g.FirstOrDefault()?.OrderNo,
                    Style = g.FirstOrDefault()?.Style,
                    MatrCode = g.FirstOrDefault()?.MatrCode,
                    ColorWay = g.Key.ColorWay,
                    Part = g.Key.MatrColor,
                    GmtColorID = g.Key.GmtColorID,
                    GmtColor = g.Key.GmtColor
                })
                .ToList();

            var qtyDetail = _uow.View_RatioFabricQtyDetailModels.GetAll()
                .Where(x => x.OrderNo == orderNo)
                .ToList() // *DbExpression error
                .OrderBy(x => x.ColorID).ThenBy(x => x.SizeID)
                .Select(x => new
                {
                    x.ColorID,
                    x.SizeID,
                    x.Sizx,
                    x.GarmentColor,
                    x.Qty,
                    x.ColorCode
                })
                .ToList();

            // ===== Step 2: สร้าง Plan ต่อ ColorWay =====
            var colorWithPlan = colorDetail.Select(c =>
            {
                var sizes = qtyDetail
                    .Where(q => q.ColorID == c.GmtColorID && q.GarmentColor == c.GmtColor)
                    .Select(q => new SizeQty
                    {
                        Size = q.Sizx,
                        Qty = q.Qty,
                        ColorCode = q.ColorCode   
                    })
                    .ToList();

                var plan = RatioPlanner.BuildPlan(sizes, 4); // Plan-->GenRow

                return new
                {
                    c.OrderNo,
                    c.Style,
                    c.MatrCode,
                    c.ColorWay,
                    c.Part,
                    c.GmtColorID,
                    c.GmtColor,
                    Sizes = sizes,
                    Plan = plan,
                    TotalQty = sizes.Sum(s => s.Qty),
                    ColorCode = sizes.FirstOrDefault()?.ColorCode
                };
            })
            .ToList();

            return new JsonNetResult(colorWithPlan);
        }

        public ActionResult GetPlanningInfoCombo()
        {
            var planningNoCombo = _uow.View_RatioFabricHeaderInfoModels.GetAll()
                .Where(d => d.Factory == "YPT")
                .Select(d => new
                {
                    d.PlanningNo
                })
                .Distinct()   // ถ้าไม่อยากให้มีค่าซ้ำ
                .OrderBy(d => d.PlanningNo) // จัดเรียง
                .ToList();

            return new JsonNetResult(planningNoCombo);
        }

        public ActionResult GetOrderNoInfoCombo(string planningNo)
        {
            var OrderNoCombo = _uow.View_RatioFabricHeaderInfoModels.GetAll()
                 .Where(d => d.Factory == "YPT" && d.PlanningNo == planningNo)
                .Select(d => new
                {
                    d.PlanningNo,
                    d.OrderNo,
                    d.Style,
                    d.sOrderSeason
                })
                .Distinct()   
                .OrderBy(d => d.OrderNo) 
                .ToList();
            return new JsonNetResult(OrderNoCombo);
        }

        public ActionResult GetSeasonInfoCombo(string season)
        {
            var OrderNoCombo = _uow.View_RatioFabricHeaderInfoModels.GetAll()
                 .Where(d => d.Factory == "YPT" && d.sOrderSeason == season)
                .Select(d => new
                {
                    d.OrderNo,
                    d.sOrderSeason
                })
                .OrderBy(d => d.OrderNo)
                .ToList();
            return new JsonNetResult(OrderNoCombo);
        }

        public ActionResult GetHeaderInfo(string OrderNo)
        {
            //var OrderNoCombo = _uow.View_RatioFabricHeaderInfoModels.GetAll()
            //     .Where(d => d.Factory == "YPT" && d.OrderNo == OrderNo)
            //    .Select(d => new
            //    {
            //        d.PlanningNo,
            //        d.OrderNo,
            //        d.sOrderSeason,
            //        d.Style,
            //        d.Division,
            //        d.sCustomer,
            //        d.OrderQty

            //    })
            //    .OrderBy(d => d.OrderNo)
            //    .ToList();

            var result = _uow.View_RatioFabricHeaderInfoModels.GetAll()
        .Where(d => d.Factory == "YPT")
        .Select(d => new {
            d.PlanningNo,
            d.OrderNo,
            d.sOrderSeason,
            d.Style,
            d.Division,
            d.sCustomer,
            d.OrderQty
        })
        .OrderBy(d => d.OrderNo)
        .ToList();

            return new JsonNetResult(result);
            
        }

    }
}