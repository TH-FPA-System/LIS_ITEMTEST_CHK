using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

using LIS_ITEMTEST_CHK.Utility;
using LIS_ITEMTEST_CHK.Models;
using System.Data.SqlClient;
using System.Data;
using System.Web.UI.HtmlControls;
using System.Web.WebPages;
using System.Web.UI.WebControls;
using System.IO;
using System.ComponentModel;
using System.Reflection;
using System.Threading.Tasks;
using System.Web.UI.WebControls.WebParts;
using System.Web.Services.Description;
using System.Text.RegularExpressions;
using Microsoft.Ajax.Utilities;



namespace LIS_ITEMTEST_CHK.Business_logic
{
    public class BS_LISItemtest
    {
        private Database database;

        public BS_LISItemtest()
        {
            database = new Database(Database.Source.REDBOW, Database.Catalog.Thailis);
        }

        public List<LISItemtest_MODEL> GetLISFuncItemsDiff(DateTime StartDate, DateTime EndDate, String taskChk)
        {


            DataTable tmpTable = new DataTable();
            List<LISItemtest_MODEL> result = new List<LISItemtest_MODEL>();
            //  List<SqlParameter> queryParms = new List<SqlParameter>();
            string queryStr;



            queryStr = "WITH dat1 " +
       "AS (SELECT ps.part " +
        "   FROM   part_structure ps " +
                  "INNER JOIN part_structure ps2 " +
                          "ON ps.component = ps2.part " +
           "WHERE  ps.part IN(SELECT part " +
                             "FROM   task_result " +
                             "WHERE  task = '" + taskChk + "' " +
                                    "AND date_tested >= CAST('" + StartDate + "' AS DATETIME) " +
                                    "AND date_tested <= CAST('" + EndDate + "' AS DATETIME) " +
                                    "AND task_status = 'P' " +
                             "GROUP  BY part) " +
                  "AND ps.task = '" + taskChk + "' " +
                  "AND ps.ecn_close = '0' " +
                  "AND ps2.ecn_close = '0' " +
           "GROUP  BY ps.part, " +
                     "ps2.component), " +
       "dat2 " +
       "AS (SELECT dat1.part        AS CA, " +
                  "Count(dat1.part) AS ItemsTest " +
           "FROM   dat1 " +
           "GROUP  BY dat1.part), " +
       "dat3 " +
       "AS (SELECT serial, " +
                  "part " +
           "FROM   test_result " +
           "WHERE  task = '" + taskChk + "' " +
          //"AND date_tested >= CAST('01-06-2024' AS DATETIME) " +
          //"AND date_tested <= CAST('15-06-2024' AS DATETIME) " +
          "AND date_tested >= CAST('" + StartDate + "' AS DATETIME) " +
          "AND date_tested <= CAST('" + EndDate + "' AS DATETIME) " +
                  "AND test_status = 'P' " +
           "GROUP  BY test_part, " +
                     "serial, " +
                     "part), " +
       "dat4 " +
       "AS (SELECT dt3.serial       AS sn, " +
                  "Count(dt3.serial)AS countSn, " +
                  "dt3.part         AS CA2 " +
           "FROM   dat3 dt3 " +
           "GROUP  BY dt3.serial, " +
                     "dt3.part), " +
       "dat5 " +
       "AS (SELECT sn        AS SERIAL_TESTED, " +
                  "ca2       AS CA_TESTED, " +
                  "ca        AS CA_BOM, " +
                  "countsn   AS COUNT_TESTED, " +
                  "itemstest AS ITEM_REQUIRED " +
           "FROM   dat4 " +
                  "INNER JOIN dat2 dt2 " +
                          "ON dt2.ca = ca2 " +
           "WHERE  countsn <> itemstest) " +
  "SELECT top 9000 dt5.*, " +
         "srt.task, " +
         "srt.status, " +
         "CAST(srt.last_maint AS DATETIME) as last_maint, " +
         "CAST(srt.serial_issue_date AS DATETIME) as serial_issue_date, " +
         "srt.store_location, " +
         "srt.workcell, " +
         "trs.run_number," +
         "trs.date_tested " +
  "FROM   dat5 dt5 " +
         "INNER JOIN serial_track srt " +
                 "ON srt.serial = dt5.serial_tested " +
                 " inner join task_result trs on trs.serial = srt.serial and trs.task ='" + taskChk + "' " +
                 //" and srt.task='"+ taskChk + "' " +
                 "order by trs.date_tested asc";



            using (var query = new SqlDataAdapter(queryStr, database.Connection))
            {

                query.Fill(tmpTable);

                foreach (DataRow row in tmpTable.Rows)
                {

                    result.Add(new LISItemtest_MODEL
                    {

                        serial_tested = row["SERIAL_TESTED"].ToTypeString(),
                        ca_tested = row["CA_TESTED"].ToTypeString(),
                        ca_bom = row["CA_BOM"].ToTypeString(),
                        count_tested = row["COUNT_TESTED"].ToTypeInteger(),
                        item_required = row["ITEM_REQUIRED"].ToTypeInteger(),
                        task = row["task"].ToTypeString(),
                        status = row["status"].ToTypeString(),
                        last_maint = row["last_maint"].ToTypeDateTIme(),
                        serial_issue_date = row["serial_issue_date"].ToTypeDateTIme(),
                        store_location = row["store_location"].ToTypeString(),
                        workcell = row["workcell"].ToTypeString(),
                        run_number = row["run_number"].ToTypeString(),
                        date_tested = row["date_tested"].ToTypeDateTIme()

                    });



                }
            }

            return result;
        }
        public List<LISItemtest_DetailMODEL> GetLISFuncItemsDiffDetail(String SN, String taskChk)
        {


            DataTable tmpTable = new DataTable();
            List<LISItemtest_DetailMODEL> result = new List<LISItemtest_DetailMODEL>();
            List<SqlParameter> queryParms = new List<SqlParameter>();
            string queryStr;



            queryStr = "SELECT ps.part, " +
       "trs.serial, " +
       "ps2.task, " +
       "ps2.part as parent_component, " +
       "ps2.component, " +
       "p.[description] as descr, " +
       "ps2.task_reference, " +
       "ps2.ecn_status, " +
       "ps2.ecn_start, " +
       "ps2.eff_start, " +
       "ps2.ecn_close, " +
       "ps2.eff_close, " +
       "pt.part_issue, " +
       "pt.lower_limit_value, " +
       "pt.upper_limit_value, " +
       "trs.task_status, " +
       "trs.date_tested " +
            "FROM   part_structure ps " +
       "INNER JOIN part_structure ps2 " +
               "ON ps2.part = ps.component " +
       "INNER JOIN task_result trs " +
               "ON trs.part = ps.part " +
       "INNER JOIN part p " +
               "ON p.part = ps2.component " +
       "FULL JOIN part_test pt " +
              "ON p.part = pt.part " +
            "WHERE  ps2.component NOT IN(SELECT tr.test_part " +
                            "FROM   test_result tr " +
                            "INNER JOIN task_result tkr on tr.serial = tkr.serial and tr.run_number = tkr.run_number and tkr.task = tr.task " +
                            "WHERE  tr.serial = '" + SN + "' " +
                                   "AND tr.task = '" + taskChk + "') " +
       "AND trs.serial = '" + SN + "' " +
       "AND trs.task = '" + taskChk + "' " +
       "AND ps.task = '" + taskChk + "' " +
       "AND ps.ecn_close = '0' " +
       "AND ps2.ecn_close = '0'  order by ps2.task_reference ";



            using (var query = new SqlDataAdapter(queryStr, database.Connection))
            {
                query.Fill(tmpTable);

                foreach (DataRow row in tmpTable.Rows)
                {
                    result.Add(new LISItemtest_DetailMODEL
                    {

                        serial = row["serial"].ToTypeString(),
                        task = row["task"].ToTypeString(),
                        parent_component = row["parent_component"].ToTypeString(),
                        component = row["component"].ToTypeString(),
                        descr = row["descr"].ToTypeString(),
                        task_reference = row["task_reference"].ToTypeString(),
                        ecn_status = row["ecn_status"].ToTypeString(),
                        ecn_start = row["ecn_start"].ToTypeString(),
                        eff_start = row["eff_start"].ToTypeDateTIme(),
                        ecn_close = row["ecn_close"].ToTypeString(),
                        eff_close = row["eff_close"].ToTypeDateTIme(),
                        part_issue = row["part_issue"].ToTypeString(),
                        lower_limit_value = row["lower_limit_value"].ToTypeString(),
                        upper_limit_value = row["upper_limit_value"].ToTypeString(),
                        task_status = row["task_status"].ToTypeString(),
                        date_tested = row["date_tested"].ToTypeDateTIme()


                    });



                }
            }

            return result;
        }
        public List<LISItemtest_DetailMODEL> GetLISFuncItemsDiffDetailArc(String SN, String taskChk)
        {


            DataTable tmpTable = new DataTable();
            List<LISItemtest_DetailMODEL> result = new List<LISItemtest_DetailMODEL>();
            List<SqlParameter> queryParms = new List<SqlParameter>();
            string queryStr;



            queryStr = "SELECT ps.part, " +
       "trs.serial, " +
       "ps2.task, " +
       "ps2.part as parent_component, " +
       "ps2.component, " +
       "p.[description] as descr, " +
       "ps2.task_reference, " +
       "ps2.ecn_status, " +
       "ps2.ecn_start, " +
       "ps2.eff_start, " +
       "ps2.ecn_close, " +
       "ps2.eff_close, " +
       "pt.part_issue, " +
       "pt.lower_limit_value, " +
       "pt.upper_limit_value, " +
       "trs.task_status, " +
       "trs.date_tested " +
            "FROM   part_structure ps " +
       "INNER JOIN part_structure ps2 " +
               "ON ps2.part = ps.component " +
       "INNER JOIN ThailisArc..task_result trs " +
               "ON trs.part = ps.part " +
       "INNER JOIN part p " +
               "ON p.part = ps2.component " +
       "FULL JOIN part_test pt " +
              "ON p.part = pt.part " +
            "WHERE  ps2.component NOT IN(SELECT tr.test_part " +
                            "FROM   ThailisArc..test_result tr " +
                            "INNER JOIN ThailisArc..task_result tkr on tr.serial = tkr.serial and tr.run_number = tkr.run_number and tkr.task = tr.task " +
                            "WHERE  tr.serial = '" + SN + "' " +
                                   "AND tr.task = '" + taskChk + "') " +
       "AND trs.serial = '" + SN + "' " +
       "AND trs.task = '" + taskChk + "' " +
       "AND ps.task = '" + taskChk + "' " +
       "AND ps.ecn_close = '0' " +
       "AND ps2.ecn_close = '0'  order by ps2.task_reference ";



            using (var query = new SqlDataAdapter(queryStr, database.Connection))
            {
                query.Fill(tmpTable);

                foreach (DataRow row in tmpTable.Rows)
                {
                    result.Add(new LISItemtest_DetailMODEL
                    {

                        serial = row["serial"].ToTypeString(),
                        task = row["task"].ToTypeString(),
                        parent_component = row["parent_component"].ToTypeString(),
                        component = row["component"].ToTypeString(),
                        descr = row["descr"].ToTypeString(),
                        task_reference = row["task_reference"].ToTypeString(),
                        ecn_status = row["ecn_status"].ToTypeString(),
                        ecn_start = row["ecn_start"].ToTypeString(),
                        eff_start = row["eff_start"].ToTypeDateTIme(),
                        ecn_close = row["ecn_close"].ToTypeString(),
                        eff_close = row["eff_close"].ToTypeDateTIme(),
                        part_issue = row["part_issue"].ToTypeString(),
                        lower_limit_value = row["lower_limit_value"].ToTypeString(),
                        upper_limit_value = row["upper_limit_value"].ToTypeString(),
                        task_status = row["task_status"].ToTypeString(),
                        date_tested = row["date_tested"].ToTypeDateTIme()


                    });



                }
            }

            return result;
        }
        public List<ListPartTest> GetPartTestByCATask(
     string CA, string taskChk, string PartNo, bool usePreLVQuery = false)
        {
            var result = new List<ListPartTest>();

            using (var conn = database.Connection)
            {
                if (conn.State != System.Data.ConnectionState.Open)
                    conn.Open();

                using (var cmd = conn.CreateCommand())
                {
                    if (!usePreLVQuery)
                    {
                        // Original query
                        cmd.CommandText = @"
SELECT ps.part, ps.component, ps.task, p.[description] AS descript,
       ps.task_reference, ps.eff_start, ps.eff_close,
       pt.part_issue,
       iif (pi.part_issue=pt.part_issue,'Y','') as 'issue_active',     
       pt.lower_limit_value, pt.upper_limit_value,
       NULL AS PreLV
FROM part_structure ps
INNER JOIN part p ON ps.component = p.part
LEFT JOIN part_issue pi ON pi.part = p.part
LEFT JOIN part_test pt ON pt.part = p.part
WHERE 1=1";

                        if (!string.IsNullOrEmpty(CA))
                        {
                            cmd.CommandText += " AND ps.part = @CA";
                            cmd.Parameters.AddWithValue("@CA", CA);
                        }
                        if (!string.IsNullOrEmpty(taskChk))
                        {
                            cmd.CommandText += " AND ps.task = @taskChk";
                            cmd.Parameters.AddWithValue("@taskChk", taskChk);
                        }
                        if (!string.IsNullOrEmpty(PartNo))
                        {
                            cmd.CommandText += " AND ps.component = @PartNo";
                            cmd.Parameters.AddWithValue("@PartNo", PartNo);
                        }

                        cmd.CommandText += " ORDER BY ps.part, ps.task_reference";
                    }
                    else
                    {
                        // PreLV query
                        cmd.CommandText = @"
SELECT psPreLV.part AS PreLV, ps.part, ps.component, ps.task, p.[description] AS descript,
       ps.task_reference, ps.eff_start, ps.eff_close,
       pt.part_issue, 
       iif (pi.part_issue=pt.part_issue,'Y','') as 'issue_active',
       pt.lower_limit_value, pt.upper_limit_value
FROM part_structure ps
INNER JOIN part_structure psPreLV ON ps.part = psPreLV.component
INNER JOIN part p ON ps.component = p.part
LEFT JOIN part_issue pi ON pi.part = p.part
LEFT JOIN part_test pt ON pt.part = p.part
WHERE ps.component = @PartNo
ORDER BY ps.part, ps.task_reference, pt.part_issue";

                        cmd.Parameters.AddWithValue("@PartNo", PartNo ?? string.Empty);
                    }

                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            result.Add(new ListPartTest
                            {
                                PreLV = reader["PreLV"] == DBNull.Value ? "" : reader["PreLV"].ToString(),
                                part = reader["part"]?.ToString() ?? "",
                                task = reader["task"]?.ToString() ?? "",
                                component = reader["component"]?.ToString() ?? "",
                                descript = reader["descript"]?.ToString() ?? "",
                                task_reference = reader["task_reference"]?.ToString() ?? "",
                                eff_start = reader["eff_start"] == DBNull.Value ? (DateTime?)null : (DateTime)reader["eff_start"],
                                eff_close = reader["eff_close"] == DBNull.Value ? (DateTime?)null : (DateTime)reader["eff_close"],
                                part_issue = reader["part_issue"]?.ToString() ?? "",
                                issue_active = reader["issue_active"]?.ToString() ?? "",
                                lower_limit = reader["lower_limit_value"]?.ToString() ?? "",
                                upper_limit = reader["upper_limit_value"]?.ToString() ?? ""
                            });
                        }
                    }
                }
            }

