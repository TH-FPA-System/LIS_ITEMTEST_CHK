using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace LIS_ITEMTEST_CHK.Models
{

    public class wooo_model
    {
        public string id { get; set; }
        public string name { get; set; }
    }
    public class LISItemtest_MODEL
    {
        public LISItemtest_MODEL() { }

        public string ca_tested { get; set; }
        public string serial_tested { get; set; }
        public string ca_bom { get; set; }
        public int count_tested { get; set; }
        public int item_required { get; set; }
        public string task { get; set; }
        public string status { get; set; }
        public DateTime last_maint { get; set; }
        public DateTime serial_issue_date { get; set; }
        public string store_location { get; set; }
        public string workcell { get; set; }
        public string run_number { get; set; }
        public DateTime date_tested { get; set; }

    }


    public class LISItemtest_DetailMODEL
    {
        public LISItemtest_DetailMODEL() { }

        public string serial { get; set; }
        public string task { get; set; }
        public string component { get; set; }
        public string parent_component { get; set; }
        
        public string descr { get; set; }
        public string task_reference { get; set; }
        public string ecn_status { get; set; }
        public string ecn_start { get; set; }
        public DateTime eff_start { get; set; }
        public string ecn_close { get; set; }
        public DateTime eff_close { get; set; }
        public string part_issue { get; set; }
        public string lower_limit_value { get; set; }
        public string upper_limit_value { get; set; }
        public string task_status { get; set; }
        public DateTime date_tested { get; set; }

    }
    

    public class ListPartTest
    {
        public ListPartTest() { }
      
        public string PreLV { get; set; }
        public string part { get; set; }
        public string task { get; set; }
        public string component { get; set; }
        public string descript { get; set; }
        public string task_reference { get; set; }
        public DateTime? eff_start { get; set; }
        public DateTime? eff_close { get; set; }

        public string part_issue { get; set; }
        public string issue_active { get; set; }
        public string lower_limit { get; set; }
        public string upper_limit { get; set; }



    }

    public class ListPartTestLV2
    {
        public ListPartTestLV2() { }

        public string part { get; set; }
        public string task { get; set; }
        public string component_parent { get; set; }
        public string component { get; set; }
        public string descript { get; set; }
        public string task_reference { get; set; }
        public DateTime eff_start { get; set; }
        public DateTime eff_close { get; set; }
        public string part_issue { get; set; }
        public string issue_active {get; set;}
        public string lower_limit { get; set; }
        public string upper_limit { get; set; }



    }
    public class ListTaskLIS
    {
        public ListTaskLIS() { }

        public string task { get; set; }
        public string descript { get; set; }



    }

    public class SerialDespatch
    {
        public string Serial { get; set; }
        public string OrderNo { get; set; }
        public string OrderType { get; set; }
        public int? LineNo { get; set; }
        public string OrderCompany { get; set; }
        public int? SplitNo { get; set; }
        public string ManifestNo { get; set; }
        public string ManifestStatus { get; set; }
        public DateTime? ManifestDate { get; set; }
        public string ShipTo { get; set; }
        public string LastMaintLogon { get; set; }
        public DateTime? LastMaint { get; set; }
        // Additional fields as necessary
        public string Part { get; set; }
        public DateTime? ActionDate { get; set; }
        public string ActionUser { get; set; }
    }

    public class SalesOrderDetail
    {
        public string OrderNo { get; set; }
        public string OrderType { get; set; }
        public int? LineNo { get; set; }
        public string OrderCompany { get; set; }
        public int? SplitNo { get; set; }
        public string LineType { get; set; }
        public string Part { get; set; }
        public DateTime? DateReqd { get; set; }
        public int? QtyReqd { get; set; }
        public int? QtyInProgress { get; set; }
        public int? QtyRouted { get; set; }
        public string ShipTo { get; set; }
        public string ShipmentNo { get; set; }
        public int? SchPriority { get; set; }
        public string SchStatus { get; set; }
        public int? RoutePriority { get; set; }
        public string RouteStatus { get; set; }
        public string Serial { get; set; }
        public DateTime? LastMaint { get; set; }
        public string LastMaintLogon { get; set; }
        // Additional fields as necessary
        public DateTime? ActionDate { get; set; }
        public string ActionUser { get; set; }
    }


    public class PartTestBOM
    {
        public string Part { get; set; }
        public string ComponentPart { get; set; }
        public string PartIssue { get; set; }
        public string TestType { get; set; }
        public string AbortOnFail { get; set; }
        public int NumberRetries { get; set; }
        public string RecordResult { get; set; }
        public string VerificationType { get; set; }
        public string LogicalFunction { get; set; }
        public string TestTag { get; set; }
        public string TestTagValue { get; set; }
        public string TestTagValueType { get; set; }
        public string LowerLimitTag { get; set; }
        public double? LowerLimitValue { get; set; }
        public string UpperLimitTag { get; set; }
        public double? UpperLimitValue { get; set; }
        public string LimitValueType { get; set; }
        
    }

    public class SalesOrderRouteStatus
    {
        public int OrderNo { get; set; }
        public int LineNo { get; set; }
        public int SplitNo { get; set; }
        public string Part { get; set; }
        public DateTime DateReqd { get; set; }
        public int QtyReqd { get; set; }
        public int QtyRouted { get; set; }
        public int SodQtyRoute { get; set; }
        public string Serial { get; set; }
        public DateTime LastMaint { get; set; }
        public string LastMaintLogon { get; set; }
        public string Status { get; set; }
    }


    public class LISPackingError_MODEL
    {
        public string Part { get; set; }
        public string Serial { get; set; }

        public string Status { get; set; }
        public string Store_Location { get; set; }
        public string Task { get; set; }
        public string Last_Maint_Logon { get; set; }
        public string Computer { get; set; }
        public int Return_Code { get; set; }
        public string Description_Code { get; set; }
        public DateTime DateTested { get; set; }
    }


}