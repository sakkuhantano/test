using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.IO;
using System.Collections;
using System.Data;
using System.Diagnostics;
using System.Data.SqlClient;
using System.Runtime.InteropServices;
using System.Security.Principal;
using System.Drawing;
using WAL;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using OfficeOpenXml.Drawing;

namespace UTL1.BRC
{
    public class PIP_T_H_Billing : WAL.BR.BRInteractionBase
    {
        #region " Main Functions "

        public PIP_T_H_Billing()
        {
            BillDate = PeriodeFrom = PeriodeThru = ARBillDate = GF.MinDate();
            BillNo = TenantID = CurrencyID = SuiteNo = IncomeCode = QuantityDesc = FreqDesc = SendNo = ARBillNo = UpdateUser = "";
        }

        public string _ExcelListingBIR(string v_TenantIDFrom = "",
                                     string v_TenantIDThru = "",
                                     string v_BillNoFrom = "",
                                     string v_BillNoThru = "",
                                     string v_Period = "",
                                     string v_UserID = "",   
                                     string v_BillDateFrom = "",
                                     string v_BillDateThru = "",
                                     string v_IsSend = null,
                                     string v_IncludeCancel = null,
                                     string v_Status = null,
                                     string v_OrderBy = "",
                                     string v_Judul1 = "",
                                     string v_Judul2 = "",
                                     string v_Judul3 = "") 
        {
            string v_FileName = "";
            try
            {
                SqlParameter[] _prm = new SqlParameter[] 
                {
                    new SqlParameter("@p_CompanyID", CompanyID),
                    new SqlParameter("@p_LocationID", LocationID),
                    new SqlParameter("@p_BillNoFrom", v_BillNoFrom),
                    new SqlParameter("@p_BillNoThru", v_BillNoThru),
                    new SqlParameter("@p_TenantIDFrom", v_TenantIDFrom),
                    new SqlParameter("@p_TenantIDThru", v_TenantIDThru),
                    new SqlParameter("@p_BillDateFrom", v_BillDateFrom),
                    new SqlParameter("@p_BillDateThru", v_BillDateThru),
                    new SqlParameter("@p_AsOfPeriod", v_Period),
                    new SqlParameter("@p_UserID", v_UserID),
                    new SqlParameter("@p_OrderBy", v_OrderBy),
                    new SqlParameter("@p_Flag", Flag),
                    new SqlParameter("@p_IncomeCode", IncomeCode),
                    new SqlParameter("@p_IsSend", v_IsSend),
                    new SqlParameter("@p_IncludeCancel", v_IncludeCancel),
                    new SqlParameter("@p_Status", v_Status)
                };
                using (var ocf = new WAL.BR.CF())
                {
                    DataView odv = new DataView(ocf.EQueryP("spUTLRpt_ListingBIR",
                                                _prm, true));
                    if (odv.Count > 0)
                    {
                        string V_FileType = "xlsx";
                        string V_Path_FolerView = (GF.Path_FolerView() + "\\" + UpdateUser);
                        string V_FileName = "[" + UpdateUser.ToUpper() + "]_UTL_ListingBIR_" + GF.DBSDatetime().ToString(GF.FormatDateTime2);
                        string V_FileNameType = V_FileName + "." + V_FileType;
                        string SheetName = "LISTING BIR";

                        if (Directory.Exists(V_Path_FolerView))
                            Directory.Delete(V_Path_FolerView, true);
                        Directory.CreateDirectory(V_Path_FolerView);

                        FileInfo newFile = new FileInfo((V_Path_FolerView + "\\" + V_FileNameType));
                        ExcelPackage pck = new ExcelPackage(newFile);
                        ExcelWorksheet wsSheet1 = pck.Workbook.Worksheets.Add(SheetName);

                        DataTable dt = odv.ToTable(false, "SeqNo", "BillNo", "BillDate", "ARBillNo", "InvoiceNo", "TenantID", "TenantName",
                                                          "SuiteNo", "IncomeCode", "IncomeDesc", "Description1",
                                                          "Description2", "Description3", "CurrencyID", "Amount", "VAT", "UpdateUser", "CompanyName", "BaseCurrency", "ForeignCurrency");
                        wsSheet1.Cells[1, 1].Value = dt.Rows[0]["CompanyName"];
                        string _baseCurr = dt.Rows[0]["BaseCurrency"] + "";
                        string _foreignCurr = dt.Rows[0]["ForeignCurrency"] + "";
                        wsSheet1.Cells[3, 1].Value = v_Judul1;
                        wsSheet1.Cells[4, 1].Value = v_Judul2;
                        wsSheet1.Cells[6, 1].Value = v_Judul3;

                        wsSheet1.Cells[1, 1, 1, 15].Merge = true;
                        wsSheet1.Cells[3, 1, 3, 15].Merge = true;
                        wsSheet1.Cells[4, 1, 4, 15].Merge = true;
                        wsSheet1.Cells[6, 1, 6, 15].Merge = true;
                        wsSheet1.Cells[1, 1, 7, 1].Style.Font.Name = "Arial";
                        wsSheet1.Cells[1, 1].Style.Font.Size = 14;
                        wsSheet1.Cells[1, 1, 7, 1].Style.Font.Bold = true;
                        wsSheet1.Cells[3, 1, 7, 1].Style.Font.Size = 12;

                        wsSheet1.Cells[9, 1].Value = "No.";
                        wsSheet1.Cells[9, 2].Value = "Bill No.";
                        wsSheet1.Cells[9, 3].Value = "Bill Date";
                        wsSheet1.Cells[9, 4].Value = "AR Bill No.";
                        wsSheet1.Cells[9, 5].Value = "Invoice No.";
                        wsSheet1.Cells[9, 6].Value = "Tenant ID";
                        wsSheet1.Cells[9, 7].Value = "Tenant Name";
                        wsSheet1.Cells[9, 8].Value = "Suite No.";
                        wsSheet1.Cells[9, 9].Value = "Income Code";
                        wsSheet1.Cells[9, 10].Value = "Income Description";
                        wsSheet1.Cells[9, 11].Value = "Description1";
                        wsSheet1.Cells[9, 12].Value = "Description2";
                        wsSheet1.Cells[9, 13].Value = "Description3";
                        wsSheet1.Cells[9, 14].Value = "Currency ID";
                        wsSheet1.Cells[9, 15].Value = "Amount";
                        wsSheet1.Cells[9, 16].Value = "%VAT";
                        wsSheet1.Cells[9, 17].Value = "User Sent";

                        wsSheet1.Cells[10, 1].LoadFromDataTable(dt, false);
                        int _lastRow = 10 + dt.Rows.Count - 1;
                        wsSheet1.Cells[_lastRow + 1, 11].Value = "T O T A L";
                        wsSheet1.Cells[_lastRow + 1, 11, _lastRow + 1, 13].Merge = true;
                        wsSheet1.Cells[_lastRow + 1, 14].Value = _baseCurr;
                        wsSheet1.Cells[_lastRow + 1, 15].Formula = "SUMIF(N10:N" + _lastRow.ToString() + ",N" + (_lastRow + 1).ToString() + ",O10:O" + _lastRow.ToString() + ")";
                        wsSheet1.Cells[_lastRow + 2, 11].Value = "T O T A L";
                        wsSheet1.Cells[_lastRow + 2, 11, _lastRow + 2, 13].Merge = true;
                        wsSheet1.Cells[_lastRow + 2, 14].Value = _foreignCurr;
                        wsSheet1.Cells[_lastRow + 2, 15].Formula = "SUMIF(N10:N" + _lastRow.ToString() + ",N" + (_lastRow + 2).ToString() + ",O10:O" + _lastRow.ToString() + ")";
                        wsSheet1.Cells[_lastRow + 1, 11, _lastRow + 2, 11].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;

                        wsSheet1.Cells[9, 1, _lastRow + 2, 17].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                        wsSheet1.Cells[9, 1, 9, 17].Style.Border.Bottom.Style = ExcelBorderStyle.Thin;
                        wsSheet1.Cells[_lastRow, 1, _lastRow, 17].Style.Border.Bottom.Style = ExcelBorderStyle.Thin;
                        wsSheet1.Cells[_lastRow + 1, 1, _lastRow + 2, 17].Style.Font.Bold = true;

                        wsSheet1.Cells[10, 15, _lastRow + 2, 15].Style.Numberformat.Format = GF.FormatCurrency2;
                        wsSheet1.Cells[10, 3, _lastRow, 3].Style.Numberformat.Format = GF.FormatDate;

                        wsSheet1.Cells.AutoFitColumns();
                        wsSheet1.DeleteColumn(18, 3);

                        wsSheet1.View.FreezePanes(10, 1);
                        wsSheet1.PrinterSettings.PaperSize = ePaperSize.Letter;
                        wsSheet1.PrinterSettings.Orientation = eOrientation.Portrait;
                        wsSheet1.PrinterSettings.Scale = 75;
                        wsSheet1.PrinterSettings.TopMargin = 0.15M;
                        wsSheet1.PrinterSettings.LeftMargin = 0.15M;
                        wsSheet1.PrinterSettings.RightMargin = 0.15M;
                        wsSheet1.PrinterSettings.BottomMargin = 0.15M;
                        wsSheet1.Workbook.CalcMode = ExcelCalcMode.Automatic;
                        // wsSheet1.Workbook.Worksheets(SheetName).Cells["A:Z").AutoFitColumns()
                        double _cwidth = 0.71;
                        wsSheet1.Column(1).Width = _cwidth + 4.1;
                        //wsSheet1.Column(4).Width = _cwidth + 46;
                        //wsSheet1.Column(5).Width = _cwidth + 46;
                        //wsSheet1.Column(9).Width = _cwidth + 17.43;
                        //wsSheet1.Column(10).Width = _cwidth + 17.43;
                        wsSheet1.View.ZoomScale = 80;
                        pck.Save();
                        v_FileName = V_FileNameType;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            return v_FileName;
        }
        public void _ExcelBillingSummaryTelephone(string v_FullPath,
                                                    string v_FullPathFileNameType,
                                                    string v_TenantIDFrom = "",
                                                    string v_TenantIDThru = "",
                                                    string v_PhoneNoFrom = "",
                                                    string v_PhoneNoThru = "",
                                                    string v_BillNoFrom = "",
                                                    string v_BillNoThru = "",
                                                    string v_Type = "",
                                                    string v_BillDateFrom = "",
                                                    string v_BillDateThru = "",
                                                    SqlConnection p_mainConnection = null,
                                                    SqlTransaction p_transaction = null)
        {
            SqlConnection _conn;
            SqlTransaction _trans;
            if (p_mainConnection == null)
            {
                _mainConnection.Open();
                _conn = _mainConnection;
                _trans = _transaction;
            }
            else
            {
                _conn = p_mainConnection;
                _trans = p_transaction;
            }
            try
            {
                SqlParameter[] _prm = new SqlParameter[] 
                {
                    new SqlParameter("@CompanyID", CompanyID),
                    new SqlParameter("@LocationID", LocationID),
                    new SqlParameter("@Period", BillDate),
                    new SqlParameter("@Type", v_Type),
                    new SqlParameter("@TenantIDFrom", v_TenantIDFrom),
                    new SqlParameter("@TenantIDThru", v_TenantIDThru),
                    new SqlParameter("@PhoneNoFrom", v_PhoneNoFrom),
                    new SqlParameter("@PhoneNoThru", v_PhoneNoThru),
                    new SqlParameter("@BillNoFrom", v_BillNoFrom),
                    new SqlParameter("@BillNoThru", v_BillNoThru),
                    new SqlParameter("@BillDateFrom", v_BillDateFrom),
                    new SqlParameter("@BillDateThru", v_BillDateThru),
                    new SqlParameter("@SendNo", SendNo)
                };
                using (var ocf = new WAL.BR.CF())
                {
                    DataView odv = new DataView(ocf.EQueryP("spUTLRpt_BillSummaryTlp",
                                                _prm, true, ref _conn, ref _trans));
                    if (odv.Count > 0)
                    {
                        odv.Sort = "BillNo ASC, TenantID ASC";
                        if (Directory.Exists(v_FullPath))
                            Directory.Delete(v_FullPath, true);
                        Directory.CreateDirectory(v_FullPath);

                        string SheetName = "SUMMARY TELEPHONE";
                        FileInfo newFile = new FileInfo(v_FullPathFileNameType);
                        ExcelPackage pck = new ExcelPackage(newFile);
                        ExcelWorksheet wsSheet1 = pck.Workbook.Worksheets.Add(SheetName);

                        DataTable dt = odv.ToTable();
                        string _companyName = dt.Rows[0]["CompanyName"] + "";
                        string V_PreparedBy = dt.Rows[0]["PreparedBy"] + "";
                        string V_AcknowledgedBy = dt.Rows[0]["AcknowledgedBy"] + "";
                        string V_ApprovedBy = dt.Rows[0]["ApprovedBy"] + "";

                        dt = odv.ToTable(false, "BillNo", "TenantID", "TenantName", "UnitNo", "PhoneNo", "Fee", "Local",
                                              "SLJJ", "International", "Airtime", "Japati", "SubTotal", "BeaAdmin", "VAT", "Total (Excl VAT)", "Total (Incl VAT)");

                        wsSheet1.Cells[1, 1].Value = _companyName;
                        wsSheet1.Cells[3, 1].Value = "BILLING SUMMARY TELEPHONE";

                        wsSheet1.Cells[5, 1].Value = "PERIOD : " + BillDate.ToString(GF.FormatYearMonth4);
                        if (SendNo != "")
                            wsSheet1.Cells[6, 1].Value = "SEND NO " + SendNo;

                        wsSheet1.Cells[1, 1, 1, 4].Merge = true;
                        wsSheet1.Cells[3, 1, 3, 4].Merge = true;
                        wsSheet1.Cells[5, 1, 5, 4].Merge = true;
                        wsSheet1.Cells[6, 1, 6, 4].Merge = true;
                        wsSheet1.Cells[1, 1, 7, 1].Style.Font.Name = "Arial";
                        wsSheet1.Cells[1, 1].Style.Font.Size = 14;
                        wsSheet1.Cells[1, 1, 7, 1].Style.Font.Bold = true;
                        wsSheet1.Cells[3, 1, 7, 1].Style.Font.Size = 12;

                        wsSheet1.Cells[8, 1].LoadFromDataTable(dt, true);
                        int _lastRow = 8 + dt.Rows.Count;
                        wsSheet1.Cells[_lastRow + 1, 3].Value = "TOTAL";
                        for (int i = 6; i <= 16; i++)
			            {
			                wsSheet1.Cells[_lastRow + 1, i].Formula = "SUM(" + GF.EPPLUS_NumberToColumnName(i) + "9:" + GF.EPPLUS_NumberToColumnName(i) + _lastRow.ToString() + ")";
			            }
                        wsSheet1.Cells[8, 1, 8, 16].Style.Border.Bottom.Style = ExcelBorderStyle.Thin;
                        wsSheet1.Cells[8, 1, 8, 16].Style.Border.Top.Style = ExcelBorderStyle.Thin;
                        wsSheet1.Cells[_lastRow, 1, _lastRow, 16].Style.Border.Bottom.Style = ExcelBorderStyle.Thin;
                        wsSheet1.Cells[_lastRow + 1, 1, _lastRow + 1, 16].Style.Font.Bold = true;
                        wsSheet1.Cells[9, 6, _lastRow + 1, 16].Style.Numberformat.Format = GF.FormatCurrency0;
                        wsSheet1.Cells[_lastRow + 1, 1, _lastRow + 1, 16].Style.Border.Bottom.Style = ExcelBorderStyle.Thin;

                        if (SendNo != "")
                        {
                            wsSheet1.Cells[_lastRow + 3, 3].Value = "PREPARED BY,";
                            wsSheet1.Cells[_lastRow + 3, 3].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                            wsSheet1.Cells[_lastRow + 8, 3].Value = V_PreparedBy;
                            wsSheet1.Cells[_lastRow + 8, 3].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                            wsSheet1.Cells[_lastRow + 3, 4].Value = "ACKNOWLEDGED BY,";
                            wsSheet1.Cells[_lastRow + 3, 4].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                            wsSheet1.Cells[_lastRow + 3, 4, _lastRow + 3, 7].Merge = true;
                            wsSheet1.Cells[_lastRow + 8, 4].Value = V_AcknowledgedBy;
                            wsSheet1.Cells[_lastRow + 8, 4].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                            wsSheet1.Cells[_lastRow + 8, 4, _lastRow + 8, 7].Merge = true;
                            wsSheet1.Cells[_lastRow + 3, 9].Value = "APPROVED BY,";
                            wsSheet1.Cells[_lastRow + 3, 9, _lastRow + 3, 12].Merge = true;
                            wsSheet1.Cells[_lastRow + 3, 9].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                            wsSheet1.Cells[_lastRow + 8, 9].Value = V_ApprovedBy;
                            wsSheet1.Cells[_lastRow + 8, 9, _lastRow + 8, 12].Merge = true;
                            wsSheet1.Cells[_lastRow + 8, 9].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                            wsSheet1.Cells[_lastRow + 3, 3, _lastRow + 3, 9].Style.Font.Bold = true;
                            wsSheet1.Cells[_lastRow + 8, 3, _lastRow + 8, 9].Style.Font.Bold = true;
                        }

                        wsSheet1.PrinterSettings.PaperSize = ePaperSize.Letter;
                        wsSheet1.PrinterSettings.Orientation = eOrientation.Portrait;
                        wsSheet1.PrinterSettings.Scale = 75;
                        wsSheet1.Workbook.CalcMode = ExcelCalcMode.Automatic;
                        wsSheet1.Workbook.Worksheets[SheetName].Cells["A:AA"].AutoFitColumns();
                        wsSheet1.View.ZoomScale = 80;
                        wsSheet1.View.FreezePanes(9, 1);
                        pck.Save();

                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            finally
            {
                if (p_mainConnection == null)
                    _mainConnection.Close();
            }
        }
        public void _ExcelMonthlyConsumption(string v_FullPath,
                                                string v_FullPathFileNameType,
                                                DateTime v_PeriodFrom,
                                                DateTime v_PeriodThru,
                                                decimal p_Indicator = 15,
                                                string v_TenantIDFrom = "",
                                                string v_TenantIDThru = "",
                                                string v_MeterNoFrom = "",
                                                string v_MeterNoThru = "",
                                                string v_UpdateUser = "",
                                                string v_ReportOptions = "",
                                                SqlConnection p_mainConnection = null,
                                                SqlTransaction p_transaction = null)
        {
            SqlConnection _conn;
            SqlTransaction _trans;
            if (p_mainConnection == null)
            {
                _mainConnection.Open();
                _conn = _mainConnection;
                _trans = _transaction;
            }
            else
            {
                _conn = p_mainConnection;
                _trans = p_transaction;
            }

            try
            {
                SqlParameter[] _prm = new SqlParameter[] 
                {
                    new SqlParameter("@CompanyID", CompanyID),
                    new SqlParameter("@LocationID", LocationID),
                    new SqlParameter("@PeriodFrom", v_PeriodFrom),
                    new SqlParameter("@PeriodThru", v_PeriodThru),
                    new SqlParameter("@IncomeCode", IncomeCode),
                    new SqlParameter("@TenantIDFrom", v_TenantIDFrom),
                    new SqlParameter("@TenantIDThru", v_TenantIDThru),
                    new SqlParameter("@MeterNoFrom", v_MeterNoFrom),
                    new SqlParameter("@MeterNoThru", v_MeterNoThru),
                    new SqlParameter("@UpdateUser", v_UpdateUser),
                    new SqlParameter("@ReportOptions", v_ReportOptions),
                    new SqlParameter("@SendNo", SendNo),
                    new SqlParameter("@PercentageIndicator", p_Indicator)
                };
                using (var ocf = new WAL.BR.CF())
                {
                    DataView odv = new DataView(ocf.EQueryP("spUTLRpt_MonthlyConsumption",
                                                _prm, true, ref _conn, ref _trans));
                    if (odv.Count > 0)
                    {
                        odv.Sort = "TenantID ASC,MeterNo ASC";
                        if (Directory.Exists(v_FullPath))
                            Directory.Delete(v_FullPath, true);
                        Directory.CreateDirectory(v_FullPath);

                        string SheetName = "MONTHLY CONSUMPTION";
                        FileInfo newFile = new FileInfo(v_FullPathFileNameType);
                        ExcelPackage pck = new ExcelPackage(newFile);
                        ExcelWorksheet wsSheet1 = pck.Workbook.Worksheets.Add(SheetName);

                        DataTable dt = odv.ToTable();
                        string _paramReport = dt.Rows[0]["ParamReport4"] + "";
                        string _companyName = dt.Rows[0]["CompanyName"] + "";
                        string V_PreparedBy = dt.Rows[0]["PreparedBy"] + "";
                        string V_AcknowledgedBy = dt.Rows[0]["AcknowledgedBy"] + "";
                        string V_ApprovedBy = dt.Rows[0]["ApprovedBy"] + "";

                        string[] _judulKolom;
                        int[] _kolomTotal;
                        if (IncomeCode == "ELC") 
                        {
                            dt = odv.ToTable(false, "Nomor", "MeterNo", "TenantID", "TenantName", "TradeName", "SuiteNo", "Floor",
                                                      "RateGroup", "Wattage", "MeterFactor", "Beginning1", "Ending1",
                                                      "Beginning2", "Ending2", "Usage1", "Usage2", "FeeMeter", "FeeUsage1", "FeeUsage2",
                                                      "FeeBPJU", "FeeAdmin", "TotalAmount", "TotalPrevious", "Usage1Previous", "Usage2Previous",
                                                      "Avg3Months", "Usage1Avg3Months", "Usage2Avg3Months", "Avg1Year", "Usage1Avg1Year", "Usage2Avg1Year",
                                                      "%Indicator", "BillNo", "ARBillNo", "InvoiceNo");
                            _judulKolom = new string[] {"No.", "Meter No.", "Tenant ID", "Tenant Name", "Trade Name", "Suite No", "Floor", 
                                                      "Rate Group", "Wattage", "Factor", "Beginning LWBP", "Ending LWBP", 
                                                      "Beginning WBP", "Ending WBP", "Usage LWBP", "Usage WBP", "Biaya Beban", "Biaya1", "Biaya2", 
                                                      "BPJU", "Admin Fee", "Total Amount", "Total Previous", "Usage LWBP", "Usage WBP", 
                                                      "Avg 3 Months", "Usage LWBP", "Usage WBP", "Avg 1 Year", "Usage LWBP", "Usage WBP", "Percentage", "BillNo", "ARBillNo", "InvoiceNo"};
                            _kolomTotal = new int[] {9, 17, 18, 19, 20, 21, 22, 23, 26, 29};
                        }
                        else if (IncomeCode == "AIR")
                        {
                            dt = odv.ToTable(false, "Nomor", "MeterNo", "TenantID", "TenantName", "TradeName", "SuiteNo", "Floor", 
                                                      "RateGroup", "PipeSize", "MeterFactor", "Beginning", "Ending",
                                                      "Usage", "FeeMeter", "FeeMaintenance", "FeeAdmin", "TotalAmount", "TotalPrevious", "%Indicator", "Avg3Months", "Avg1Year", "BillNo", "ARBillNo", "InvoiceNo");
                            _judulKolom = new string[] {"No.", "Meter No.", "Tenant ID", "Tenant Name", "Trade Name", "Suite No", "Floor", 
                                                      "Rate Group", "Pipe Size", "Factor", "Beginning", "Ending", 
                                                      "Usage", "Biaya Beban", "Biaya Pemeliharaan", "Admin Fee", "Total Amount", "Total Previous", "Percentage", "Avg 3 Months", "Avg 1 Year", "BillNo", "ARBillNo", "InvoiceNo"};
                            _kolomTotal = new int[] {14, 15, 16, 17, 18};
                        }
                        else 
                        {
                            dt = odv.ToTable(false, "Nomor", "MeterNo", "TenantID", "TenantName", "TradeName", "SuiteNo", "Floor", 
                                                      "MeterFactor", "Beginning", "Ending",
                                                      "Usage", "TotalAmount", "TotalPrevious", "%Indicator", "Avg3Months", "Avg1Year", "BillNo", "ARBillNo", "InvoiceNo");
                            _judulKolom = new string[] {"No.", "Meter No.", "Tenant ID", "Tenant Name", "Trade Name", "Suite No", "Floor", 
                                                      "Factor", "Beginning", "Ending", 
                                                      "Usage", "Total Amount", "Total Previous", "Percentage", "Avg 3 Months", "Avg 1 Year", "BillNo", "ARBillNo", "InvoiceNo"};
                            _kolomTotal = new int[] {12, 13};
                        }

                        wsSheet1.Cells[1, 1].Value = _companyName;
                        wsSheet1.Cells[3, 1].Value = (IncomeCode == "ELC" ? "ELECTRICITY" : (IncomeCode == "AIR" ? "WATER" : "GAS")) + " MONTHLY CONSUMPTION";
                        if (v_PeriodFrom == v_PeriodThru)
                            wsSheet1.Cells[5, 1].Value = "AS OF " + v_PeriodFrom.ToString(GF.FormatYearMonth4);
                        else
                            wsSheet1.Cells[5, 1].Value = "PERIOD : " + v_PeriodFrom.ToString(GF.FormatYearMonth4) + " - " + v_PeriodThru.ToString(GF.FormatYearMonth4);
                        wsSheet1.Cells[6, 1].Value = _paramReport;
                        if (SendNo != "")
                            wsSheet1.Cells[7, 1].Value = "SEND NO. " + SendNo;

                        wsSheet1.Cells[1, 1, 1, 4].Merge = true;
                        wsSheet1.Cells[3, 1, 3, 4].Merge = true;
                        wsSheet1.Cells[5, 1, 5, 4].Merge = true;
                        wsSheet1.Cells[6, 1, 6, 4].Merge = true;
                        wsSheet1.Cells[1, 1, 7, 1].Style.Font.Name = "Arial";
                        wsSheet1.Cells[1, 1].Style.Font.Size = 14;
                        wsSheet1.Cells[1, 1, 7, 1].Style.Font.Bold = true;
                        wsSheet1.Cells[3, 1, 7, 1].Style.Font.Size = 12;

                        for (int i = 0; i <= _judulKolom.Length - 1; i++)
			            {
			                wsSheet1.Cells[10, i + 1].Value = _judulKolom[i];
			            }
                        if (IncomeCode == "ELC")
                        {
                            wsSheet1.Cells[9, 23].Value = "PREVIOUS MONTH";
                            wsSheet1.Cells[9, 23, 9, 25].Merge = true;
                            wsSheet1.Cells[9, 26].Value = "AVERAGE 3 MONTHS";
                            wsSheet1.Cells[9, 26, 9, 28].Merge = true;
                            wsSheet1.Cells[9, 26].Style.Border.Left.Style = ExcelBorderStyle.Thin;
                            wsSheet1.Cells[9, 29].Value = "AVERAGE 1 YEAR";
                            wsSheet1.Cells[9, 29, 9, 31].Merge = true;
                            wsSheet1.Cells[9, 29].Style.Border.Left.Style = ExcelBorderStyle.Thin;
                            wsSheet1.Cells[9, 23, 9, 31].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                            wsSheet1.Cells[9, 23, 9, 31].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                        }
                        wsSheet1.Cells[11, 1].LoadFromDataTable(dt, false);
                        for (int i = 0; i <= dt.Rows.Count - 1; i++)
	                    {
                            if (Math.Abs(GF.GetDecimal(dt.Rows[i]["%Indicator"])).CompareTo(p_Indicator) >= 0)
                            {
                                wsSheet1.Cells[11 + i, 1, 11 + i, _judulKolom.Length].Style.Fill.PatternType = ExcelFillStyle.Solid;
                                wsSheet1.Cells[11 + i, 1, 11 + i, _judulKolom.Length].Style.Fill.BackgroundColor.SetColor(Color.Aqua);
                            }
                            wsSheet1.Cells[11 + i, _judulKolom.Length - 1, 11 + i, _judulKolom.Length].Style.Numberformat.Format = GF.FormatCurrency2;
	                    }
                        int _lastRow = 11 + dt.Rows.Count - 1;
                        wsSheet1.Cells[10, 1, 10, _judulKolom.Length].Style.Border.Bottom.Style = ExcelBorderStyle.Thin;
                        wsSheet1.Cells[10, 1, 10, _judulKolom.Length].Style.Border.Top.Style = ExcelBorderStyle.Thin;
                        wsSheet1.Cells[_lastRow, 1, _lastRow, _judulKolom.Length].Style.Border.Bottom.Style = ExcelBorderStyle.Thin;
                        for (int i = 0; i <= _kolomTotal.Length - 1; i++)
			            {
                            wsSheet1.Cells[_lastRow + 1, _kolomTotal[i]].Formula = "SUM(" + GF.EPPLUS_NumberToColumnName(_kolomTotal[i]) + "11:" + GF.EPPLUS_NumberToColumnName(_kolomTotal[i]) + _lastRow + ")";
                            wsSheet1.Cells[11, _kolomTotal[i], _lastRow + 1, _kolomTotal[i]].Style.Numberformat.Format = GF.FormatCurrency2;
                            wsSheet1.Cells[11, _kolomTotal[i], _lastRow + 1, _kolomTotal[i]].Style.Font.Bold = true;
			            }
                        wsSheet1.Cells[_lastRow + 1, 4].Value = "TOTAL";
                        wsSheet1.Cells[_lastRow + 1, 4].Style.Font.Bold = true;
                        wsSheet1.Cells[_lastRow + 1, 1, _lastRow + 1, _judulKolom.Length].Style.Border.Bottom.Style = ExcelBorderStyle.Thin;

                        if (SendNo != "" || v_PeriodFrom == v_PeriodThru)
                        {
                            wsSheet1.Cells[_lastRow + 3, 4].Value = "PREPARED BY,";
                            wsSheet1.Cells[_lastRow + 3, 4].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                            wsSheet1.Cells[_lastRow + 8, 4].Value = V_PreparedBy;
                            wsSheet1.Cells[_lastRow + 8, 4].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                            wsSheet1.Cells[_lastRow + 3, 5].Value = "ACKNOWLEDGED BY,";
                            wsSheet1.Cells[_lastRow + 3, 5].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                            wsSheet1.Cells[_lastRow + 8, 5].Value = V_AcknowledgedBy;
                            wsSheet1.Cells[_lastRow + 8, 5].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                            wsSheet1.Cells[_lastRow + 3, 7].Value = "APPROVED BY,";
                            wsSheet1.Cells[_lastRow + 3, 7, _lastRow + 3, 10].Merge = true;
                            wsSheet1.Cells[_lastRow + 3, 7].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                            wsSheet1.Cells[_lastRow + 8, 7].Value = V_ApprovedBy;
                            wsSheet1.Cells[_lastRow + 8, 7, _lastRow + 8, 10].Merge = true;
                            wsSheet1.Cells[_lastRow + 8, 7].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                            wsSheet1.Cells[_lastRow + 3, 4, _lastRow + 3, 10].Style.Font.Bold = true;
                            wsSheet1.Cells[_lastRow + 8, 4, _lastRow + 8, 10].Style.Font.Bold = true;
                        }

                        wsSheet1.PrinterSettings.PaperSize = ePaperSize.Letter;
                        wsSheet1.PrinterSettings.Orientation = eOrientation.Portrait;
                        wsSheet1.PrinterSettings.Scale = 75;
                        wsSheet1.Workbook.CalcMode = ExcelCalcMode.Automatic;
                        wsSheet1.Workbook.Worksheets[SheetName].Cells["A:AF"].AutoFitColumns();
                        wsSheet1.View.ZoomScale = 80;
                        pck.Save();

                    }
                }
            }
            catch (Exception ex) 
            {
                throw new Exception(ex.Message);
            }
            finally
            {
                if (p_mainConnection == null)
                    _mainConnection.Close();
            }

        }
        protected void _ExcelUtilitiesLumpsum(string v_FullPathFileNameType, 
                                  string v_SendNo, 
                                  string v_NotifEmail, 
                                  SqlConnection _conn, SqlTransaction _trans)
        {
            using (var ocf=new WAL.BR.CF())
            {
                SqlParameter[] _prm = new SqlParameter[] 
                {
                    new SqlParameter("@p_Tipe", "8"),
                    new SqlParameter("@p_CompanyID", CompanyID),
                    new SqlParameter("@p_LocationID", LocationID),
                    new SqlParameter("@p_SendNo", v_SendNo), 
                    new SqlParameter("@p_NotifEmail", v_NotifEmail),
                    new SqlParameter("@p_UpdateUser", UpdateUser)
                };
                DataView odv = new DataView(ocf.EQueryP("spUTL_M_ChargesLumpsum_Update",
                                            _prm, true, ref _conn, ref _trans));
                if (odv.Count > 0)
                {
                    FileInfo newFile = new FileInfo(v_FullPathFileNameType);
                    ExcelPackage pck = new ExcelPackage(newFile);
                    ExcelWorksheet wsSheet1 = pck.Workbook.Worksheets.Add("LISTING BILLING LUMPSUM");
                    wsSheet1.Cells[1, 1].Value = Convert.ToString(odv[0]["CompanyName"]);
                    wsSheet1.Cells[2, 1].Value = "LISTING BILLING LUMPSUM";
                    wsSheet1.Cells[4, 1].Value = "Period : " + Convert.ToDateTime(odv[0]["Period"]).ToString(GF.FormatYearMonth2);

                    DataTable dt = odv.ToTable();
                    int _tKolom = dt.Columns.Count;
                    wsSheet1.Cells[6, 1].LoadFromDataTable(dt, true);
                    int _lastRow = 6 + dt.Rows.Count;
                    wsSheet1.DeleteColumn(12, 2);
                    wsSheet1.Cells[1, 1, 2, 1].Style.Font.Size = 14;
                    wsSheet1.Cells[1, 1, 1, 10].Merge = true;
                    wsSheet1.Cells[2, 1, 2, 10].Merge = true;
                    wsSheet1.Cells[4, 1, 4, 10].Merge = true;
                    wsSheet1.Cells[1, 1, 4, 1].Style.Font.Bold = true;
                    wsSheet1.Cells[1, 1, _lastRow + 1, dt.Columns.Count].Style.Font.Name = "Arial";
                    wsSheet1.Cells[5, 1, _lastRow + 1, dt.Columns.Count].Style.Font.Size = 12;
                    wsSheet1.Cells[6, 1, 6, dt.Columns.Count - 2].Style.Font.Bold = true;
                    wsSheet1.Cells[6, 1, 6, dt.Columns.Count - 2].Style.Border.Bottom.Style = ExcelBorderStyle.Thin;
                    wsSheet1.Cells[6, 1, _lastRow + 1, dt.Columns.Count - 2].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                    wsSheet1.Cells[7, 3, _lastRow, 3].Style.Numberformat.Format = GF.FormatDate;
                    wsSheet1.Cells[_lastRow + 1, 5].Value = "TOTAL";
                    wsSheet1.Cells[_lastRow + 1, 10].Formula = "SUM(" + GF.EPPLUS_NumberToColumnName(10) + "7:" + GF.EPPLUS_NumberToColumnName(10) + _lastRow + ")";
                    wsSheet1.Cells[_lastRow, 1, _lastRow, dt.Columns.Count - 2].Style.Border.Bottom.Style = ExcelBorderStyle.Thin;
                    wsSheet1.Cells[7, 10, _lastRow + 1, 10].Style.Numberformat.Format = GF.FormatCurrency0;
                    wsSheet1.PrinterSettings.PaperSize = ePaperSize.Letter;
                    wsSheet1.PrinterSettings.Orientation = eOrientation.Portrait;
                    wsSheet1.PrinterSettings.Scale = 75;
                    wsSheet1.PrinterSettings.TopMargin = 0.15M;
                    wsSheet1.PrinterSettings.LeftMargin = 0.15M;
                    wsSheet1.PrinterSettings.RightMargin = 0.15M;
                    wsSheet1.PrinterSettings.BottomMargin = 0.15M;
                    wsSheet1.Workbook.CalcMode = ExcelCalcMode.Automatic;
                    wsSheet1.Cells["A:AZ"].AutoFitColumns();
                    wsSheet1.View.ZoomScale = 80;
                    pck.Save();

                }
            }





        }
        public DataTable SelectOneDetailByKeyHD()
        {
            SqlCommand cmdToExecute = new SqlCommand();
            cmdToExecute.CommandText = "SELECT top 1 * FROM PIP_T_D_Billing WHERE KeyHD = @KeyHD AND SeqNo = @SeqNo";
            cmdToExecute.CommandType = CommandType.Text;
            DataTable toReturn = new DataTable("PIP_T_H_SII");
            SqlDataAdapter adapter = new SqlDataAdapter(cmdToExecute);

            // // Use base class' connection object                
            cmdToExecute.Connection = _mainConnection;

            try
            {
                cmdToExecute.Parameters.AddWithValue("@KeyHD", KeyHD);
                cmdToExecute.Parameters.AddWithValue("@SeqNo", SeqNo);

                // // Open connection.                
                _mainConnection.Open();

                // // Execute query.                
                adapter.Fill(toReturn);

                if (toReturn.Rows.Count > 0)
                {
                    SeqNo = Convert.ToInt32(toReturn.Rows[0]["SeqNo"]);
                    SuiteNo = Convert.ToString(toReturn.Rows[0]["SuiteNo"]);
                    IncomeCode = Convert.ToString(toReturn.Rows[0]["IncomeCode"]);
                    Quantity = Convert.ToDecimal(toReturn.Rows[0]["Quantity"]);
                    QuantityDesc = Convert.ToString(toReturn.Rows[0]["QuantityDesc"]);
                    Freq = Convert.ToDecimal(toReturn.Rows[0]["Freq"]);
                    FreqDesc = Convert.ToString(toReturn.Rows[0]["FreqDesc"]);
                    Price = Convert.ToDecimal(toReturn.Rows[0]["Price"]);
                    VAT = Convert.ToDecimal(toReturn.Rows[0]["VAT"]);
                    Amount = Convert.ToDecimal(toReturn.Rows[0]["Amount"]);
                    PeriodeFrom = Convert.ToDateTime(toReturn.Rows[0]["PeriodeFrom"]);
                    PeriodeThru = Convert.ToDateTime(toReturn.Rows[0]["PeriodeThru"]);
                    Description1 = Convert.ToString(toReturn.Rows[0]["Description1"]);
                    Description2 = Convert.ToString(toReturn.Rows[0]["Description2"]);
                    Description3 = Convert.ToString(toReturn.Rows[0]["Description3"]);
                }

                return toReturn;
            }
            catch (Exception ex)
            {
                // // some error occured. Bubble it to caller and encapsulate Exception object                
                throw new Exception(ex.Message);
            }
            finally
            {
                // // Close connection.                
                _mainConnection.Close();
                cmdToExecute.Dispose();
                adapter.Dispose();
            }
        }
        public DataTable SelectOneByKeyHD()
        {
            SqlCommand cmdToExecute = new SqlCommand();
            cmdToExecute.CommandText = "SELECT top 1 * FROM PIP_T_H_Billing WHERE KeyHD = @KeyHD";
            cmdToExecute.CommandType = CommandType.Text;
            DataTable toReturn = new DataTable("PIP_T_H_SII");
            SqlDataAdapter adapter = new SqlDataAdapter(cmdToExecute);

            // // Use base class' connection object                
            cmdToExecute.Connection = _mainConnection;

            try
            {
                cmdToExecute.Parameters.AddWithValue("@KeyHD", KeyHD);

                // // Open connection.                
                _mainConnection.Open();

                // // Execute query.                
                adapter.Fill(toReturn);

                if (toReturn.Rows.Count > 0)
                {
                    KeyHD = Convert.ToInt32(toReturn.Rows[0]["KeyHD"]);
                    CompanyID = Convert.ToString(toReturn.Rows[0]["CompanyID"]);
                    LocationID = Convert.ToString(toReturn.Rows[0]["LocationID"]);
                    BillNo = Convert.ToString(toReturn.Rows[0]["BillNo"]);
                    BillDate = Convert.ToDateTime(toReturn.Rows[0]["BillDate"]);
                    TenantID = Convert.ToString(toReturn.Rows[0]["TenantID"]);
                    CurrencyID = Convert.ToString(toReturn.Rows[0]["CurrencyID"]);
                    IsLumpsum = Convert.ToBoolean(toReturn.Rows[0]["isLumpsum"]);
                    Flag = Convert.ToString(toReturn.Rows[0]["Flag"]);
                    UpdateDate = Convert.ToDateTime(toReturn.Rows[0]["UpdateDate"]);
                }

                return toReturn;
            }
            catch (Exception ex)
            {
                // // some error occured. Bubble it to caller and encapsulate Exception object                
                throw new Exception(ex.Message);
            }
            finally
            {
                // // Close connection.                
                _mainConnection.Close();
                cmdToExecute.Dispose();
                adapter.Dispose();
            }
        }
        public DataTable SelectSLBillNo(string MaxRecord, string Condition)
        {
            SqlCommand cmdToExecute = new SqlCommand();
            if (UpdateUser == "")
            {
                cmdToExecute.CommandText = "SELECT TOP " + MaxRecord + " hs.BillNo as [Bill No], Convert(varchar(10), hs.[BillDate], 105) AS [BillingDate], " +
                                           "hs.TenantID, gi.TradeName, gi.TenantName, hs.CurrencyID  " +
                                           "FROM PIP_T_H_Billing hs JOIN THD_M_GeneralInformation gi ON gi.CompanyID = hs.CompanyID AND gi.LocationID = hs.LocationID AND gi.TenantID = hs.TenantID " +
                                           "WHERE hs.CompanyID = @CompanyID AND hs.IsActive=1 AND hs.LocationID = @LocationID " +
                                            (Condition != string.Empty ? "and " + Condition : "") +
                                           " Order by hs.billdate desc, hs.BillNo Desc ";
            }
            else 
            {
                cmdToExecute.CommandText = "SELECT TOP " + MaxRecord + " hs.BillNo as [Bill No], Convert(varchar(10), hs.[BillDate], 105) AS [BillingDate], " +
                                           "hs.TenantID, gi.TradeName, gi.TenantName, hs.CurrencyID  " +
                                           "FROM PIP_T_H_Billing hs JOIN THD_M_GeneralInformation gi ON gi.CompanyID = hs.CompanyID AND gi.LocationID = hs.LocationID AND gi.TenantID = hs.TenantID " +
                                           "CROSS JOIN M_HRD_Employee mhe " +
                                           "WHERE hs.CompanyID = @CompanyID AND hs.IsActive=1 AND hs.LocationID = @LocationID AND mhe.EmployeeID=@UpdateUser " +
                                           "AND (EXISTS (SELECT * FROM SysWebUserUserGroup swg WHERE swg.UserID=@UpdateUser AND swg.UserGroupID='administrator') " +
                                           "OR EXISTS (SELECT * FROM PIP_T_H_Billing hs1 JOIN M_HRD_Employee mhe1 ON mhe1.EmployeeID=hs1.EntryUser " +
                                           "AND mhe1.ProfitCenterNo=mhe.ProfitCenterNo AND hs1.flag=hs.flag)) " +
                                            (Condition != string.Empty ? "and " + Condition : "") +
                                            " Order by hs.billdate desc, hs.BillNo Desc ";
            }
            cmdToExecute.CommandType = CommandType.Text;

            DataTable toReturn = new DataTable("PIP_T_H_SII");
            SqlDataAdapter adapter = new SqlDataAdapter(cmdToExecute);

            cmdToExecute.Connection = _mainConnection;

            try
            {
                cmdToExecute.Parameters.AddWithValue("@CompanyID", CompanyID);
                cmdToExecute.Parameters.AddWithValue("@LocationID", LocationID);
                cmdToExecute.Parameters.AddWithValue("@UpdateUser", UpdateUser);

                _mainConnection.Open();

                adapter.Fill(toReturn);

                return toReturn;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            finally
            {
                _mainConnection.Close();
                cmdToExecute.Dispose();
                adapter.Dispose();
            }
        }
        public DataTable SelectOneCompLocBillNo(RecStatus recStatus = RecStatus.Current, SqlConnection p_mainConnection = null, SqlTransaction p_transaction = null)
        {
            SqlCommand cmdToExecute = new SqlCommand();
            cmdToExecute.CommandText = "SELECT top 1 * FROM AR_T_H_Billing WHERE Cancel='N' and BillNo = @BillNo and CompanyID = @CompanyID and LocationID = @LocationID ";
            cmdToExecute.CommandType = CommandType.Text;
            DataTable toReturn = new DataTable("AR_T_H_Billing");
            SqlDataAdapter adapter = new SqlDataAdapter(cmdToExecute);

            // // Use base class' connection object                
            SqlConnection _conn;
            SqlTransaction _trans;
            if (p_mainConnection == null)
            {
                _mainConnection.Open();
                _conn = _mainConnection;
                _trans = _transaction;
            }
            else
            {
                _conn = p_mainConnection;
                _trans = p_transaction;
            }

            try
            {
                cmdToExecute.Connection = _conn;
                cmdToExecute.Transaction = _trans;

                cmdToExecute.Parameters.AddWithValue("@BillNo", ARBillNo);
                cmdToExecute.Parameters.AddWithValue("@CompanyID", CompanyID);
                cmdToExecute.Parameters.AddWithValue("@LocationID", LocationID);

                // // Execute query.                
                adapter.Fill(toReturn);

                if (toReturn.Rows.Count > 0)
                {
                    KeyHDAR = Convert.ToInt32(toReturn.Rows[0]["KeyHD"]);
                    CompanyID = Convert.ToString(toReturn.Rows[0]["CompanyID"]);
                    LocationID = Convert.ToString(toReturn.Rows[0]["LocationID"]);
                    ARBillNo = Convert.ToString(toReturn.Rows[0]["BillNo"]);
                    ARBillDate = (DateTime)toReturn.Rows[0]["BillDate"];
                    TenantID = Convert.ToString(toReturn.Rows[0]["TenantID"]);
                    CurrencyID = Convert.ToString(toReturn.Rows[0]["CurrencyID"]);
                    SendNo = Convert.ToString(toReturn.Rows[0]["SendNo"]);
                    Flag = Convert.ToString(toReturn.Rows[0]["Flag"]);
                    UpdateUser = Convert.ToString(toReturn.Rows[0]["UpdateUser"]);
                    UpdateDate = (DateTime)toReturn.Rows[0]["UpdateDate"];
                }

                return toReturn;
            }
            catch (Exception ex)
            {
                // // some error occured. Bubble it to caller and encapsulate Exception object                
                throw new Exception(ex.Message);
            }
            finally
            {
                // // Close connection.                
                if (p_mainConnection == null)
                    _mainConnection.Close();
                cmdToExecute.Dispose();
                adapter.Dispose();
            }
        }
        #endregion

        #region " Custom Functions "
        public string spUTL_M_ChargesLumpsum_ApproveVoid(string p_UserType, bool p_IsApproved,
                                                     string p_Remark,
                                                     DateTime p_BillDate, string p_SendNo = "", DataTable p_dt = null )
        {
            string V_retval = "Process Failed.";

            _mainConnection.Open();
            Begintrans();

            try
            {
                //p_BillDate = GF.MinDate();

                List<SqlParameter> _prms = new List<SqlParameter>();
                _prms.Add(new SqlParameter("@p_Tipe", "7"));
                _prms.Add(new SqlParameter("@p_AppID", PB.AppID));
                _prms.Add(new SqlParameter("@p_CompanyID", CompanyID));
                _prms.Add(new SqlParameter("@p_LocationID", LocationID));
                _prms.Add(new SqlParameter("@p_UserType", p_UserType));
                _prms.Add(new SqlParameter("@p_IsApproved", p_IsApproved));
                _prms.Add(new SqlParameter("@p_ReasonDisapproved", p_Remark));
                _prms.Add(new SqlParameter("@p_UrlBase", PB.UrlBase));
                _prms.Add(new SqlParameter("@p_LastProcessDate", p_BillDate));
                _prms.Add(new SqlParameter("@p_SendNo", p_SendNo));
                _prms.Add(new SqlParameter("@p_UpdateUser", UpdateUser));
                if (p_dt != null)
                    _prms.Add(new SqlParameter("@p_dt", p_dt));

                using (var ocf = new WAL.BR.CF())
                {
                    DataView odv = new DataView(ocf.EQueryP("spUTL_M_ChargesLumpsum_Update",
                                                _prms.ToArray(), true, ref _mainConnection, ref _transaction));

                    try
                    {
                        V_retval = Convert.ToString(odv[0]["ErrMsg"]);
                        SendNo = odv[0]["SendNo"] + "";
                        BillDate = Convert.ToDateTime(odv[0]["BillDate"]);
                    }
                    catch (Exception ex)
                    {
                        V_retval = "";
                    }

                    if (V_retval == "")
                    {
                        if (odv.Count > 0)
                        {
                            p_BillDate = Convert.ToDateTime(odv[0]["BillDate"]);
                            string V_Path_FolerView = GF.Path_FolerView() + "\\UTL\\TENANTLUMPSUM\\" + CompanyID + "_" + LocationID + "\\" + odv[0]["EmployeeID"].ToString();
                            if (odv[0]["ApprovedInfoID"].ToString() != "" && odv[0]["DisapprovedInfoID"].ToString() != "")
                            {
                                try
                                {
                                    if (Directory.Exists(V_Path_FolerView))
                                        Directory.Delete(V_Path_FolerView, true);
                                }
                                catch (Exception) { }
                                Directory.CreateDirectory(V_Path_FolerView);
                                for (int i = 0; i <= 1; i++)
                                {
                                    //string V_FileName = "[Page]_" + CompanyID + "_" + LocationID + "_" + Convert.ToDateTime(odv[0]["BillDate"]).ToString(GF.FormatDate4) + "_" + i + "_" + DateTime.Now.AddDays(14).ToString(GF.FormatDateTime2);
                                    string V_FileName = "", V_Token = "";
                                    if (i == 0)
                                    {
                                        V_FileName = "[Page]_" + CompanyID + "_" + LocationID + "_" + odv[0]["EmployeeID"] + "_" + odv[0]["DisapprovedInfoID"];
                                        V_Token = odv[0]["DisapproveInfoToken"] + "";
                                    }
                                    else
                                    {
                                        V_FileName = "[Page]_" + CompanyID + "_" + LocationID + "_" + odv[0]["EmployeeID"] + "_" + odv[0]["ApprovedInfoID"];
                                        V_Token = odv[0]["ApproveInfoToken"] + "";
                                    }

                                    string V_FileNameType = V_Path_FolerView + "\\" + V_FileName + "." + "txt";
                                    using (StreamWriter sw = File.CreateText(V_FileNameType))
                                    {
                                        sw.Write(V_Token);
                                        sw.Flush();
                                        sw.Close();
                                    }

                                }
                            }

                            //string[] _attachmentFile = new string[0];
                            //string V_Path_FolerView_1 = (GF.Path_FolerView() + "\\" + UpdateUser);
                            //try
                            //{
                            //    if (Directory.Exists(V_Path_FolerView_1))
                            //        Directory.Delete(V_Path_FolerView_1, true);
                            //    Directory.CreateDirectory(V_Path_FolerView_1);
                            //}
                            //catch (Exception) { }
                            string _attachmentFile = "", V_NotifEmail = "1", V_Path_FolerView_1 = "";
                            for (int i = 0; i <= odv.Count - 1; i++)
                            {
                                if (V_NotifEmail != odv[i]["NotifEmail"].ToString())
                                    _attachmentFile = "";
                                string[] V_From_EmailAddress = Convert.ToString(odv[i]["From_EmailAddress"]).Split(';');
                                for (int j = 0; j <= V_From_EmailAddress.Count() - 1; j++)
                                {
                                    if (!GF.isValidEmail(V_From_EmailAddress[j]))
                                    {
                                        throw new Exception("From_EmailAddres Is Not Valid.(" + V_From_EmailAddress[j] + ")");
                                    }
                                }

                                string[] V_To_EmailAddress = Convert.ToString(odv[i]["To_EmailAddress"]).Split(';');
                                for (int j = 0; j <= V_To_EmailAddress.Count() - 1; j++)
                                {
                                    if (!GF.isValidEmail(V_To_EmailAddress[j]))
                                    {
                                        throw new Exception("To_EmailAddres Is Not Valid.(" + V_To_EmailAddress[j] + ")");
                                    }
                                }

                                if (Convert.ToString(odv[i]["CC_EmailAddress"]) != "")
                                {
                                    string[] V_CC_EmailAddress = Convert.ToString(odv[i]["CC_EmailAddress"]).Split(';');
                                    for (int j = 0; j <= V_CC_EmailAddress.Count() - 1; j++)
                                    {
                                        if (!GF.isValidEmail(V_CC_EmailAddress[j]))
                                        {
                                            throw new Exception("CC_EmailAddres Is Not Valid.(" + V_CC_EmailAddress[j] + ")");
                                        }
                                    }
                                }

                                if (Convert.ToString(odv[i]["BCC_EmailAddress"]) != "")
                                {
                                    string[] V_BCC_EmailAddress = Convert.ToString(odv[i]["BCC_EmailAddress"]).Split(';');
                                    for (int j = 0; j <= V_BCC_EmailAddress.Count() - 1; j++)
                                    {
                                        if (!GF.isValidEmail(V_BCC_EmailAddress[j]))
                                        {
                                            throw new Exception("BCC_EmailAddress Is Not Valid.(" + V_BCC_EmailAddress[j] + ")");
                                        }
                                    }
                                }

                                //Array.Resize(ref _attachmentFile, _attachmentFile.Length + 1);
                                if (odv[i]["TipeEmail"].ToString() == "R" || 
                                        (odv[i]["TipeEmail"].ToString() == "N" &&
                                        V_NotifEmail != odv[i]["NotifEmail"].ToString() &&
                                            (odv[i]["NotifEmail"].ToString() != "" || 
                                            Convert.ToBoolean(odv[i]["FinalApproved"])
                                            )
                                        )
                                    )
                                {
                                    V_NotifEmail = odv[i]["NotifEmail"].ToString();
                                    V_Path_FolerView_1 = (GF.Path_FolerView() + "\\" + UpdateUser);
                                    try
                                    {
                                        if (Directory.Exists(V_Path_FolerView_1))
                                            Directory.Delete(V_Path_FolerView_1, true);
                                        Directory.CreateDirectory(V_Path_FolerView_1);
                                    }
                                    catch (Exception) { }

                                    //_attachmentFile[i] = CompanyID + LocationID + Convert.ToDateTime(odv[i]["BillDate"]).ToString(GF.FormatDate4) + i + ".xlsx";
                                    _attachmentFile = CompanyID + LocationID + p_SendNo + ".xlsx";
                                    _ExcelUtilitiesLumpsum(V_Path_FolerView_1 + "\\" + _attachmentFile,
                                           odv[i]["SendNo"] + "",
                                           V_NotifEmail, _mainConnection, _transaction);
                                }
                                //else
                                //    //_attachmentFile[i] = "";
                                //    _attachmentFile = "";

                                if (!GF.SendEmail(Convert.ToString(odv[i]["From_EmailAddress"]),
                                                  Convert.ToString(odv[i]["From_Name"]),
                                                  Convert.ToString(odv[i]["To_EmailAddress"]),
                                                  Convert.ToString(odv[i]["SubjectEmail"]),
                                                  Convert.ToString(odv[i]["BodyEmail"]),
                                                  Convert.ToString(odv[i]["CC_EmailAddress"]),
                                                  Convert.ToString(odv[i]["BCC_EmailAddress"]),
                                                  _attachmentFile,
                                                  (_attachmentFile != "" ? (V_Path_FolerView_1 + "\\" + _attachmentFile) : ""))) 
                                {
                                    //if (_attachmentFile[i] != "")
                                    if (_attachmentFile != "")
                                        //File.Delete(V_Path_FolerView_1 + "\\" + _attachmentFile[i]);
                                        File.Delete(V_Path_FolerView_1 + "\\" + _attachmentFile);
                                    if (i == 0)
                                    {
                                        throw new Exception("Sent email Failed.");
                                    }
                                }
                            }

                        }
                    }

                    CommitTrans();
                }
            }
            catch (Exception ex)
            {
                // // Rollback all changes                
                RollBackTrans();
                // // some error occured. Bubble it to caller and encapsulate Exception object                
                throw new Exception(ex.Message);
            }
            finally
            {
                Dispose();
                //cmdToExecute.Dispose();
                //oCF.Dispose();
                //oCF = null;
            }

            return V_retval;
        }
        public string spUTL_T_Utilities_ApproveVoid(string p_UserType, 
                                                    bool p_IsApproved,
                                                    string p_Remark,
                                                    DataTable p_dt = null)
        {
            string V_retval = "Process Failed.";
            bool V_QueueUtilityMeterPhotoCopy = false;
            string V_UtilityPhotoApplicationPath = null;

            _mainConnection.Open();
            Begintrans();

            try
            {
                using (var ocf = new WAL.BR.CF())
                {
                    List<SqlParameter> _prms = new List<SqlParameter>();
                    _prms.Add(new SqlParameter("@p_Tipe", "1"));
                    _prms.Add(new SqlParameter("@p_AppID", PB.AppID));
                    _prms.Add(new SqlParameter("@p_CompanyID", CompanyID));
                    _prms.Add(new SqlParameter("@p_LocationID", LocationID));
                    _prms.Add(new SqlParameter("@p_IncomeCode", IncomeCode));
                    _prms.Add(new SqlParameter("@p_KeyHD", KeyHD));
                    _prms.Add(new SqlParameter("@p_AV_UserType", p_UserType));
                    _prms.Add(new SqlParameter("@p_AV_IsApproved", p_IsApproved));
                    _prms.Add(new SqlParameter("@p_AV_Remark", p_Remark));
                    _prms.Add(new SqlParameter("@p_AV_UrlBase", PB.UrlBase));
                    _prms.Add(new SqlParameter("@p_UpdateUser", UpdateUser));
                    if (p_dt != null)
                        _prms.Add(new SqlParameter("@p_dt", p_dt));

                    DataView odv = new DataView(ocf.EQueryP("spUTL_T_Utilities_Update",
                                                _prms.ToArray(), true, ref _mainConnection, ref _transaction));

                    try
                    {
                        V_retval = Convert.ToString(odv[0]["ErrMsg"]);
                        IncomeCode = Convert.ToString(odv[0]["IncomeCode"]);
                        SendNo = odv[0]["SendNo"] + "";
                        ARBillNo = odv[0]["ARBillNo"] + "";
                        ARBillDate = Convert.ToDateTime(odv[0]["ARBillDate"]);
                        BillDate = Convert.ToDateTime(odv[0]["BillDate"]);
                        BillNo = odv[0]["BillNo"] + "";
                    }
                    catch (Exception ex)
                    {
                        V_retval = "";
                    }

                    //bool V_IsFinal = (IncomeCode == "TLC");
                    bool V_IsFinal = false;
                    if (V_retval == "")
                    {
                        //if (IncomeCode != "TLC")
                        //{
                        //}
                        if (odv.Count > 0)
                        {
                            V_IsFinal = (odv[0]["FinalApproved"] + "" == "Y");

                            // Queue meter-photo transfer after approval commit.
                            string V_IncomeCodeForPhoto = (IncomeCode ?? "").Trim().ToUpperInvariant();
                            V_QueueUtilityMeterPhotoCopy =
                                String.Equals(p_UserType, "USER", StringComparison.OrdinalIgnoreCase)
                                && p_IsApproved
                                && (V_IncomeCodeForPhoto == "ELC"
                                    || V_IncomeCodeForPhoto == "AIR"
                                    || V_IncomeCodeForPhoto == "WTR"
                                    || V_IncomeCodeForPhoto == "GAS");
                            if (V_QueueUtilityMeterPhotoCopy)
                                V_UtilityPhotoApplicationPath =
                                    HttpContext.Current.Request.ApplicationPath.Replace("/", "");

                            string V_Path_FolerView = GF.Path_FolerView() + "\\UTL\\UTILITIES\\" + CompanyID + "_" + LocationID + "\\" + odv[0]["EmployeeID"].ToString().Replace("_", "") + "\\" + odv[0]["SendNo"];
                            if (odv[0]["ApprovedInfoID"].ToString() != "" && odv[0]["DisapprovedInfoID"].ToString() != "")
                            {
                                try
                                {
                                    if (Directory.Exists(V_Path_FolerView))
                                        Directory.Delete(V_Path_FolerView, true);
                                    Directory.CreateDirectory(V_Path_FolerView);
                                }
                                catch (Exception) { }

                                for (int i = 0; i <= 1; i++)
                                {
                                    string V_FileName = "", V_Token = "";
                                    if (i == 0)
                                    {
                                        V_FileName = "[Page]_" + CompanyID + "_" + LocationID + "_" + SendNo + "_" + odv[0]["EmployeeID"].ToString().Replace("_", "") + "_" + odv[0]["DisapprovedInfoID"];
                                        V_Token = odv[0]["DisapproveInfoToken"] + "";
                                    }
                                    else
                                    {
                                        V_FileName = "[Page]_" + CompanyID + "_" + LocationID + "_" + SendNo + "_" + odv[0]["EmployeeID"].ToString().Replace("_", "") + "_" + odv[0]["ApprovedInfoID"];
                                        V_Token = odv[0]["ApproveInfoToken"] + "";
                                    }

                                    string V_FileNameType = V_Path_FolerView + "\\" + V_FileName + "." + "txt";
                                    using (StreamWriter sw = File.CreateText(V_FileNameType))
                                    {
                                        sw.Write(V_Token);
                                        sw.Flush();
                                        sw.Close();
                                    }

                                }
                            }
                            // check email valid
                            for (int i = 0; i <= odv.Count - 1; i++)
                            {
                                string[] V_From_EmailAddress = Convert.ToString(odv[i]["From_EmailAddress"]).Split(';');
                                for (int j = 0; j <= V_From_EmailAddress.Count() - 1; j++)
                                {
                                    if (!GF.isValidEmail(V_From_EmailAddress[j]))
                                    {
                                        throw new Exception("From_EmailAddres Is Not Valid.(" + V_From_EmailAddress[j] + ")");
                                    }
                                }

                                string[] V_To_EmailAddress = Convert.ToString(odv[i]["To_EmailAddress"]).Split(';');
                                for (int j = 0; j <= V_To_EmailAddress.Count() - 1; j++)
                                {
                                    if (!GF.isValidEmail(V_To_EmailAddress[j]))
                                    {
                                        throw new Exception("To_EmailAddres Is Not Valid.(" + V_To_EmailAddress[j] + ")");
                                    }
                                }

                                if (Convert.ToString(odv[i]["CC_EmailAddress"]) != "")
                                {
                                    string[] V_CC_EmailAddress = Convert.ToString(odv[i]["CC_EmailAddress"]).Split(';');
                                    for (int j = 0; j <= V_CC_EmailAddress.Count() - 1; j++)
                                    {
                                        if (!GF.isValidEmail(V_CC_EmailAddress[j]))
                                        {
                                            throw new Exception("CC_EmailAddres Is Not Valid.(" + V_CC_EmailAddress[j] + ")");
                                        }
                                    }
                                }

                                if (Convert.ToString(odv[i]["BCC_EmailAddress"]) != "")
                                {
                                    string[] V_BCC_EmailAddress = Convert.ToString(odv[i]["BCC_EmailAddress"]).Split(';');
                                    for (int j = 0; j <= V_BCC_EmailAddress.Count() - 1; j++)
                                    {
                                        if (!GF.isValidEmail(V_BCC_EmailAddress[j]))
                                        {
                                            throw new Exception("BCC_EmailAddress Is Not Valid.(" + V_BCC_EmailAddress[j] + ")");
                                        }
                                    }
                                }
                            }
                            // process send email
                            string _attachmentFile = "", V_Path_FolerView_1 = "";
                            for (int i = 0; i <= odv.Count - 1; i++)
                            {
                                if ((odv[i]["TipeEmail"].ToString() == "R" || V_IsFinal) && _attachmentFile == "")
                                {
                                    V_Path_FolerView_1 = (GF.Path_FolerView() + "\\" + UpdateUser);
                                    try
                                    {
                                        if (Directory.Exists(V_Path_FolerView_1))
                                            Directory.Delete(V_Path_FolerView_1, true);
                                        Directory.CreateDirectory(V_Path_FolerView_1);
                                    }
                                    catch (Exception) { }

                                    _attachmentFile = CompanyID + LocationID + SendNo + ".xlsx";
                                    if (IncomeCode != "TLC")
                                        _ExcelMonthlyConsumption(V_Path_FolerView_1,
                                            V_Path_FolerView_1 + "\\" + _attachmentFile, BillDate, BillDate, v_ReportOptions: "1", 
                                                                p_mainConnection: _mainConnection, p_transaction: _transaction);
                                    else
                                        _ExcelBillingSummaryTelephone(V_Path_FolerView_1,
                                                                    V_Path_FolerView_1 + "\\" + _attachmentFile,
                                                                    p_mainConnection: _mainConnection, p_transaction: _transaction);

                                }
                                if (odv[i]["TipeEmail"].ToString() != "R" && !V_IsFinal && _attachmentFile != "")
                                    _attachmentFile = "";

                                if (!GF.SendEmail(Convert.ToString(odv[i]["From_EmailAddress"]),
                                                  Convert.ToString(odv[i]["From_Name"]),
                                                  Convert.ToString(odv[i]["To_EmailAddress"]),
                                                  Convert.ToString(odv[i]["SubjectEmail"]),
                                                  Convert.ToString(odv[i]["BodyEmail"]),
                                                  Convert.ToString(odv[i]["CC_EmailAddress"]),
                                                  Convert.ToString(odv[i]["BCC_EmailAddress"]),
                                                  _attachmentFile,
                                                  (_attachmentFile != "" ? (V_Path_FolerView_1 + "\\" + _attachmentFile) : "")))
                                {
                                    if (_attachmentFile != "")
                                        File.Delete(V_Path_FolerView_1 + "\\" + _attachmentFile);
                                    if (i == 0)
                                    {
                                        throw new Exception("Sent email Failed.");
                                    }
                                }
                            }
                        }
                    }
                    // Queue GM final-approval attachment copy only after the approval transaction commits.
                    bool V_QueueFinalBillingAttachmentCopy =
                        V_IsFinal
                        && p_IsApproved
                        && String.Equals(p_UserType, "GM", StringComparison.OrdinalIgnoreCase)
                        && !String.Equals(IncomeCode, "TLC", StringComparison.OrdinalIgnoreCase);
                    string V_FinalAttachmentCopyApplicationPath =
                        V_QueueFinalBillingAttachmentCopy
                            ? HttpContext.Current.Request.ApplicationPath.Replace("/", "")
                            : null;

                    CommitTrans();

                    if (V_QueueUtilityMeterPhotoCopy)
                    {
                        QueueUtilityMeterPhotoCopy(
                            CompanyID,
                            LocationID,
                            SendNo,
                            IncomeCode,
                            UpdateUser,
                            V_UtilityPhotoApplicationPath);
                    }

                    
                    if (V_QueueFinalBillingAttachmentCopy)
                    {
                        QueueFinalBillingAttachmentCopy(
                            CompanyID,
                            LocationID,
                            SendNo,
                            V_FinalAttachmentCopyApplicationPath);
                    }

                    // generate pdf billing
                    //if (V_IsFinal && GFC.IsPrint2PDF(CompanyID, LocationID))
                    if (V_IsFinal)
                    {
                        _GenerateFormBilling(IncomeCode, BillDate);
                    }
                }

            }
            catch (Exception ex)
            {
                RollBackTrans();
throw new Exception(ex.Message);
            }
            finally
            {
                Dispose();
            }

            return V_retval;

        }
        public string spUTL_T_BIR_ApproveVoid(string p_UserType,
                                                bool p_IsApproved,
                                                string p_Remark,
                                                string p_Url_FolerView,
                                                string p_Path_FolderAttachments,
                                                string p_Tipe = "")
        {
            string V_retval = "Process Failed.";

            _mainConnection.Open();
            Begintrans();

            try
            {
                using (var ocf = new WAL.BR.CF())
                {
                    DataView odv = new DataView(ocf.EQueryP("spUTL_T_BIR_Update",
                                                new SqlParameter[]
                                                    { 
                                                        new SqlParameter("@p_Tipe", p_Tipe), 
                                                        new SqlParameter("@p_H_KeyHD", KeyHD), 
                                                        new SqlParameter("@p_AppID", PB.AppID), 
                                                        new SqlParameter("@p_AV_UserType", p_UserType), 
                                                        new SqlParameter("@p_AV_IsApproved", p_IsApproved),                                                           
                                                        new SqlParameter("@p_AV_Remark", p_Remark), 
                                                        new SqlParameter("@p_LastStatusTransDate", UpdateDate), 
                                                        new SqlParameter("@p_AV_UrlBase", PB.UrlBase), 
                                                        new SqlParameter("@p_AV_UrlWebFolder", p_Url_FolerView), 
                                                        new SqlParameter("@p_AV_Path_FolderAttachments", p_Path_FolderAttachments), 
                                                        new SqlParameter("@p_AV_IPAddress_User", GF.GetUserIPAddress()), 
                                                        new SqlParameter("@p_UpdateUser", UpdateUser) 
                                                    }, true, ref _mainConnection, ref _transaction));

                    try
                    {
                        V_retval = Convert.ToString(odv[0]["ErrMsg"]);
                        ARBillNo = Convert.ToString(odv[0]["p_ARBillNo"]);
                        ARBillDate = Convert.ToDateTime(odv[0]["p_ARBillDate"]);
                    }
                    catch (Exception ex)
                    {
                        V_retval = "";
                    }

                    if (V_retval == "")
                    {
                        if (odv.Count > 0)
                        {
                            string V_Path_FolerView = GF.Path_FolerView() + "\\UTL\\BIR\\" + odv[0]["CompanyID"] + "_" + odv[0]["LocationID"] + "\\" + odv[0]["EmployeeID"].ToString().Replace("_", "") + "\\" + odv[0]["BillNo"];
                            string V_CompanyID = odv[0]["CompanyID"] + "";
                            string V_LocationID = odv[0]["LocationID"] + "";
                            if (odv[0]["ApprovedInfoID"].ToString() != "" && odv[0]["DisapprovedInfoID"].ToString() != "")
                            {
                                try
                                {
                                    if (Directory.Exists(V_Path_FolerView))
                                        Directory.Delete(V_Path_FolerView, true);
                                }
                                catch (Exception) { }
                                Directory.CreateDirectory(V_Path_FolerView);
                                for (int i = 0; i <= 1; i++)
                                {
                                    //string V_FileName = "[Page]_" + CompanyID + "_" + LocationID + "_" + Convert.ToDateTime(odv[0]["BillDate"]).ToString(GF.FormatDate4) + "_" + i + "_" + DateTime.Now.AddDays(14).ToString(GF.FormatDateTime2);
                                    string V_FileName = "", V_Token = "";
                                    if (i == 0)
                                    {
                                        V_FileName = "[Page]_" + odv[0]["CompanyID"] + "_" + odv[0]["LocationID"] + "_" + odv[0]["BillNo"] + "_" + odv[0]["EmployeeID"].ToString().Replace("_", "") + "_" + odv[0]["DisapprovedInfoID"];
                                        V_Token = odv[0]["DisapproveInfoToken"] + "";
                                    }
                                    else
                                    {
                                        V_FileName = "[Page]_" + odv[0]["CompanyID"] + "_" + odv[0]["LocationID"] + "_" + odv[0]["BillNo"] + "_" + odv[0]["EmployeeID"].ToString().Replace("_", "") + "_" + odv[0]["ApprovedInfoID"];
                                        V_Token = odv[0]["ApproveInfoToken"] + "";
                                    }

                                    string V_FileNameType = V_Path_FolerView + "\\" + V_FileName + "." + "txt";
                                    using (StreamWriter sw = File.CreateText(V_FileNameType))
                                    {
                                        sw.Write(V_Token);
                                        sw.Flush();
                                        sw.Close();
                                    }

                                }
                            }

                            
                            string V_FullPath_FileNameType = "";
                            string V_AttachmentTitle = "";
                            for (int i = 0; i <= odv.Count - 1; i++)
                            {
                                string[] V_From_EmailAddress = Convert.ToString(odv[i]["From_EmailAddress"]).Split(';');
                                for (int j = 0; j <= V_From_EmailAddress.Count() - 1; j++)
                                {
                                    if (!GF.isValidEmail(V_From_EmailAddress[j]))
                                    {
                                        throw new Exception("From_EmailAddres Is Not Valid.(" + V_From_EmailAddress[j] + ")");
                                    }
                                }

                                string[] V_To_EmailAddress = Convert.ToString(odv[i]["To_EmailAddress"]).Split(';');
                                for (int j = 0; j <= V_To_EmailAddress.Count() - 1; j++)
                                {
                                    if (!GF.isValidEmail(V_To_EmailAddress[j]))
                                    {
                                        throw new Exception("To_EmailAddres Is Not Valid.(" + V_To_EmailAddress[j] + ")");
                                    }
                                }

                                if (Convert.ToString(odv[i]["CC_EmailAddress"]) != "")
                                {
                                    string[] V_CC_EmailAddress = Convert.ToString(odv[i]["CC_EmailAddress"]).Split(';');
                                    for (int j = 0; j <= V_CC_EmailAddress.Count() - 1; j++)
                                    {
                                        if (!GF.isValidEmail(V_CC_EmailAddress[j]))
                                        {
                                            throw new Exception("CC_EmailAddres Is Not Valid.(" + V_CC_EmailAddress[j] + ")");
                                        }
                                    }
                                }

                                if (Convert.ToString(odv[i]["BCC_EmailAddress"]) != "")
                                {
                                    string[] V_BCC_EmailAddress = Convert.ToString(odv[i]["BCC_EmailAddress"]).Split(';');
                                    for (int j = 0; j <= V_BCC_EmailAddress.Count() - 1; j++)
                                    {
                                        if (!GF.isValidEmail(V_BCC_EmailAddress[j]))
                                        {
                                            throw new Exception("BCC_EmailAddress Is Not Valid.(" + V_BCC_EmailAddress[j] + ")");
                                        }
                                    }
                                }
                            }

                            bool _copyAttachment = false;
                            //bool _copyAttachmentToServer = GFC.IsPrint2PDF(V_CompanyID, V_LocationID);
                            bool _copyAttachmentToServer = true;
                            for (int i = 0; i <= odv.Count - 1; i++)
                            {
                                //if (ARBillNo != "" && _copyAttachmentToServer && !_copyAttachment)
                                if (ARBillNo != "" && !_copyAttachment)
                                {
                                    _copyAttachment = CopyAttachmentBillingJO(_mainConnection, _transaction);
                                }


                                if (!GF.SendEmail(Convert.ToString(odv[i]["From_EmailAddress"]),
                                                  Convert.ToString(odv[i]["From_Name"]),
                                                  Convert.ToString(odv[i]["To_EmailAddress"]),
                                                  Convert.ToString(odv[i]["SubjectEmail"]),
                                                  Convert.ToString(odv[i]["BodyEmail"]),
                                                  Convert.ToString(odv[i]["CC_EmailAddress"]),
                                                  Convert.ToString(odv[i]["BCC_EmailAddress"]),
                                                  V_AttachmentTitle,
                                                  V_FullPath_FileNameType))
                                {
                                    if (i == 0)
                                    {
                                        if (_copyAttachmentToServer)
                                        {
                                            DeleteAttachmentBillingJO(ref _mainConnection, ref _transaction);
                                        }
                                        throw new Exception("Sent email Failed.");
                                    }
                                }
                            }

                        }
                    }

                    CommitTrans();
                }
            }
            catch (Exception ex)
            {
                // // Rollback all changes                
                RollBackTrans();
                // // some error occured. Bubble it to caller and encapsulate Exception object                
                throw new Exception(ex.Message);
            }
            finally
            {
                Dispose();
                //cmdToExecute.Dispose();
                //oCF.Dispose();
                //oCF = null;
            }

            return V_retval;
        }
        public bool spUTL_T_BIR_Update(out DataTable dtResult,
                                        string p_H_Tipe = "",
                                        string p_D_Tipe = "",
                                        string p_Att_Tipe = "",
                                        int p_Att_SeqNo = 0,
                                        string p_Att_FileName = "",
                                        string p_Att_Alias = "",
                                        string p_Att_FileType = "",
                                        System.Web.UI.WebControls.FileUpload p_fu_Att_oFile1 = null,
                                        string p_Path_FolderAttachments = "",
                                        string p_Att_Type = ""
                                       )
        {
            _mainConnection.Open();
            Begintrans();

            try
            {
                if (p_Att_Tipe == "3")
                {
                    using (WAL.BR.CF ocf = new WAL.BR.CF())
                    {
                        p_Att_FileName = Convert.ToString(ocf.EQueryP("SELECT " +
                                                                      "(d2.FileName + '.' + d2.FileType) As FileNameType " +
                                                                      "FROM PIP_T_DocumentAttachment d2 " +
                                                                      "WHERE d2.CompanyID = @CompanyID " +
                                                                      "AND d2.LocationID = @LocationID " +
                                                                      "AND d2.[Type] IN ('bil','bir') " +
                                                                      "AND d2.DocNo = @DocNo " +
                                                                      "AND d2.SeqNo = @SeqNo",
                                                                      new SqlParameter[]
                                                                          {
                                                                              new SqlParameter("@CompanyID", CompanyID),
                                                                              new SqlParameter("@LocationID", LocationID),
                                                                              new SqlParameter("@DocNo", BillNo),
                                                                              new SqlParameter("@SeqNo", p_Att_SeqNo),
                                                                          },
                                                                      false, ref _mainConnection, ref _transaction
                                                                      ).Rows[0]["FileNameType"]);
                    }
                }
                using (WAL.BR.CF ocf = new WAL.BR.CF())
                {
                    DataView V_odv = new DataView(ocf.EQueryP("spUTL_T_BIR_Update",
                    new SqlParameter[] 
                        { 
                            new SqlParameter("@p_Tipe", "1"), 
                            new SqlParameter("@p_H_Tipe", p_H_Tipe), 
                            new SqlParameter("@p_H_KeyHD", KeyHD), 
                            new SqlParameter("@p_H_CompanyID", CompanyID), 
                            new SqlParameter("@p_H_LocationID", LocationID), 
                            new SqlParameter("@p_H_BillNo", BillNo), 
                            new SqlParameter("@p_H_BillDate", BillDate), 
                            new SqlParameter("@p_H_TenantID", TenantID), 
                            new SqlParameter("@p_H_CurrencyID", CurrencyID), 
                            new SqlParameter("@p_H_IsLumpsum", IsLumpsum), 
                            new SqlParameter("@p_H_CancelReason", CancelReason), 
                            
                            new SqlParameter("@p_D_Tipe", p_D_Tipe), 
                            new SqlParameter("@p_D_SeqNo", SeqNo), 
                            new SqlParameter("@p_D_SuiteNo", SuiteNo), 
                            new SqlParameter("@p_D_IncomeCode", IncomeCode), 
                            new SqlParameter("@p_D_Qty", Quantity), 
                            new SqlParameter("@p_D_QuantityDesc", QuantityDesc), 
                            new SqlParameter("@p_D_Freq", Freq), 
                            new SqlParameter("@p_D_FreqDesc", FreqDesc), 
                            new SqlParameter("@p_D_Price", Price), 
                            new SqlParameter("@p_D_VAT", VAT), 
                            new SqlParameter("@p_D_Amount", Amount), 
                            new SqlParameter("@p_D_PeriodeFrom", PeriodeFrom), 
                            new SqlParameter("@p_D_PeriodeThru", PeriodeThru), 
                            new SqlParameter("@p_D_Description1", Description1), 
                            new SqlParameter("@p_D_Description2", Description2), 
                            new SqlParameter("@p_D_Description3", Description3), 

                            new SqlParameter("@p_Att_Tipe", p_Att_Tipe), 
                            new SqlParameter("@p_Att_SeqNo", p_Att_SeqNo), 
                            new SqlParameter("@p_Att_Type", p_Att_Type), 
                            new SqlParameter("@p_Att_FileName", p_Att_FileName), 
                            new SqlParameter("@p_Att_Alias", p_Att_Alias), 
                            new SqlParameter("@p_Att_FileType", p_Att_FileType), 

                            new SqlParameter("@p_UpdateUser", UpdateUser),
                            new SqlParameter("@p_LastStatusTransDate", UpdateDate) 

                        }, true, ref _mainConnection, ref _transaction));

                    p_H_Tipe = Convert.ToString(V_odv[0]["p_H_Tipe"]);
                    if (p_H_Tipe == "1")
                    {
                        KeyHD = Convert.ToInt32(V_odv[0]["p_H_KeyHD"]);
                        BillNo = Convert.ToString(V_odv[0]["p_H_BillNo"]);
                    }
                    dtResult = V_odv.ToTable();
                    //p_D_Tipe = Convert.ToString(V_odv[0]["p_D_Tipe"]);
                    //if (p_D_Tipe == "1")
                    //{
                    //    KeyHD = Convert.ToDecimal(V_odv[0]["p_H_KeyHD"]);
                    //    RefNo = Convert.ToString(V_odv[0]["p_H_RefNo"]);
                    //}


                    if (p_Att_Tipe == "1")
                    {
                        p_Att_FileName = Convert.ToString(V_odv[0]["p_Att_FileName"]);
                        p_Att_FileType = Convert.ToString(V_odv[0]["p_Att_FileType"]);
                    }
                }

                string V_FullPath = p_Path_FolderAttachments + "\\" + CompanyID + "_" + LocationID + "\\" + BillNo;

                if (p_Att_Tipe == "1")
                {
                    if (!System.IO.Directory.Exists(V_FullPath))
                    {
                        System.IO.Directory.CreateDirectory(V_FullPath);
                    }
                    p_fu_Att_oFile1.PostedFile.SaveAs(V_FullPath + "\\" + p_Att_FileName + "." + p_Att_FileType);

                    if (!System.IO.File.Exists(V_FullPath + "\\" + p_Att_FileName + "." + p_Att_FileType))
                    {
                        throw new Exception("Save File failed.");
                    }
                }
                else if (p_Att_Tipe == "3")
                {
                    try
                    {
                        System.IO.File.Delete(V_FullPath + "\\" + p_Att_FileName);
                    }
                    catch (Exception ex) { } 

                    if (System.IO.File.Exists(V_FullPath + "\\" + p_Att_FileName))
                    {
                        throw new Exception("Delete File failed.");
                    }
                }

                if (p_H_Tipe == "3")
                {
                    DataView V_odv;
                    using (WAL.BR.CF ocf = new WAL.BR.CF())
                    {
                        V_odv = new DataView(ocf.EQueryP("SELECT TOP 1 " +
                                                         "d2.* " +
                                                        "FROM PIP_T_DocumentAttachment d2 " +
                                                        "WHERE d2.CompanyID = @CompanyID " +
                                                        "AND d2.LocationID = @LocationID " +
                                                        "AND d2.[Type] IN ('bil','bir') " +
                                                        "AND d2.DocNo = @DocNo " +
                                                        "AND d2.SeqNo = @SeqNo",
                                                        new SqlParameter[]
                                                            {
                                                                new SqlParameter("@CompanyID", CompanyID),
                                                                new SqlParameter("@LocationID", LocationID),
                                                                new SqlParameter("@DocNo", BillNo),
                                                                new SqlParameter("@SeqNo", p_Att_SeqNo),
                                                            },
                                                         false, ref _mainConnection, ref _transaction
                                                         ));
                    }

                    if (V_odv.Count == 0)
                    {
                        try
                        {
                            System.IO.Directory.Delete(V_FullPath, true);
                        }
                        catch (Exception ex) { }
                    }
                }
                CommitTrans();
                return true;
            }
            catch (Exception ex)
            {
                // // Rollback all changes                
                RollBackTrans();
                // // some error occured. Bubble it to caller and encapsulate Exception object                
                throw new Exception(ex.Message);
            }
            finally
            {
                Dispose();
            }
        }
        public bool DeleteAttachmentBillingJO(ref SqlConnection _conn, ref SqlTransaction _trans)
        {
            try
            {
                SelectOneCompLocBillNo(p_mainConnection: _conn, p_transaction: _trans);
                bool V_Is_F_Server = PB.UrlBase.Contains(GFC.V_Sever_DataHO_IP) || PB.UrlBase.Contains("muliaweb.co.id");
                IntPtr admin_token = default(IntPtr);
                WindowsIdentity wid_Admin = null;
                WindowsImpersonationContext wic = null;
                if (V_Is_F_Server && GFC.LogonUser(GFC.V_Server_DataHO_User, GFC.V_Server_DataHO_Domain, GFC.V_Server_DataHO_Password, 9, 0, ref admin_token) != 0)
                {
                    wid_Admin = new WindowsIdentity(admin_token);
                    wic = wid_Admin.Impersonate();
                }
                using (var br = new BRC.AR_T_D_Billing_Attachments())
                {
                    br.KeyHD = KeyHDAR;
                    foreach (DataRow dr in br.SelectAll().Rows)
                    {
                        string pathName = HttpContext.Current.Request.ApplicationPath.Replace("/", "");
                        string dirName = PB.Path_WebFolder3 + "EPDF\\" + pathName.Replace(PB.AppID, "THD") + "\\BIR\\" + CompanyID + "_" + LocationID + "\\" + ARBillDate.ToString(GF.FormatYearMonth3) + "\\";
                        string _newFileName = dr["FileName"].ToString();
                        string _newFile = dirName + _newFileName + "." + dr["FileType"].ToString();
                        if (System.IO.File.Exists(_newFile))
                            System.IO.File.Delete(_newFile);
                        if (V_Is_F_Server && wic != null)
                        {
                            dirName = "\\\\" + GFC.V_Sever_DataHO_IP + "\\d$\\Visual Basic\\Work\\EPDF\\" + pathName.Replace(PB.AppID, "THD") + "\\BIR\\";
                            _newFile = dirName + _newFileName + "." + dr["FileType"].ToString();
                            if (System.IO.File.Exists(_newFile))
                                System.IO.File.Delete(_newFile);

                        }
                    }
                }
                //using (var br=new WAL.BR.CF())
                //{
                //    br.EQuery("DELETE AR_T_D_Billing_Attachments WHERE KeyHD=@KeyHD",
                //             "@KeyHD=" + KeyHDAR.ToString(), false, ref _conn, ref _trans);
                //}
                if (wic != null)
                    wic.Undo();

                return true;

            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        private static string GetUtilityLogFolder()
        {
            string V_LogRoot = @"D:\WEB\ToolsLib\UTL1Log";
            string V_LogFolder = Path.Combine(
                V_LogRoot,
                DateTime.Now.ToString("yyyyMM"));

            if (!Directory.Exists(V_LogFolder))
                Directory.CreateDirectory(V_LogFolder);

            return V_LogFolder;
        }

        private void QueueUtilityMeterPhotoCopy(
            string p_CompanyID,
            string p_LocationID,
            string p_SendNo,
            string p_IncomeCode,
            string p_UpdateUser,
            string p_ApplicationPath)
        {
            string V_LogKey = p_CompanyID + "_" + p_LocationID + "_" + p_SendNo;
            foreach (char V_InvalidChar in Path.GetInvalidFileNameChars())
                V_LogKey = V_LogKey.Replace(V_InvalidChar, '_');

            string V_LogFolder = GetUtilityLogFolder();
            string V_LogFile = V_LogFolder + "CopyUtilityPhotos_" + V_LogKey + ".log";
            string V_PendingFile = V_LogFolder + "CopyUtilityPhotos_" + V_LogKey + ".pending";
            string V_DoneFile = V_LogFolder + "CopyUtilityPhotos_" + V_LogKey + ".done";
            string V_FailedFile = V_LogFolder + "CopyUtilityPhotos_" + V_LogKey + ".failed";

            try
            {
                if (File.Exists(V_DoneFile) || File.Exists(V_PendingFile))
                {
                    WriteFinalBillingAttachmentCopyLog(
                        V_LogFile,
                        "SKIPPED | Photo-copy job already completed or pending.");
                    return;
                }

                if (!Directory.Exists(V_LogFolder))
                    Directory.CreateDirectory(V_LogFolder);
                if (File.Exists(V_FailedFile))
                    File.Delete(V_FailedFile);
                File.WriteAllText(V_PendingFile, DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));

                bool V_Queued = System.Threading.ThreadPool.QueueUserWorkItem(delegate(object state)
                {
                    try
                    {
                        WriteFinalBillingAttachmentCopyLog(V_LogFile, "START");
                        using (var worker = new PIP_T_H_Billing())
                        {
                            worker.CompanyID = p_CompanyID;
                            worker.LocationID = p_LocationID;
                            worker.SendNo = p_SendNo;
                            worker.UpdateUser = p_UpdateUser;
                            worker.CopyUtilityMeterPhotos(p_IncomeCode, p_ApplicationPath, V_LogFile);
                        }

                        File.WriteAllText(V_DoneFile, DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
                        if (File.Exists(V_PendingFile))
                            File.Delete(V_PendingFile);
                        WriteFinalBillingAttachmentCopyLog(V_LogFile, "COMPLETE");
                    }
                    catch (Exception ex)
                    {
                        WriteFinalBillingAttachmentCopyLog(V_LogFile, "FAILED | " + ex);
                        try
                        {
                            File.WriteAllText(V_FailedFile, ex.ToString());
                            if (File.Exists(V_PendingFile))
                                File.Delete(V_PendingFile);
                        }
                        catch (Exception) { }
                    }
                });

                if (!V_Queued)
                {
                    File.WriteAllText(V_FailedFile, "ThreadPool rejected the photo-copy work item.");
                    if (File.Exists(V_PendingFile))
                        File.Delete(V_PendingFile);
                    WriteFinalBillingAttachmentCopyLog(V_LogFile, "FAILED TO QUEUE");
                }
            }
            catch (Exception ex)
            {
                WriteFinalBillingAttachmentCopyLog(V_LogFile, "QUEUE ERROR | " + ex);
                try
                {
                    File.WriteAllText(V_FailedFile, ex.ToString());
                    if (File.Exists(V_PendingFile))
                        File.Delete(V_PendingFile);
                }
                catch (Exception) { }
            }
        }

        private void CopyUtilityMeterPhotos(
            string p_IncomeCode,
            string p_ApplicationPath,
            string p_LogFile)
        {
            List<string> V_PhotoFilesCreated = new List<string>();
            _mainConnection.Open();
            Begintrans();

            try
            {
                string V_ConsumptionTable = "";
                switch ((p_IncomeCode ?? "").Trim().ToUpperInvariant())
                {
                    case "ELC":
                        V_ConsumptionTable = "UTL_T_ELC_Consumption";
                        break;
                    case "AIR":
                    case "WTR":
                        V_ConsumptionTable = "UTL_T_WTR_Consumption";
                        break;
                    case "GAS":
                        V_ConsumptionTable = "UTL_T_GAS_Consumption";
                        break;
                }

                if (V_ConsumptionTable != "")
                {
                    string V_CompanyLocation = CompanyID + "_" + LocationID;
                    string V_SourceAppPath = String.Equals(p_ApplicationPath, "UTL1Test", StringComparison.OrdinalIgnoreCase)
                        ? "INSPECTest"
                        : (String.Equals(p_ApplicationPath, "UTL1", StringComparison.OrdinalIgnoreCase)
                            ? "INSPEC"
                            : "");
                    if (V_SourceAppPath == "")
                        throw new InvalidOperationException(
                            "Cannot map UTL1 application path to INSPEC: " + p_ApplicationPath);

                    using (var ocf = new WAL.BR.CF())
                    {
                        DataTable V_dtConsumptionPhoto = ocf.EQueryP(
                            "SELECT TenantID, MeterNo, BillNo, Period, FileName " +
                            "FROM " + V_ConsumptionTable + " " +
                            "WHERE CompanyID=@CompanyID AND LocationID=@LocationID " +
                            "AND SendNo=@SendNo AND ISNULL(BillNo,'')<>'' " +
                            "AND ISNULL(FileName,'')<>'' " +
                            "ORDER BY BillNo, TenantID, MeterNo",
                            new SqlParameter[]
                            {
                                new SqlParameter("@CompanyID", CompanyID),
                                new SqlParameter("@LocationID", LocationID),
                                new SqlParameter("@SendNo", SendNo)
                            },
                            false, ref _mainConnection, ref _transaction);

                        Dictionary<string, HashSet<string>> V_ExistingPhotoAttachments =
                            new Dictionary<string, HashSet<string>>(StringComparer.OrdinalIgnoreCase);
                        Dictionary<string, int> V_NextPhotoSeqNo =
                            new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);

                        foreach (DataRow V_drPhoto in V_dtConsumptionPhoto.Rows)
                        {
                            string V_PhotoBillNo = Convert.ToString(V_drPhoto["BillNo"]).Trim();
                            string V_PhotoMeterNo = Convert.ToString(V_drPhoto["MeterNo"]).Trim();
                            string V_PhotoTenantID = Convert.ToString(V_drPhoto["TenantID"]).Trim();
                            string V_PhotoFileNames = Convert.ToString(V_drPhoto["FileName"]);

                            if (V_PhotoBillNo == "" || V_PhotoMeterNo == "" || V_PhotoFileNames == "")
                                continue;

                            DateTime V_PhotoPeriod = Convert.ToDateTime(V_drPhoto["Period"]);
                            string V_SourceFolder = PB.Path_WebFolder1 + V_SourceAppPath + "\\"
                                + V_ConsumptionTable + "\\" + V_CompanyLocation + "\\"
                                + V_PhotoPeriod.ToString(GF.FormatYearMonth3) + "\\";
                            string V_TargetFolder = PB.Path_WebFolder1 + p_ApplicationPath
                                + "\\PIP_T_H_Billing\\" + V_CompanyLocation + "\\"
                                + V_PhotoBillNo + "\\";

                            if (!Directory.Exists(V_TargetFolder))
                                Directory.CreateDirectory(V_TargetFolder);

                            if (!V_ExistingPhotoAttachments.ContainsKey(V_PhotoBillNo))
                            {
                                V_ExistingPhotoAttachments[V_PhotoBillNo] =
                                    new HashSet<string>(StringComparer.OrdinalIgnoreCase);

                                DataTable V_dtExistingPhotoAttachment = ocf.EQueryP(
                                    "SELECT SeqNo, FileName, FileType " +
                                    "FROM PIP_T_DocumentAttachment " +
                                    "WHERE CompanyID=@CompanyID AND LocationID=@LocationID " +
                                    "AND [Type]='BIL' AND DocNo=@DocNo",
                                    new SqlParameter[]
                                    {
                                        new SqlParameter("@CompanyID", CompanyID),
                                        new SqlParameter("@LocationID", LocationID),
                                        new SqlParameter("@DocNo", V_PhotoBillNo)
                                    },
                                    false, ref _mainConnection, ref _transaction);

                                int V_MaxPhotoSeqNo = 0;
                                foreach (DataRow V_drExisting in V_dtExistingPhotoAttachment.Rows)
                                {
                                    string V_ExistingFileName = Convert.ToString(V_drExisting["FileName"]);
                                    string V_ExistingFileType = Convert.ToString(V_drExisting["FileType"]);
                                    V_ExistingPhotoAttachments[V_PhotoBillNo].Add(
                                        V_ExistingFileName + "." + V_ExistingFileType);

                                    int V_ExistingSeqNo = 0;
                                    Int32.TryParse(Convert.ToString(V_drExisting["SeqNo"]), out V_ExistingSeqNo);
                                    if (V_ExistingSeqNo > V_MaxPhotoSeqNo)
                                        V_MaxPhotoSeqNo = V_ExistingSeqNo;
                                }
                                V_NextPhotoSeqNo[V_PhotoBillNo] = V_MaxPhotoSeqNo + 1;
                            }

                            string V_SafeMeterNo = V_PhotoMeterNo;
                            foreach (char V_InvalidChar in Path.GetInvalidFileNameChars())
                                V_SafeMeterNo = V_SafeMeterNo.Replace(V_InvalidChar, '_');
                            V_SafeMeterNo = V_SafeMeterNo.Replace("/", "_").Replace("\\", "_");
                            if (V_SafeMeterNo == "" || V_SafeMeterNo == "." || V_SafeMeterNo == "..")
                                throw new Exception(
                                    "Invalid meter number for photo filename. TenantID: " + V_PhotoTenantID);

                            string[] V_SourceNames = V_PhotoFileNames.Split(
                                new char[] { ';' }, StringSplitOptions.RemoveEmptyEntries);
                            HashSet<string> V_ProcessedPhotoTypes =
                                new HashSet<string>(StringComparer.OrdinalIgnoreCase);

                            for (int V_PhotoIndex = 0; V_PhotoIndex < V_SourceNames.Length; V_PhotoIndex++)
                            {
                                string V_SourceName = Path.GetFileName(V_SourceNames[V_PhotoIndex].Trim());
                                if (V_SourceName == "")
                                    continue;

                                string V_PhotoType = "";
                                if (V_SourceName.StartsWith("BEFORE_", StringComparison.OrdinalIgnoreCase))
                                    V_PhotoType = "BEFORE";
                                else if (V_SourceName.StartsWith("AFTER_", StringComparison.OrdinalIgnoreCase))
                                    V_PhotoType = "AFTER";
                                else
                                    V_PhotoType = (V_PhotoIndex == 0 ? "BEFORE" : "AFTER");

                                if (!V_ProcessedPhotoTypes.Add(V_PhotoType))
                                    continue;

                                string V_SourceFile = Path.Combine(V_SourceFolder, V_SourceName);
                                if (!File.Exists(V_SourceFile))
                                    throw new FileNotFoundException(
                                        "Utilities meter photo not found: " + V_SourceFile);

                                string V_TargetName = V_SafeMeterNo + "_" + V_PhotoType + ".JPG";
                                string V_TargetFile = Path.Combine(V_TargetFolder, V_TargetName);
                                bool V_TargetFileExists = File.Exists(V_TargetFile);
                                File.Copy(V_SourceFile, V_TargetFile, true);
                                if (!V_TargetFileExists)
                                    V_PhotoFilesCreated.Add(V_TargetFile);

                                string V_TargetBaseName = Path.GetFileNameWithoutExtension(V_TargetName);
                                string V_TargetFileKey = V_TargetBaseName + ".JPG";
                                if (!V_ExistingPhotoAttachments[V_PhotoBillNo].Contains(V_TargetFileKey))
                                {
                                    using (var V_brPhoto = new BRC.PIP_T_DocumentAttachment())
                                    {
                                        V_brPhoto.CompanyID = CompanyID;
                                        V_brPhoto.LocationID = LocationID;
                                        V_brPhoto.Type = "BIL";
                                        V_brPhoto.DocNo = V_PhotoBillNo;
                                        V_brPhoto.SeqNo = V_NextPhotoSeqNo[V_PhotoBillNo];
                                        V_brPhoto.FileName = V_TargetBaseName;
                                        V_brPhoto.FileType = "JPG";
                                        V_brPhoto.Alias = V_PhotoMeterNo + " - " + V_PhotoType + " PHOTO";
                                        V_brPhoto.ForBilling = "Y";
                                        V_brPhoto.Uploaduser = UpdateUser;
                                        V_brPhoto.UploadDate = GF.DBSDatetime();
                                        V_brPhoto.Insert(_mainConnection, _transaction);
                                    }

                                    V_ExistingPhotoAttachments[V_PhotoBillNo].Add(V_TargetFileKey);
                                    V_NextPhotoSeqNo[V_PhotoBillNo]++;
                                }
                            }
                        }
                    }
                }

                CommitTrans();
                V_PhotoFilesCreated.Clear();
                WriteFinalBillingAttachmentCopyLog(
                    p_LogFile,
                    "PHOTO COPY COMMITTED | SendNo=" + SendNo);
            }
            catch
            {
                RollBackTrans();
                foreach (string V_PhotoPath in V_PhotoFilesCreated)
                {
                    try
                    {
                        if (File.Exists(V_PhotoPath))
                            File.Delete(V_PhotoPath);
                    }
                    catch (Exception) { }
                }
                throw;
            }
            finally
            {
                Dispose();
            }
        }

        private static void WaitForUtilityMeterPhotoCopy(
            string p_CompanyID,
            string p_LocationID,
            string p_SendNo,
            string p_ApplicationPath,
            string p_LogFile)
        {
            string V_LogKey = p_CompanyID + "_" + p_LocationID + "_" + p_SendNo;
            foreach (char V_InvalidChar in Path.GetInvalidFileNameChars())
                V_LogKey = V_LogKey.Replace(V_InvalidChar, '_');

            // USER approval and GM final approval may happen in different months.
            // Locate the marker in the month folder where the USER job was queued.
            string V_LogRoot = @"D:\WEB\ToolsLib\UTL1Log";
            string V_MarkerPrefix = "CopyUtilityPhotos_" + V_LogKey;
            string V_LogFolder = null;
            if (Directory.Exists(V_LogRoot))
            {
                string[] V_MonthFolders = Directory.GetDirectories(V_LogRoot, "??????");
                foreach (string V_MonthFolder in V_MonthFolders)
                {
                    if (File.Exists(Path.Combine(V_MonthFolder, V_MarkerPrefix + ".pending"))
                        || File.Exists(Path.Combine(V_MonthFolder, V_MarkerPrefix + ".done"))
                        || File.Exists(Path.Combine(V_MonthFolder, V_MarkerPrefix + ".failed")))
                    {
                        V_LogFolder = V_MonthFolder;
                        break;
                    }
                }
            }

            if (V_LogFolder == null)
                return; // No asynchronous USER photo-copy job was registered for this SendNo.

            string V_PendingFile = Path.Combine(V_LogFolder, V_MarkerPrefix + ".pending");
            string V_DoneFile = Path.Combine(V_LogFolder, V_MarkerPrefix + ".done");
            string V_FailedFile = Path.Combine(V_LogFolder, V_MarkerPrefix + ".failed");

            if (File.Exists(V_DoneFile))
                return;
            if (File.Exists(V_FailedFile))
                throw new Exception("USER meter-photo background copy failed: " + V_FailedFile);
            if (!File.Exists(V_PendingFile))
                return; // No asynchronous USER photo-copy job was registered for this SendNo.

            DateTime V_Deadline = DateTime.UtcNow.AddMinutes(10);
            while (DateTime.UtcNow < V_Deadline)
            {
                if (File.Exists(V_DoneFile))
                    return;
                if (File.Exists(V_FailedFile))
                    throw new Exception("USER meter-photo background copy failed: " + V_FailedFile);
                if (!File.Exists(V_PendingFile))
                    break;

                System.Threading.Thread.Sleep(1000);
            }

            if (File.Exists(V_DoneFile))
                return;

            throw new TimeoutException(
                "Timed out waiting for USER meter-photo background copy. SendNo=" + p_SendNo);
        }

        public bool CopyAttachmentBillingJO(SqlConnection _conn = null, SqlTransaction _trans = null, string p_ApplicationPath = null)
        {
            try
            {
                SelectOneCompLocBillNo(p_mainConnection: _conn, p_transaction: _trans);

                //bool V_Is_F_Server = PB.UrlBase.Contains(GFC.V_Sever_DataHO_IP) || PB.UrlBase.Contains("muliaweb.co.id");
                //IntPtr admin_token = default(IntPtr);
                //WindowsIdentity wid_Admin = null;
                //WindowsImpersonationContext wic = null;
                //if (V_Is_F_Server && GFC.LogonUser(GFC.V_Server_DataHO_User, GFC.V_Server_DataHO_Domain, GFC.V_Server_DataHO_Password, 9, 0, ref admin_token) != 0)
                //{
                //    wid_Admin = new WindowsIdentity(admin_token);
                //    wic = wid_Admin.Impersonate();
                //}
                using (var br = new BRC.PIP_T_DocumentAttachment())
                {
                    br.CompanyID = CompanyID;
                    br.LocationID = LocationID;
                    br.Type = "BIL";
                    br.DocNo = BillNo;
                    int _seq = 1;

                    List<Dictionary<string, string>> fileItems = new List<Dictionary<string, string>>();
                    string pathName = p_ApplicationPath == null
                        ? HttpContext.Current.Request.ApplicationPath.Replace("/", "")
                        : p_ApplicationPath;
                    string pathupload = PB.Path_WebFolder1 + pathName + "\\PIP_T_H_Billing\\" + CompanyID + "_" + LocationID + "\\" + BillNo + "\\";
                    string dirName = PB.Path_WebFolder3 + "EPDF\\" + pathName.Replace(PB.AppID, "THD") + "\\BIR\\" + CompanyID + "_" + LocationID + "\\" + ARBillDate.ToString(GF.FormatYearMonth3) + "\\";
                    foreach (DataRow dr in br.SelectAll().Rows)
                    {
                        if (dr["ForBilling"].ToString() != "")
                        {
                            string _oldFile = pathupload + dr["FileName"].ToString() + "." + dr["FileType"].ToString();
                            string _newFile = CompanyID + "_" + LocationID + "_" + ARBillNo + "_" + GF.DBSDatetime().ToString(GF.FormatDateTime2) + "_" + Convert.ToString(dr["SeqNo"]) + "." + dr["FileType"].ToString();
                            var item = new Dictionary<string, string>();
                            item["source"] = _oldFile;
                            item["newname"] = _newFile;
                            item["alias"] = dr["Alias"].ToString();
                            item["filetype"] = dr["FileType"].ToString();
                            fileItems.Add(item);
                        }

                        /*if (dr["ForBilling"].ToString() != "")
                        {
                            string pathName = HttpContext.Current.Request.ApplicationPath.Replace("/", "");
                            string pathupload = PB.Path_WebFolder1 + pathName + "\\PIP_T_H_Billing\\" + CompanyID + "_" + LocationID + "\\" + BillNo + "\\";
                            string _oldFile = pathupload + dr["FileName"].ToString() + "." + dr["FileType"].ToString();
                            string dirName = "";
                            string _newFileName = CompanyID + "_" + LocationID + "_" + ARBillNo + "_" + GF.DBSDatetime().ToString(GF.FormatDateTime2) + "_" + Convert.ToString(dr["SeqNo"]);
                            dirName = PB.Path_WebFolder3 + "EPDF\\" + pathName.Replace(PB.AppID, "THD") + "\\BIR\\" + CompanyID + "_" + LocationID + "\\" + ARBillDate.ToString(GF.FormatYearMonth3) + "\\";
                            string _newFile = dirName + _newFileName + "." + dr["FileType"].ToString();
                            if (!System.IO.Directory.Exists(dirName))
                                System.IO.Directory.CreateDirectory(dirName);
                            System.IO.File.Copy(_oldFile, _newFile);
                            _oldFile = _newFile;
                            if (V_Is_F_Server && wic != null)
                            {
                                dirName = "\\\\" + GFC.V_Sever_DataHO_IP + "\\d$\\Visual Basic\\Work\\EPDF\\" + pathName.Replace(PB.AppID, "THD") + "\\BIR\\" + CompanyID + "_" + LocationID + "\\" + ARBillDate.ToString(GF.FormatYearMonth3) + "\\";
                                _newFile = dirName + _newFileName + "." + dr["FileType"].ToString();
                                if (!System.IO.Directory.Exists(dirName))
                                    System.IO.Directory.CreateDirectory(dirName);
                                System.IO.File.Move(_oldFile, _newFile);
                            }

                            using (var br1 = new BRC.AR_T_D_Billing_Attachments())
                            {
                                br1.KeyHD = KeyHDAR;
                                br1.SeqNo = _seq;
                                br1.FileName = _newFileName;
                                br1.FileType = dr["FileType"].ToString();
                                br1.Uploaduser = UpdateUser;
                                br1.UploadDate = GF.DBSDatetime();
                                br1.Alias = dr["Alias"].ToString();
                                br1.Insert(_conn, _trans);
                            }
                            _seq++;
                        }*/
                    }
                    if (fileItems.Count > 0)
                    {
                        string fullLogFile = pathupload + CompanyID + LocationID + BillNo + "_" + DateTime.Now.ToString(GF.FormatDateTime2) + ".txt";
                        if (!GFC.UploadFilesToServer(fileItems, dirName, fullLogFile))
                            throw new Exception("Upload billing attachments to DataHO failed. See upload log: " + fullLogFile);

                        foreach (var item in fileItems)
                        {
                            using (var br1 = new BRC.AR_T_D_Billing_Attachments())
                            {
                                br1.KeyHD = KeyHDAR;
                                br1.SeqNo = _seq;
                                br1.FileName = item["newname"].Replace("." + item["filetype"], "");
                                br1.FileType = item["filetype"];
                                br1.Uploaduser = UpdateUser;
                                br1.UploadDate = GF.DBSDatetime();
                                br1.Alias = item["alias"];
                                br1.Insert(_conn, _trans);
                            }
                            _seq++;
                        }
                    }

                }
                //if (wic != null)
                //    wic.Undo();

                return true;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }

        }
        private void QueueFinalBillingAttachmentCopy(
            string p_CompanyID,
            string p_LocationID,
            string p_SendNo,
            string p_ApplicationPath)
        {
            string V_LogKey = p_CompanyID + "_" + p_LocationID + "_" + p_SendNo;
            foreach (char V_InvalidChar in Path.GetInvalidFileNameChars())
                V_LogKey = V_LogKey.Replace(V_InvalidChar, '_');

            string V_LogFolder = GetUtilityLogFolder();
            string V_LogFile = V_LogFolder + "CopyAttachment_" + V_LogKey + ".log";

            bool V_Queued = System.Threading.ThreadPool.QueueUserWorkItem(delegate(object state)
            {
                try
                {
                    WriteFinalBillingAttachmentCopyLog(V_LogFile, "START");
                    WaitForUtilityMeterPhotoCopy(
                        p_CompanyID,
                        p_LocationID,
                        p_SendNo,
                        p_ApplicationPath,
                        V_LogFile);

                    DataTable V_dtFinalBills;
                    using (var ocf = new WAL.BR.CF())
                    {
                        V_dtFinalBills = ocf.EQueryP(
                            "SELECT DISTINCT BillNo, ARBillNo " +
                            "FROM PIP_T_H_Billing " +
                            "WHERE CompanyID=@CompanyID AND LocationID=@LocationID " +
                            "AND SendNo=@SendNo AND Flag='U' " +
                            "AND ISNULL(BillNo,'')<>'' AND ISNULL(ARBillNo,'')<>'' " +
                            "ORDER BY BillNo",
                            new SqlParameter[]
                            {
                                new SqlParameter("@CompanyID", p_CompanyID),
                                new SqlParameter("@LocationID", p_LocationID),
                                new SqlParameter("@SendNo", p_SendNo)
                            });
                    }

                    if (V_dtFinalBills.Rows.Count == 0)
                        WriteFinalBillingAttachmentCopyLog(V_LogFile, "No final billing attachment rows found.");

                    foreach (DataRow V_drFinalBill in V_dtFinalBills.Rows)
                    {
                        string V_BillNo = Convert.ToString(V_drFinalBill["BillNo"]);
                        string V_ARBillNo = Convert.ToString(V_drFinalBill["ARBillNo"]);

                        try
                        {
                            using (var worker = new PIP_T_H_Billing())
                            {
                                worker.CompanyID = p_CompanyID;
                                worker.LocationID = p_LocationID;
                                worker.BillNo = V_BillNo;
                                worker.ARBillNo = V_ARBillNo;

                                worker._mainConnection.Open();
                                worker.Begintrans();

                                try
                                {
                                    worker.CopyAttachmentBillingJO(
                                        worker._mainConnection,
                                        worker._transaction,
                                        p_ApplicationPath);
                                    worker.CommitTrans();
                                }
                                catch
                                {
                                    worker.RollBackTrans();
                                    throw;
                                }
                            }

                            WriteFinalBillingAttachmentCopyLog(
                                V_LogFile,
                                "OK | BillNo=" + V_BillNo + " | ARBillNo=" + V_ARBillNo);
                        }
                        catch (Exception exBill)
                        {
                            WriteFinalBillingAttachmentCopyLog(
                                V_LogFile,
                                "FAILED | BillNo=" + V_BillNo + " | ARBillNo=" + V_ARBillNo + " | " + exBill);
                        }
                    }

                    WriteFinalBillingAttachmentCopyLog(V_LogFile, "COMPLETE");
                }
                catch (Exception ex)
                {
                    WriteFinalBillingAttachmentCopyLog(V_LogFile, "WORKER ERROR | " + ex);
                }
            });

            if (!V_Queued)
                WriteFinalBillingAttachmentCopyLog(V_LogFile, "FAILED TO QUEUE | ThreadPool rejected the work item.");
        }

        private static void WriteFinalBillingAttachmentCopyLog(string p_LogFile, string p_Message)
        {
            try
            {
                string V_LogFolder = Path.GetDirectoryName(p_LogFile);
                if (!Directory.Exists(V_LogFolder))
                    Directory.CreateDirectory(V_LogFolder);

                File.AppendAllText(
                    p_LogFile,
                    DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + " | " +
                    p_Message + Environment.NewLine);
            }
            catch (Exception) { }
        }

        public bool _GenerateFormBilling(string p_IncomeCode, DateTime p_BillDate, string p_BillNoFrom = "", string p_BillNoThru = "")
        {
            bool _retval = false;
            string pathName = HttpContext.Current.Request.ApplicationPath.Replace("/", "");
            string _url = "";
            using (var br=new WAL.BR.SysWebPrintReport())
            {
                br.MenuID = "422";
                br.ID = "785";
                if (br.SelectOneByPrintReportIDAndMenuID().Rows.Count > 0)
                {
                    br.AddParamPrintRpt("AppPath=" + pathName.Replace(PB.AppID, "THD"));
                    br.AddParamPrintRpt("SendNo=" + SendNo);
                    br.AddParamPrintRpt("CompanyID=" + CompanyID);
                    br.AddParamPrintRpt("LocationID=" + LocationID);
                    br.AddParamPrintRpt("IncomeCode=" + p_IncomeCode);
                    br.AddParamPrintRpt("BillingNoFrom=" + p_BillNoFrom);
                    br.AddParamPrintRpt("BillingNoThru=" + p_BillNoThru);
                    br.AddParamPrintRpt("Export=Y");
                    br.AddParamPrintRpt("BillDate=" + p_BillDate.ToString(GF.FormatDate4));
                    bool V_Breakdown = false;
                    if (p_IncomeCode != "TLC")
                    {
                        using (var br1=new WAL.BR.CF())
                        {
                            V_Breakdown = (br1.EQuery("SELECT * FROM SysWebCommonValue WHERE CommonGroup='BreakdownConsumption' AND ID=@CompanyID+@LocationID AND IsDelete=0 AND AppID='UTL'",
                            "@CompanyID=" + CompanyID + GF.Str2 + "@LocationID=" + LocationID).Rows.Count > 0);
                        }
                    }
                    br.AddParamPrintRpt("Breakdown=" + (V_Breakdown ? "Y" : ""));

                    string _fName = GF.SplitStr(br.FileName, GF.Str)[0];
                    string _domainUrl = "";
                    //using (var br1 = new WAL.BR.SysWebCommonValue())
                    //{
                    //    br1.AppID = "ALL";
                    //    br1.CommonGroup = "DomainNonWWW";
                    //    if (br1.SelectOneByCommonGroup().Rows.Count > 0)
                    //        _domainUrl = br1.ID;
                    //}
                    using (var ocf = new WAL.BR.CF())
                    {
                        DataTable dt = ocf.EQuery("SELECT * FROM SysWebCommonValue v WHERE v.AppID = 'ALL' AND v.CommonGroup = 'DomainNonWWW'");
                        if (dt.Rows.Count > 0)
                            _domainUrl = dt.Rows[0]["ID"] + "";
                    }
                    _url = br.UrlPrintRpt2(UpdateUser,
                                               br.Caption,
                                               br.SPName,
                                               _fName,
                                               true);
                    if (PB.UrlBase.Contains(_domainUrl))
                    {
                        string[] _u = _url.Split(new string[] { "//" }, StringSplitOptions.None)[1].Split(new char[] { '/' });
                        string _url1 = "http://";
                        for (int i = 0; i <= _u.Length - 1; i++)
                        {
                            if (i == 0)
                                _url1 += GF.GetValueByCaption(PB.ConStr, "server", ";");
                            else
                                _url1 += "/" + _u[i];
                        }
                        _url = _url1;
                    }

                }
                else
                {
                    throw new Exception("Print form ID not found");
                }
            }

            //try
            //{
            //    using (var aa = new System.Net.WebClient())
            //    {
            //        //aa.DownloadString(_url);
            //        aa.DownloadStringAsync(new Uri(_url));
            //        _retval = true;
            //    }
            //}
            //catch (Exception) {}

            //System.IO.File.WriteAllText(@"C:\Temp\Hangfire_Configured.txt", _url);
            System.Threading.ThreadPool.QueueUserWorkItem(o =>
            {
                try
                {
                    using (System.Net.WebClient client = new System.Net.WebClient())
                    {
                        string result = client.DownloadString(_url);
                        // Lanjut proses (misalnya log)
                    }
                }
                catch (Exception ex)
                {
                    // Optional: tulis ke log error
                }
            });

            return _retval;
        }

        #endregion

        #region " Class Property Declarations "
        public string CompanyID { get; set; }
        public string LocationID { get; set; }
        public string BillNo { get; set; }
        public string ARBillNo { get; set; }
        public DateTime ARBillDate { get; set; }
        public DateTime BillDate { get; set; }
        public string TenantID { get; set; }
        public string CurrencyID { get; set; }
        public string SuiteNo { get; set; }
        public string IncomeCode { get; set; }
        public decimal Quantity { get; set; }
        public string QuantityDesc { get; set; }
        public decimal Freq { get; set; }
        public string FreqDesc { get; set; }
        public decimal Price { get; set; }
        public decimal Amount { get; set; }
        public decimal VAT { get; set; }
        public int KeyHD { get; set; }
        public string UpdateUser { get; set; }
        public bool IsLumpsum { get; set; }
        public string CancelReason { get; set; }
        public int SeqNo { get; set; }
        public DateTime PeriodeFrom { get; set; }
        public DateTime PeriodeThru { get; set; }
        public string Description1 { get; set; }
        public string Description2 { get; set; }
        public string Description3 { get; set; }
        public DateTime UpdateDate { get; set; }
        public string Flag { get; set; }
        public string SendNo { get; set; }
        public string SendDate { get; set; }
        public int KeyHDAR { get; set; }
        #endregion
    }
}