            // Optional: ensure final sort in C# just in case SQL produces duplicates
            var sortedResult = result
                .OrderBy(r => r.part)
                .ThenBy(r => r.task_reference)
                .ThenBy(r => r.part_issue)
                .ToList();

            return sortedResult;
        }


        public List<PartTestBOM> GetPartTestByCATaskBOM(String CA, String taskChk, String PartNo)
        {

            DataTable tmpTable = new DataTable();
            List<PartTestBOM> result = new List<PartTestBOM>();
            List<SqlParameter> queryParms = new List<SqlParameter>();
            string queryStr;


            if ((CA == "" || CA == null) && (taskChk == "" || taskChk == null) && (PartNo == "" || PartNo == null))
                queryStr = "SELECT top 0 ps.part, "; // Init page
            else
                queryStr = "SELECT ps.part, ";

            queryStr += "pt.part as'Component part', pt.part_issue, pt.test_type, pt.abort_on_fail, pt.number_retries, pt.record_result, pt.verification_type, pt.logical_function, pt.test_tag, pt.test_tag_value, pt.test_tag_value_type, pt.lower_limit_tag, pt.lower_limit_value, pt.upper_limit_tag, pt.upper_limit_value, pt.limit_value_type  " +
                     "FROM   part_structure ps " +
            "INNER JOIN part p ON ps.component = p.part ";
            if (taskChk != "" && taskChk != null)
                queryStr += "AND ps.task = '" + taskChk + "' ";
            if (PartNo != "" && PartNo != null)
                queryStr += " AND ps.component ='" + PartNo + "' ";
            queryStr += " LEFT JOIN part_test pt ";
            queryStr += "ON pt.part = p.part  ";
            if (CA != "" && CA != null)
                queryStr += "WHERE ps.part IN( '" + CA + "' ) " +
            "AND ps.eff_close >= GETDATE() AND ps.eff_start <= GETDATE() ";
            queryStr += " ORDER BY ps.part, ps.task_reference ";

            using (var query = new SqlDataAdapter(queryStr, database.Connection))
            {
                query.Fill(tmpTable);

                foreach (DataRow row in tmpTable.Rows)
                {
                    result.Add(new PartTestBOM
                    {

                        Part = row["part"].ToTypeString(),
                        ComponentPart = row["Component part"].ToTypeString(),
                        PartIssue = row["part_issue"].ToTypeString(),
                        TestType = row["test_type"].ToTypeString(),
                        AbortOnFail = row["abort_on_fail"].ToTypeString(),
                        NumberRetries = row["number_retries"].ToTypeInteger(),
                        RecordResult = row["record_result"].ToTypeString(),
                        VerificationType = row["verification_type"].ToTypeString(),
                        LogicalFunction = row["logical_function"].ToTypeString(),
                        TestTag = row["test_tag"].ToTypeString(),
                        TestTagValue = row["test_tag_value"].ToTypeString(),
                        TestTagValueType = row["test_tag_value_type"].ToTypeString(),
                        LowerLimitTag = row["lower_limit_tag"].ToTypeString(),
                        LowerLimitValue = row["lower_limit_value"].ToTypeDouble(),
                        UpperLimitTag = row["upper_limit_tag"].ToTypeString(),
                        UpperLimitValue = row["upper_limit_value"].ToTypeDouble(),
                        LimitValueType = row["limit_value_type"].ToTypeString(),


                    });



                }
            }

            return result;
        }
        public List<ListPartTestLV2> GetPartTestByCATaskLv2(String CA, String taskChk, String PartNo, String issue_active)
        {

            DataTable tmpTable = new DataTable();
            List<ListPartTestLV2> result = new List<ListPartTestLV2>();
            List<SqlParameter> queryParms = new List<SqlParameter>();
            string queryStr;

            if ((CA == "" || CA == null) && (taskChk == "" || taskChk == null) && (PartNo == "" || PartNo == null))
                queryStr = "SELECT top 0 ps.part, "; // Init page
            else
                queryStr = "SELECT ps.part, ";

            queryStr += "ps.component AS component_parent, " +
              "ps2.task , " +
              "ps2.component, " +
              "p.[description] AS descript, " +
              "ps2.task_reference, " +
              "ps2.eff_start, " +
              "ps2.eff_close, " +
              "pt.part_issue,pi.part_issue as 'issue_active', " +
              "pt.lower_limit_value, " +
              "pt.upper_limit_value " +
                   "FROM   part_structure ps " +
              "INNER JOIN part_structure ps2 " +
                      "ON ps.component = ps2.part " +
              "INNER JOIN part p " +
                      "ON ps2.component = p.part " +
              "INNER JOIN part_issue pi " +
                      "ON pi.part = p.part ";
            if (CA == "" || CA == null)
                queryStr += "INNER JOIN part_test pt ON pt.part = p.part  ";
            else queryStr += "FULL JOIN part_test pt ON pt.part = p.part  ";
            if (CA != "" && CA != null)
                queryStr += "WHERE ps.part IN( '" + CA + "' ) ";
            if (taskChk != "" && taskChk != null)
                queryStr += "AND ps.task = '" + taskChk + "' ";
            queryStr += "AND ps.ecn_close = '0' " +
              "AND ps2.ecn_close = '0' " +
              "AND pi.part_issue = pt.part_issue " +
              "AND pi.ecn_close = '0' ";
            if (PartNo != "" && PartNo != null)
                queryStr += "AND pt.part ='" + PartNo + "' ";
            if (issue_active == "Y")
                queryStr += "AND pt.part_issue = pi.part_issue ";
            queryStr += "ORDER BY ps.part, " +
                 "ps2.task_reference ";

            using (var query = new SqlDataAdapter(queryStr, database.Connection))
            {
                query.Fill(tmpTable);

                foreach (DataRow row in tmpTable.Rows)
                {
                    result.Add(new ListPartTestLV2
                    {

                        part = row["part"].ToTypeString(),
                        task = row["task"].ToTypeString(),
                        component_parent = row["component_parent"].ToTypeString(),
                        component = row["component"].ToTypeString(),
                        descript = row["descript"].ToTypeString(),
                        task_reference = row["task_reference"].ToTypeString(),
                        eff_start = row["eff_start"].ToTypeDateTIme(),
                        eff_close = row["eff_close"].ToTypeDateTIme(),
                        part_issue = row["part_issue"].ToTypeString(),
                        issue_active = row["issue_active"].ToTypeString(),
                        lower_limit = row["lower_limit_value"].ToTypeString(),
                        upper_limit = row["upper_limit_value"].ToTypeString(),

                    });



                }
            }

            return result;
        }
        //Arc   
        public List<LISItemtest_MODEL> GetLISFuncItemsDiffArc(DateTime StartDate, DateTime EndDate, String taskChk)
        {


            DataTable tmpTable = new DataTable();
            List<LISItemtest_MODEL> result = new List<LISItemtest_MODEL>();
            List<SqlParameter> queryParms = new List<SqlParameter>();
            string queryStr;



            queryStr = "WITH dat1 " +
       "AS (SELECT ps.part " +
        "   FROM   part_structure ps " +
                  "INNER JOIN part_structure ps2 " +
                          "ON ps.component = ps2.part " +
           "WHERE  ps.part IN(SELECT part " +
                             "FROM   ThailisArc..task_result " +
                             "WHERE  task = '" + taskChk + "' " +
                                    "AND date_tested >= CAST('" + StartDate + "' AS DATETIME) " +
                                    "AND date_tested <= CAST('" + EndDate + "' AS DATETIME) " +
                                    "AND task_status = 'P' " +
                             "GROUP  BY part) " +
                  "AND ps.task = '" + taskChk + "' " +
                  "AND ps.ecn_close = '0' " +
                  "AND ps2.ecn_close = '0' " +
           "GROUP  BY ps.part, " +
                     "ps2.component), " +
       "dat2 " +
       "AS (SELECT dat1.part        AS CA, " +
                  "Count(dat1.part) AS ItemsTest " +
           "FROM   dat1 " +
           "GROUP  BY dat1.part), " +
       "dat3 " +
       "AS (SELECT serial, " +
                  "part " +
           "FROM   ThailisArc..test_result " +
           "WHERE  task = '" + taskChk + "' " +
          "AND date_tested >= CAST('" + StartDate + "' AS DATETIME) " +
          "AND date_tested <= CAST('" + EndDate + "' AS DATETIME) " +
                  "AND test_status = 'P' " +
           "GROUP  BY test_part, " +
                     "serial, " +
                     "part), " +
       "dat4 " +
       "AS (SELECT dt3.serial       AS sn, " +
                  "Count(dt3.serial)AS countSn, " +
                  "dt3.part         AS CA2 " +
           "FROM   dat3 dt3 " +
           "GROUP  BY dt3.serial, " +
                     "dt3.part), " +
       "dat5 " +
       "AS (SELECT sn        AS SERIAL_TESTED, " +
                  "ca2       AS CA_TESTED, " +
                  "ca        AS CA_BOM, " +
                  "countsn   AS COUNT_TESTED, " +
                  "itemstest AS ITEM_REQUIRED " +
           "FROM   dat4 " +
                  "INNER JOIN dat2 dt2 " +
                          "ON dt2.ca = ca2 " +
           "WHERE  countsn <> itemstest) " +
  "SELECT top 9000  dt5.*, " +
         "srt.task, " +
         "srt.status, " +
         "CAST(srt.last_maint AS DATETIME) as last_maint, " +
         "CAST(srt.serial_issue_date AS DATETIME) as serial_issue_date, " +
         "srt.store_location, " +
         "srt.workcell, " +
         "trs.run_number," +
         "trs.date_tested " +
  "FROM dat5 dt5 " +
         "INNER JOIN ThailisArc..serial_track srt " +
                 "ON srt.serial = dt5.serial_tested " +
                 " inner join ThailisArc..task_result trs on trs.serial = srt.serial and trs.task ='" + taskChk + "'" +
                 " Order by trs.date_tested asc";



            using (var query = new SqlDataAdapter(queryStr, database.Connection))
            {
                query.Fill(tmpTable);

                foreach (DataRow row in tmpTable.Rows)
                {
                    result.Add(new LISItemtest_MODEL
                    {

                        serial_tested = row["SERIAL_TESTED"].ToTypeString(),
                        ca_tested = row["CA_TESTED"].ToTypeString(),
                        ca_bom = row["CA_BOM"].ToTypeString(),
                        count_tested = row["COUNT_TESTED"].ToTypeInteger(),
                        item_required = row["ITEM_REQUIRED"].ToTypeInteger(),
                        task = row["task"].ToTypeString(),
                        status = row["status"].ToTypeString(),
                        last_maint = row["last_maint"].ToTypeDateTIme(),
                        serial_issue_date = row["serial_issue_date"].ToTypeDateTIme(),
                        store_location = row["store_location"].ToTypeString(),
                        workcell = row["workcell"].ToTypeString(),
                        run_number = row["run_number"].ToTypeString(),
                        date_tested = row["date_tested"].ToTypeDateTIme()

                    });



                }
            }

            return result;
        }

        public List<ListTaskLIS> GetTaskLIS()
        {

            DataTable tmpTable = new DataTable();
            List<ListTaskLIS> result = new List<ListTaskLIS>();
            List<SqlParameter> queryParms = new List<SqlParameter>();
            string queryStr;

            queryStr = "SELECT t.task, " +
       "t.[description] as descript " +
              "FROM task t " +
              "INNER JOIN task_result trs " +
                      "ON t.task = trs.task " +
              "GROUP BY trs.task, " +
                    "t.task, " +
                    "t.[description] " +
              "ORDER BY t.[description] ";
            //pop
            using (var query = new SqlDataAdapter(queryStr, database.Connection))
            {
                query.Fill(tmpTable);

                foreach (DataRow row in tmpTable.Rows)
                {
                    result.Add(new ListTaskLIS
                    {

                        task = row["task"].ToTypeString(),
                        descript = row["descript"].ToTypeString()

                    });



                }
            }

            return result;
        }


        // 🟢 NEW METHOD — Select LISLog_serial_despatch by Serial

        public bool GetSerialTrackStatus(string serial)
        {
            bool result = false;
            DataTable tmpTable = new DataTable();
            string status = "";
            string queryStr = @"
        SELECT status From serial_track where serial = @serial;";

            using (SqlDataAdapter query = new SqlDataAdapter(queryStr, database.Connection))
            {
                query.SelectCommand.Parameters.AddWithValue("@serial", serial);
                query.Fill(tmpTable);

                if (tmpTable.Rows.Count > 0)
                {
                    status = tmpTable.Rows[0]["status"].ToTypeString();


                }
            }

            if (status == "P")
                result = true;
            else
                result = false;

            return result;
        }

        public SerialDespatch GetSerialDespatchBySerial(string serial)
        {
            SerialDespatch result = null;
            DataTable tmpTable = new DataTable();

            string queryStr = @"
        SELECT TOP 1
            st.part,
            st.serial AS st_serial,
            sd.serial AS sd_serial,
            sd.order_no,
            sd.order_type,
            sd.line_no,
            sd.order_company,
            sd.split_no,
            sd.manifest_no,
            sd.manifest_status,
            sd.manifest_date,
            sd.ship_to,
            sd.last_maint_logon,
            sd.last_maint
        FROM serial_despatch sd
        INNER JOIN serial_track_sod st ON sd.serial = st.serial
        WHERE sd.serial = @serial;";

            using (SqlDataAdapter query = new SqlDataAdapter(queryStr, database.Connection))
            {
                query.SelectCommand.Parameters.AddWithValue("@serial", serial);
                query.Fill(tmpTable);

                if (tmpTable.Rows.Count > 0)
                {
                    result = new SerialDespatch
                    {
                        Serial = tmpTable.Rows[0]["sd_serial"].ToTypeString(),
                        OrderNo = tmpTable.Rows[0]["order_no"].ToTypeString(),
                        OrderType = tmpTable.Rows[0]["order_type"].ToTypeString(),
                        LineNo = tmpTable.Rows[0]["line_no"].ToTypeIntegerNullable(),
                        OrderCompany = tmpTable.Rows[0]["order_company"].ToTypeString(),
                        SplitNo = tmpTable.Rows[0]["split_no"].ToTypeIntegerNullable(),
                        ManifestNo = tmpTable.Rows[0]["manifest_no"].ToTypeString(),
                        ManifestStatus = tmpTable.Rows[0]["manifest_status"].ToTypeString(),
                        ManifestDate = tmpTable.Rows[0]["manifest_date"].ToTypeDateTIme(),
                        ShipTo = tmpTable.Rows[0]["ship_to"].ToTypeString(),
                        LastMaintLogon = tmpTable.Rows[0]["last_maint_logon"].ToTypeString(),
                        LastMaint = tmpTable.Rows[0]["last_maint"].ToTypeDateTIme(),
                        Part = tmpTable.Rows[0]["part"].ToTypeString()
                    };
                }
            }

            return result;
        }

        public bool InsertSerialDespatchLog(SerialDespatch data)
        {
            if (data == null) return false;

            string queryStr = @"
INSERT INTO LISLog_serial_despatch
(
    serial,
    order_no,
    order_type,
    line_no,
    order_company,
    split_no,
    manifest_no,
    manifest_status,
    manifest_date,
    ship_to,
    last_maint_logon,
    last_maint,
    actionDate,
    actionUser
)
VALUES
(
    @serial,
    @order_no,
    @order_type,
    @line_no,
    @order_company,
    @split_no,
    @manifest_no,
    @manifest_status,
    @manifest_date,
    @ship_to,
    @last_maint_logon,
    @last_maint,
    GETDATE(),
    HOST_NAME()
)";

            using (SqlCommand cmd = new SqlCommand(queryStr, database.Connection))
            {
                cmd.Parameters.AddWithValue("@serial", (object)data.Serial ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@order_no", (object)data.OrderNo ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@order_type", (object)data.OrderType ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@line_no", data.LineNo.HasValue ? (object)data.LineNo.Value : DBNull.Value);
                cmd.Parameters.AddWithValue("@order_company", (object)data.OrderCompany ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@split_no", data.SplitNo.HasValue ? (object)data.SplitNo.Value : DBNull.Value);
                cmd.Parameters.AddWithValue("@manifest_no", (object)data.ManifestNo ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@manifest_status", (object)data.ManifestStatus ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@manifest_date", data.ManifestDate.HasValue ? (object)data.ManifestDate.Value : DBNull.Value);
                cmd.Parameters.AddWithValue("@ship_to", (object)data.ShipTo ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@last_maint_logon", (object)data.LastMaintLogon ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@last_maint", data.LastMaint.HasValue ? (object)data.LastMaint.Value : DBNull.Value);

                if (database.Connection.State != System.Data.ConnectionState.Open)
                    database.Connection.Open();

                int result = cmd.ExecuteNonQuery();
                database.Connection.Close();

                return result > 0;
            }
        }


        public bool DeleteSerialDespatchBySerial(string serial)
        {
            string queryStr = "DELETE FROM serial_despatch WHERE serial = @serial";

            using (SqlCommand cmd = new SqlCommand(queryStr, database.Connection))
            {
                cmd.Parameters.AddWithValue("@serial", serial);

                if (database.Connection.State != System.Data.ConnectionState.Open)
                    database.Connection.Open();

                int result = cmd.ExecuteNonQuery();
                database.Connection.Close();

                return result > 0;
            }
        }
        public SalesOrderDetail GetSalesOrderDetail(string orderNo, string part)
        {
            SalesOrderDetail result = null;
            DataTable tmpTable = new DataTable();

            string queryStr = @"
        SELECT *
        FROM sales_order_detail
        WHERE order_no = @order_no AND part = @part";

            using (SqlDataAdapter query = new SqlDataAdapter(queryStr, database.Connection))
            {
                query.SelectCommand.Parameters.AddWithValue("@order_no", orderNo);
                query.SelectCommand.Parameters.AddWithValue("@part", part);
                query.Fill(tmpTable);

                foreach (DataRow row in tmpTable.Rows)
                {
                    result = new SalesOrderDetail
                    {
                        OrderNo = row["order_no"].ToTypeString(),
                        OrderType = row["order_type"].ToTypeString(),
                        LineNo = row["line_no"].ToTypeIntegerNullable(),
                        OrderCompany = row["order_company"].ToTypeString(),
                        SplitNo = row["split_no"].ToTypeIntegerNullable(),
                        LineType = row["line_type"].ToTypeString(),
                        Part = row["part"].ToTypeString(),
                        DateReqd = row["date_reqd"].ToTypeDateTIme(),
                        QtyReqd = row["qty_reqd"].ToTypeIntegerNullable(),
                        QtyInProgress = row["qty_in_progress"].ToTypeIntegerNullable(),
                        QtyRouted = row["qty_routed"].ToTypeIntegerNullable(),
                        ShipTo = row["ship_to"].ToTypeString(),
                        ShipmentNo = row["shipment_no"].ToTypeString(),
                        SchPriority = row["sch_priority"].ToTypeIntegerNullable(),
                        SchStatus = row["sch_status"].ToTypeString(),
                        RoutePriority = row["route_priority"].ToTypeIntegerNullable(),
                        RouteStatus = row["route_status"].ToTypeString(),
                        Serial = row["serial"].ToTypeString(),
                        LastMaint = row["last_maint"].ToTypeDateTIme(),
                        LastMaintLogon = row["last_maint_logon"].ToTypeString()
                    };
                }
            }

            return result;
        }

        public bool InsertSalesOrderDetailLog(SalesOrderDetail data)
        {
            if (data == null) return false;

            string queryStr = @"
INSERT INTO LISLog_sales_order_detail
(
    order_no, order_type, line_no, order_company, split_no, line_type,
    part, date_reqd, qty_reqd, qty_in_progress, qty_routed,
    ship_to, shipment_no, sch_priority, sch_status,
    route_priority, route_status, serial, last_maint, last_maint_logon,
    actionDate, actionUser
)
VALUES
(
    @order_no, @order_type, @line_no, @order_company, @split_no, @line_type,
    @part, @date_reqd, @qty_reqd, @qty_in_progress, @qty_routed,
    @ship_to, @shipment_no, @sch_priority, @sch_status,
    @route_priority, @route_status, @serial, @last_maint, @last_maint_logon,
    GETDATE(), HOST_NAME()
)";

            using (SqlCommand cmd = new SqlCommand(queryStr, database.Connection))
            {
                cmd.Parameters.AddWithValue("@order_no", (object)data.OrderNo ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@order_type", (object)data.OrderType ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@line_no", data.LineNo.HasValue ? (object)data.LineNo.Value : DBNull.Value);
                cmd.Parameters.AddWithValue("@order_company", (object)data.OrderCompany ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@split_no", data.SplitNo.HasValue ? (object)data.SplitNo.Value : DBNull.Value);
                cmd.Parameters.AddWithValue("@line_type", (object)data.LineType ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@part", (object)data.Part ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@date_reqd", data.DateReqd.HasValue ? (object)data.DateReqd.Value : DBNull.Value);
                cmd.Parameters.AddWithValue("@qty_reqd", data.QtyReqd.HasValue ? (object)data.QtyReqd.Value : DBNull.Value);
                cmd.Parameters.AddWithValue("@qty_in_progress", data.QtyInProgress.HasValue ? (object)data.QtyInProgress.Value : DBNull.Value);
                cmd.Parameters.AddWithValue("@qty_routed", data.QtyRouted.HasValue ? (object)data.QtyRouted.Value : DBNull.Value);
                cmd.Parameters.AddWithValue("@ship_to", (object)data.ShipTo ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@shipment_no", (object)data.ShipmentNo ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@sch_priority", data.SchPriority.HasValue ? (object)data.SchPriority.Value : DBNull.Value);
                cmd.Parameters.AddWithValue("@sch_status", (object)data.SchStatus ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@route_priority", data.RoutePriority.HasValue ? (object)data.RoutePriority.Value : DBNull.Value);
                cmd.Parameters.AddWithValue("@route_status", (object)data.RouteStatus ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@serial", (object)data.Serial ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@last_maint", data.LastMaint.HasValue ? (object)data.LastMaint.Value : DBNull.Value);
                cmd.Parameters.AddWithValue("@last_maint_logon", (object)data.LastMaintLogon ?? DBNull.Value);

                if (database.Connection.State != System.Data.ConnectionState.Open)
                    database.Connection.Open();

                int result = cmd.ExecuteNonQuery();
                database.Connection.Close();

                return result > 0;
            }
        }

        public bool GetSerialTrackPkcHave(string orderNo, string part, string serial)
        {
            bool result = false;
            DataTable tmpTable = new DataTable();

            string queryStr = @"
        SELECT serial 
        FROM serial_track_pkc 
        WHERE part = @part AND serial = @serial AND order_no = @order_no";

            using (SqlDataAdapter query = new SqlDataAdapter(queryStr, database.Connection))
            {
                query.SelectCommand.Parameters.AddWithValue("@part", part);
                query.SelectCommand.Parameters.AddWithValue("@serial", serial);
                query.SelectCommand.Parameters.AddWithValue("@order_no", orderNo);

                query.Fill(tmpTable);

                if (tmpTable.Rows.Count > 0)
                {
                    result = true;
                }
            }

            return result;
        }

        public int GetSerialTrackPkc(string orderNo, string part, int? lineno, int? spitno)
        {
            if (lineno == null)
                throw new ArgumentNullException(nameof(lineno));

            const string baseQuery = @"
SELECT COUNT(serial) AS CountPacked
FROM serial_track_pkc
WHERE part = @part
  AND order_no = @order_no
  AND line_no = @lineno";

            string queryStr = baseQuery;

            if (spitno.HasValue)
                queryStr += " AND split_no = @spitno";

            using (SqlCommand cmd = new SqlCommand(queryStr, database.Connection))
            {
                cmd.Parameters.Add("@order_no", SqlDbType.VarChar).Value = orderNo;
                cmd.Parameters.Add("@part", SqlDbType.VarChar).Value = part;
                cmd.Parameters.Add("@lineno", SqlDbType.Int).Value = lineno.Value;

                if (spitno.HasValue)
                    cmd.Parameters.Add("@spitno", SqlDbType.Int).Value = spitno.Value;

                // 👉 Ensure connection is open
                if (database.Connection.State != ConnectionState.Open)
                    database.Connection.Open();

                object obj = cmd.ExecuteScalar();

                database.Connection.Close();

                return (obj == DBNull.Value || obj == null) ? 0 : Convert.ToInt32(obj);
            }
        }




        public bool UpdateSalesOrderQtyRouted(string orderNo, string part, int? lineno, int? spitno, int newQtyRouted)
        {
            string queryStr = @"
UPDATE sales_order_detail
SET qty_routed = @newQtyRouted
WHERE order_no = @orderNo
  AND part = @part";

            // Add line_no only if provided
            if (lineno.HasValue)
                queryStr += " AND line_no = @lineno";

            // Add split_no only if provided
            if (spitno.HasValue)
                queryStr += " AND split_no = @spitno";

            using (SqlCommand cmd = new SqlCommand(queryStr, database.Connection))
            {
                cmd.Parameters.Add("@newQtyRouted", SqlDbType.Int).Value = newQtyRouted;
                cmd.Parameters.Add("@orderNo", SqlDbType.VarChar).Value = orderNo;
                cmd.Parameters.Add("@part", SqlDbType.VarChar).Value = part;

                if (lineno.HasValue)
                    cmd.Parameters.Add("@lineno", SqlDbType.Int).Value = lineno.Value;

                if (spitno.HasValue)
                    cmd.Parameters.Add("@spitno", SqlDbType.Int).Value = spitno.Value;

                // Safe connection handling
                if (database.Connection.State != ConnectionState.Open)
                    database.Connection.Open();

                int result = cmd.ExecuteNonQuery();

                database.Connection.Close();

                return result > 0;
            }
        }


        // Optional table
        public bool UpdateSalesOrderPKQtyRouted(string orderNo, string part, int? lineno, int? spitno, int newQtyRouted)
        {
            string queryStr = @"
        UPDATE sales_order_detail_route_pkc
        SET qty_routed = @newQtyRouted
        WHERE order_no = @orderNo
          AND part = @part";

            if (lineno.HasValue)
                queryStr += " AND line_no = @lineno";

            if (spitno.HasValue)
                queryStr += " AND split_no = @spitno";

            using (SqlCommand cmd = new SqlCommand(queryStr, database.Connection))
            {
                cmd.Parameters.AddWithValue("@newQtyRouted", newQtyRouted);
                cmd.Parameters.AddWithValue("@orderNo", orderNo);
                cmd.Parameters.AddWithValue("@part", part);

                if (lineno.HasValue)
                    cmd.Parameters.AddWithValue("@lineno", lineno.Value);

                if (spitno.HasValue)
                    cmd.Parameters.AddWithValue("@spitno", spitno.Value);

                database.Connection.Open();
                int result = cmd.ExecuteNonQuery();
                database.Connection.Close();

                return result > 0;
            }
        }


        public List<SerialDespatch> GetLogRemovedSND()
        {
            DataTable tmpTable = new DataTable();

            List<SerialDespatch> result = new List<SerialDespatch>();
            string queryStr = @"
            select serial, order_no, order_type, line_no, order_company, split_no, manifest_no, manifest_status, manifest_date, ship_to, last_maint_logon, last_maint, actionDate, actionUser, id_LogDesP From LISLog_serial_despatch
            order by actionDate desc";

            using (SqlDataAdapter query = new SqlDataAdapter(queryStr, database.Connection))
            {

                query.Fill(tmpTable);

                foreach (DataRow row in tmpTable.Rows)
                {

                    result.Add(new SerialDespatch
                    {

                        Serial = row["serial"].ToTypeString(),
                        OrderNo = row["order_no"].ToTypeString(),
                        OrderType = row["order_type"].ToTypeString(),
                        LineNo = row["line_no"].ToTypeIntegerNullable(),
                        OrderCompany = row["order_company"].ToTypeString(),
                        SplitNo = row["split_no"].ToTypeIntegerNullable(),
                        ManifestNo = row["manifest_no"].ToTypeString(),
                        ManifestStatus = row["manifest_status"].ToTypeString(),
                        ManifestDate = row["manifest_date"].ToTypeDateTIme(),
                        ShipTo = row["ship_to"].ToTypeString(),
                        LastMaintLogon = row["last_maint_logon"].ToTypeString(),
                        LastMaint = row["last_maint"].ToTypeDateTIme(),
                        ActionDate = row["actionDate"].ToTypeDateTIme()
                    });
                }
            }

            return result;
        }

        public List<SalesOrderDetail> GetLogUpdatedSOD()
        {
            DataTable tmpTable = new DataTable();
            List<SalesOrderDetail> salesOrderDetail = new List<SalesOrderDetail>();

            string queryStr = @"
        SELECT order_no, order_type, line_no, order_company, split_no, line_type, part, date_reqd, 
               qty_reqd, qty_in_progress, qty_routed, ship_to, shipment_no, sch_priority, sch_status, 
               route_priority, route_status, serial, last_maint, last_maint_logon, actionDate 
        FROM LISLog_sales_order_detail 
        order by actionDate desc ";

            using (SqlDataAdapter query = new SqlDataAdapter(queryStr, database.Connection))
            {
                query.Fill(tmpTable);

                foreach (DataRow row in tmpTable.Rows)
                {
                    salesOrderDetail.Add(new SalesOrderDetail
                    {
                        OrderNo = row["order_no"].ToTypeString(),
                        OrderType = row["order_type"].ToTypeString(),
                        LineNo = row["line_no"].ToTypeIntegerNullable(),
                        OrderCompany = row["order_company"].ToTypeString(),
                        SplitNo = row["split_no"].ToTypeIntegerNullable(),
                        LineType = row["line_type"].ToTypeString(),
                        Part = row["part"].ToTypeString(),
                        DateReqd = row["date_reqd"].ToTypeDateTIme(),
                        QtyReqd = row["qty_reqd"].ToTypeIntegerNullable(),
                        QtyInProgress = row["qty_in_progress"].ToTypeIntegerNullable(),
                        QtyRouted = row["qty_routed"].ToTypeIntegerNullable(),
                        ShipTo = row["ship_to"].ToTypeString(),
                        ShipmentNo = row["shipment_no"].ToTypeString(),
                        SchPriority = row["sch_priority"].ToTypeIntegerNullable(),
                        SchStatus = row["sch_status"].ToTypeString(),
                        RoutePriority = row["route_priority"].ToTypeIntegerNullable(),
                        RouteStatus = row["route_status"].ToTypeString(),
                        Serial = row["serial"].ToTypeString(),
                        LastMaint = row["last_maint"].ToTypeDateTIme(),
                        LastMaintLogon = row["last_maint_logon"].ToTypeString(),
                        ActionDate = row["actionDate"].ToTypeDateTIme()
                    });
                }
            }

            return salesOrderDetail;
        }


        public List<SalesOrderRouteStatus> GetSalesOrderRouteStatus()
        {
            List<SalesOrderRouteStatus> result = new List<SalesOrderRouteStatus>();

            string queryStr = @"
SELECT 
  rpkc.order_no, 
  rpkc.line_no, 
  rpkc.split_no, 
  rpkc.part, 
  rpkc.date_reqd, 
  rpkc.qty_reqd, 
  rpkc.qty_routed, 
  sod.qty_routed AS sod_qty_route, 
  rpkc.serial, 
  rpkc.last_maint, 
  rpkc.last_maint_logon,
  CASE WHEN rpkc.qty_routed <> sod.qty_routed THEN 'Abnormally!' ELSE '' END AS status
FROM dbo.sales_order_detail_route_pkc rpkc
JOIN dbo.sales_order_detail sod 
  ON rpkc.order_no = sod.order_no 
  AND rpkc.line_no = sod.line_no 
  AND rpkc.split_no = sod.split_no order by last_maint desc ";

            DataTable dt = new DataTable();

            using (SqlDataAdapter query = new SqlDataAdapter(queryStr, database.Connection))
            {
                query.Fill(dt);
            }

            foreach (DataRow row in dt.Rows)
            {
                result.Add(new SalesOrderRouteStatus
                {
                    OrderNo = Convert.ToInt32(row["order_no"]),
                    LineNo = Convert.ToInt32(row["line_no"]),
                    SplitNo = Convert.ToInt32(row["split_no"]),
                    Part = row["part"]?.ToString(),
                    DateReqd = Convert.ToDateTime(row["date_reqd"]),
                    QtyReqd = Convert.ToInt32(row["qty_reqd"]),
                    QtyRouted = Convert.ToInt32(row["qty_routed"]),
                    SodQtyRoute = Convert.ToInt32(row["sod_qty_route"]),
                    Serial = row["serial"]?.ToString(),
                    LastMaint = Convert.ToDateTime(row["last_maint"]),
                    LastMaintLogon = row["last_maint_logon"]?.ToString(),
                    Status = row["status"]?.ToString()
                });
            }

            return result;
        }


        public List<LISPackingError_MODEL> GetPackingErrorData(string computerName, bool groupSerial, int lastNDays = 30, string returnCode = "ALL")
        {
            int retryCount = 3;
            while (true)
            {
                try
                {
                    List<LISPackingError_MODEL> result = new List<LISPackingError_MODEL>();
                    DataTable tmpTable = new DataTable();

                    string prefix = string.Empty;
                    bool filterComputer = !string.IsNullOrEmpty(computerName) && computerName.ToUpper() != "ALL";
                    bool filterReturnCode = !string.IsNullOrEmpty(returnCode) && returnCode.ToUpper() != "ALL";

                    if (filterComputer)
                        prefix = computerName.Length >= 4 ? computerName.Substring(0, 4).ToLower() : computerName.ToLower();

                    string dateFilter = $"AND ped.date_tested >= DATEADD(day, -{lastNDays}, GETDATE())";

                    string queryStr;

                    string baseWhere = "WHERE st.status = 'P' " +
                                       (filterComputer ? "AND ped.computer = @computer AND st.last_maint_logon LIKE @prefix " : "") +
                                       (filterReturnCode ? "AND ped.return_code = @return_code " : "") +
                                       dateFilter;

                    if (groupSerial)
                    {
                        queryStr = @"
WITH cte AS (
    SELECT 
        st.part,
        ped.serial,
        st.status,
        st.store_location,
        st.task,
        st.last_maint_logon,
        ped.computer,
        ped.return_code,
        ped.description_code,
        ped.date_tested,
        ROW_NUMBER() OVER (PARTITION BY ped.serial ORDER BY ped.date_tested DESC) AS rn
    FROM packing_error_data ped WITH (NOLOCK)
    INNER JOIN serial_track st WITH (NOLOCK) ON ped.serial = st.serial
    " + baseWhere + @"
)
SELECT TOP 2000
    part, serial, status, store_location, task, last_maint_logon, computer, return_code, description_code, date_tested
FROM cte
WHERE rn = 1
ORDER BY date_tested DESC;";
                    }
                    else
                    {
                        queryStr = @"
SELECT TOP 2000
    st.part,
    ped.serial,
    st.status,
    st.store_location,
    st.task,
    st.last_maint_logon,
    ped.computer,
    ped.return_code,
    ped.description_code,
    ped.date_tested
FROM packing_error_data ped WITH (NOLOCK)
INNER JOIN serial_track st WITH (NOLOCK) ON ped.serial = st.serial
" + baseWhere + @"
ORDER BY ped.date_tested DESC;";
                    }

                    using (var query = new SqlDataAdapter(queryStr, database.Connection))
                    {
                        query.SelectCommand.CommandTimeout = 120;

                        if (filterComputer)
                        {
                            query.SelectCommand.Parameters.AddWithValue("@computer", computerName);
                            query.SelectCommand.Parameters.AddWithValue("@prefix", prefix + "%");
                        }

                        if (filterReturnCode)
                        {
                            query.SelectCommand.Parameters.AddWithValue("@return_code", returnCode);
                        }

                        query.Fill(tmpTable);

                        foreach (DataRow row in tmpTable.Rows)
                        {
                            result.Add(new LISPackingError_MODEL
                            {
                                Part = row["part"].ToTypeString(),
                                Serial = row["serial"].ToTypeString(),
                                Status = row["status"].ToTypeString(),
                                Store_Location = row["store_location"].ToTypeString(),
                                Task = row["task"].ToTypeString(),
                                Last_Maint_Logon = row["last_maint_logon"].ToTypeString(),
                                Computer = row["computer"].ToTypeString(),
                                Return_Code = row["return_code"].ToTypeInteger(),
                                Description_Code = row["description_code"].ToTypeString(),
                                DateTested = row["date_tested"].ToTypeDateTIme()
                            });
                        }
                    }

                    return result;
                }
                catch (SqlException ex) when (ex.Number == 1205)
                {
                    retryCount--;
                    if (retryCount <= 0) throw;
                    System.Threading.Thread.Sleep(100);
                }
            }
        }





    }
}