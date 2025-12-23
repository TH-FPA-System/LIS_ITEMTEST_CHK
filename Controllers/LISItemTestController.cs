using LIS_ITEMTEST_CHK.Business_logic;
using LIS_ITEMTEST_CHK.Models;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Web.Mvc;
using System.Web.UI.WebControls.WebParts;

namespace LISItemtestController.Controllers
{
    [RoutePrefix("ItemCheck")]
    public class LISItemtestController : Controller
    {
        private readonly BS_LISItemtest _service;

        public LISItemtestController()
        {
            _service = new BS_LISItemtest();
        }

        // ==========================
        //  SHARED helper
        // ==========================
        private void SetCommonViewBag(string part, string taskChk, string partNo)
        {
            ViewBag.CAPt = part;
            ViewBag.taskChkPT = taskChk;
            ViewBag.partNo = partNo;
        }

        // ==========================
        //  GETPTBYCATASK (default)
        // ==========================
        [HttpGet]
        [Route("")]
        public ActionResult GETPTBYCATASK()
        {


            List<ListPartTest> list;

          
                list = new List<ListPartTest>(); // empty table on default load

            return View("GETPTBYCATASK", list);
        }


        // ==========================
        //  GETPTBYCATASK (with parameters)
        // ==========================
        [HttpGet]
        [Route("GETPTBYCATASK")]
        public ActionResult GETPTBYCATASK(
      string Part, string taskChk, string PartNo, string usePreLVQuery)
        {
            List<ListPartTest> list;
            if (string.IsNullOrEmpty(Part) && string.IsNullOrEmpty(taskChk) && string.IsNullOrEmpty(PartNo) && string.IsNullOrEmpty(usePreLVQuery))
            {
         

                list = new List<ListPartTest>(); // empty table on default load

                return View("GETPTBYCATASK", list);
            }
            bool usePreLV = usePreLVQuery == "true";
            ViewBag.UsePreLVQuery = usePreLV;
            ViewBag.CAPt = Part;
            ViewBag.taskChkPT = taskChk;
            ViewBag.partNo = PartNo;

           

         
                list = _service.GetPartTestByCATask(Part, taskChk, PartNo, usePreLV);
         

            ViewBag.ItemsCount = list.Count;
            SetCommonViewBag(Part, taskChk, PartNo);
            ViewBag.Title = ViewBag.Selected = "CHECK PART-TEST";

            return View("GETPTBYCATASK", list);
        }


        // ==========================
        // GETPTBYCATASKBOM (View only)
        // ==========================
        [HttpGet]
        [Route("GETPTBYCATASKBOM")]
        public ActionResult GETPTBYCATASKBOM(string Part, string taskChk, string PartNo)
        {
            var list = _service.GetPartTestByCATaskBOM(Part, taskChk, PartNo);

            ViewBag.ItemsCount = list.Count;
            SetCommonViewBag(Part, taskChk, PartNo);

            ViewBag.Title = ViewBag.Selected = "CHECK PART-TEST-BOM";

            return View("GETPTBYCATASKBOM");
        }

        // ==========================
        // JSONPTBOM (Return JSON)
        // ==========================
        [HttpGet]
        [Route("JSONPTBOM")]
        public ActionResult JSONPTBOM(String Part, String taskChk, String PartNo, String issue_active)
        {
            if (issue_active == "Y")
                ViewBag.Ychecked = "checked";
            else
                ViewBag.Ychecked = "";

            var ModelListPart = _service.GetPartTestByCATaskBOM(Part, taskChk, PartNo);

            return Json(ModelListPart, JsonRequestBehavior.AllowGet);
        }

        // ==========================
        // TASK LIST
        // ==========================
        [HttpGet]
        [Route("GETTASKLIS")]
        public ActionResult GETTASKLIS()
        {
            var list = _service.GetTaskLIS();

            ViewBag.Title = ViewBag.Selected = "CHECK TASK LIS";
            return View("GETTASKLIS", list);
        }

        // ==========================
        // SN DESPATCH REMOVE
        // ==========================
        [HttpGet]
        [Route("SNDespatchRemove")]
        public ActionResult SNDESPATCHREMOVE(string Serial)
        {
            var model = new SerialDespatch();
            ViewBag.SerialDP = Serial;
            ViewBag.Title = "SNDespatchRemove";

            if (string.IsNullOrWhiteSpace(Serial))
                return View("SNDespatchRemove", model);

            if (!_service.GetSerialTrackStatus(Serial))
            {
                ViewBag.Error = $"Serial {Serial} Status is not 'P'. Please Check.";
                return View("SNDespatchRemove", model);
            }

            model = _service.GetSerialDespatchBySerial(Serial);
            if (model == null)
            {
                ViewBag.Error = $"{Serial} not found in SerialDespatch table.";
                return View("SNDespatchRemove", new SerialDespatch());
            }

            var orderDetail = _service.GetSalesOrderDetail(model.OrderNo, model.Part);
            if (orderDetail == null)
            {
                ViewBag.Error = "Order detail not found.";
                return View("SNDespatchRemove", model);
            }

            if (!_service.InsertSalesOrderDetailLog(orderDetail))
            {
                ViewBag.Error = "Insert to LISLog_sales_order_detail failed.";
                return View("SNDespatchRemove", model);
            }

            if (!_service.InsertSerialDespatchLog(model))
            {
                ViewBag.Error = "Insert to LISLog_serial_despatch failed.";
                return View("SNDespatchRemove", model);
            }

            if (!_service.DeleteSerialDespatchBySerial(Serial))
            {
                ViewBag.Error = "Failed to delete serial_despatch.";
                return View("SNDespatchRemove", model);
            }

            ViewBag.Message = "Deleted from serial_despatch";

            // Check PKC
            if (_service.GetSerialTrackPkcHave(model.OrderNo, model.Part, model.Serial))
            {
                ViewBag.Error = $"Have {model.Serial} in serial_track_pkc";
                return View("SNDespatchRemove", model);
            }

            int pkc = _service.GetSerialTrackPkc(model.OrderNo, model.Part, model.LineNo, model.SplitNo);

            if ((orderDetail.QtyRouted ?? 0) > pkc)
            {
                int newQty = (orderDetail.QtyRouted ?? 0) - 1;

                if (_service.UpdateSalesOrderQtyRouted(orderDetail.OrderNo, orderDetail.Part, model.LineNo, model.SplitNo, newQty))
                {
                    ViewBag.Message += "\n UpdateSalesOrderQtyRouted successfully.";

                    if (_service.UpdateSalesOrderPKQtyRouted(orderDetail.OrderNo, orderDetail.Part, model.LineNo, model.SplitNo, newQty))
                        ViewBag.Message += "\n UpdateSalesOrderPKQtyRouted successfully.";
                    else
                        ViewBag.Error = "Failed to UpdateSalesOrderPKQtyRouted.";
                }
                else
                {
                    ViewBag.Error = "Failed to UpdateSalesOrderQtyRouted.";
                    return View("SNDespatchRemove", model);
                }
            }

            ViewBag.Message += "\n Serial successfully moved to log.";
            return View("SNDespatchRemove", model);
        }

        // ==========================
        // Logs
        // ==========================
        [HttpGet]
        [Route("LogRemovedSND")]
        public ActionResult LogRemoveSND()
        {
            var list = _service.GetLogRemovedSND();
            ViewBag.Title = "LogRemoveSND";
            return View("LogRemovedSND", list);
        }

        [HttpGet]
        [Route("LogUpdatedSOD")]
        public ActionResult LogUpdatedSOD()
        {
            var list = _service.GetLogUpdatedSOD();
            ViewBag.Title = "LogUpdatedSOD";
            return View("LogUpdatedSOD", list);
        }

        // ==========================
        // ROUTE STATUS
        // ==========================
        [HttpGet]
        [Route("ChkRouted")]
        public ActionResult CHKQTYROUTEDANDROUTEPKC()
        {
            var list = _service.GetSalesOrderRouteStatus();
            ViewBag.Title = "ChkRouted";
            return View("ChkRouted", list);
        }

        // ==========================
        // PACK ERROR
        // ==========================
        [HttpGet]
        [Route("GETPackError")]
        public ActionResult GETPackError(string computer = "ALL", bool groupSerial = true, string returnCode = "ALL")
        {
            groupSerial = true; // forced

            var data = _service.GetPackingErrorData(computer, groupSerial, 30, returnCode);

            ViewBag.Computer = computer;
            ViewBag.GroupSN = true;
            ViewBag.ReturnCode = returnCode;

            return View("GETPackError", data);
        }

        [HttpGet]
        [Route("GetPackErrorJson")]
        public JsonResult GetPackErrorJson(string computer, bool groupSerial = true, string returnCode = "ALL")
        {
            groupSerial = true;

            var data = _service.GetPackingErrorData(computer, groupSerial, 30, returnCode);
            return Json(data, JsonRequestBehavior.AllowGet);
        }
    }
}
