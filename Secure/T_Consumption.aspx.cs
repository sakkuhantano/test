using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

using System.Collections;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using WAL;
using System.IO;
//using System.Data.OleDb;

namespace UTL1.Secure
{
    public partial class T_Consumption : WAL.PB, WAL.I_ToolBar_2
    {
        #region Variables
        public const string _MenuID = "13012";
        private const string _companyIdKTA = "N00042032";
        #endregion


        #region Control Events
        protected void Page_Load(object sender, System.EventArgs e)
        {
            if (!IsPostBack)
            {
                // 0 : cache null   1 : otorisasi menu (true)   2 : otorisasi menu (false)
                if (base.AllowRead(_MenuID) == 2)
                    throw new Exception(WAL.GF.MSG_ACCESS_DENIED);
                Master.Mn_lit_Title = WAL.PB.AppID + " -> " + ((DataSet)Session[GF.Key_CacheLoggedOnUser]).Tables["UserGroupMenu"].Select("MenuID='" + _MenuID + "'")[0]["Description"];

                string _infoID = F_QS_InfoID();
                if (_infoID != "" && _infoID.Contains("[Page]_"))
                {
                    string V_EmployeeID = GF.SplitStr(_infoID, "_")[1];
                    string V_FullFolder = (GF.Path_FolerView() + "\\" + V_EmployeeID);
                    string V_FullFolderFileNameType = (GF.Path_FolerView() + "\\" + V_EmployeeID + "\\" + _infoID + "." + "txt");
                    string V_Token = "";
                    try
                    {
                        V_Token = File.ReadAllText(V_FullFolderFileNameType);
                    }
                    catch (Exception) { }
                    
                    if (V_Token == "")
                    {
                        throw new Exception("YOU ARE NOT AUTHORIZED TO VIEW CONTENTS OF THIS PAGE.");
                    }

                    // MeterNo=0001[ASP]Type=ELC[ASP]Period=31-03-2025
                    GF.SelectListItem(ref ddlType, GF.GetValueByCaption(V_Token, "Type"));
                    ddlType_SelectedIndexChanged(null, null);
                    txtMeterNo.Text = GF.GetValueByCaption(V_Token, "MeterNo");
                    txtActivePeriod.Text = GF.GetValueByCaption(V_Token, "Period");
                    ddlType.Enabled = false;
                    txtMeterNo.ReadOnly = true;
                    InitToolbar(false);
                    Master.Mn_VisibleMenu(false);
                    _Open();
                    Directory.Delete(V_FullFolder, true);
                }
                else
                {
                    InitToolbar();
                    _PrepareScreen();
                    GF.SelectListItem(ref ddlType, "ELC");
                    ddlType_SelectedIndexChanged(null, null);
                }
                

            }
        }
        protected void ddlType_SelectedIndexChanged(object sender, EventArgs e)
        {
            mv_1.SetActiveView((View)mv_1.FindControl((ddlType.SelectedValue == "ELC" ? "mv_1_1" : (ddlType.SelectedValue == "AIR" ? "mv_1_2" : "mv_1_3"))));
            _PrepareScreen();
        }
        protected void lbtn_PreRender(object sender, EventArgs e)
        {
            GF.AddAttdisabled_2(sender);
        }
        protected void lbtn_Cancel_Click(object sender, EventArgs e)
        {
            mv_0.SetActiveView((View)mv_0.FindControl("Vw_mv_0_Blank"));
            pnlDelete.Visible = false;
        }
        public void Toolbar_Click(object sender, ToolBarEventArgs_2 e)
        {
            switch (e.ToolbarItem)
            {
                case ToolbarItem_2.New:
                    _PrepareScreen();
                    GF.Focus(this, txtMeterNo.ClientID);
                    break;
                case ToolbarItem_2.Save:
                    _Save();
                    break;
                case ToolbarItem_2.Previous:
                    _Open(RecStatus.Previous);
                    GF.Focus(this, txtMeterNo.ClientID);
                    break;
                case ToolbarItem_2.Next:
                    _Open(RecStatus.Next);
                    GF.Focus(this, txtMeterNo.ClientID);
                    break;
                case ToolbarItem_2.Delete:
                    mv_0.SetActiveView((View)mv_0.FindControl("Vw_mv_0_Delete"));
                    pnlDelete.Visible = true;
                    pnlDelete.Attributes.Add("class", "modal fade");

                    //_Delete();
                    break;
            }
        }
        protected void TextBox_TextChanged(object sender, System.EventArgs e)
        {
            TextBox a = (TextBox)sender;
            switch (a.ID)
            {
                case "TextBox6":
                    switch (a.Text)
	                {
                        case "Y":
                            _CalculateCharges();
                            break;
                        case "DELETE":
                        case "REOPENED":
                            _Delete(a.Text);
                            break;
                        default:
                            _Open();
                            break;
	                }
                    break;
                case "txtMeterNo":
                    _Open();
                    break;
                case "txtEndingELC1":
                case "txtEndingELC2":
                case "txtEndingAIR":
                case "txtEndingGAS":
                    {
                        string _errMsg = "";
                        if (a.Text == "")
                            _errMsg = a.ID.Replace("txt", "") + " cannot empty...";
                        else if (!GF.IsNumeric(a.Text))
                            _errMsg = a.ID.Replace("txt", "") + " must be numeric...";
                        GF.Focus(this, a.ClientID);
                        if (_errMsg != "")
                        {
                            GF.MsgBox(this, _errMsg);
                            return;
                        }
                        if (((a.ID == "txtEndingELC1" && Convert.ToDecimal(txtEndingELC1.Text).CompareTo(Convert.ToDecimal(txtBeginningELC1.Text)) < 0)
                            ||
                            (a.ID == "txtEndingELC2" && Convert.ToDecimal(txtEndingELC2.Text).CompareTo(Convert.ToDecimal(txtBeginningELC2.Text)) < 0)
                            ||
                            (a.ID == "txtEndingAIR" && Convert.ToDecimal(txtEndingAIR.Text).CompareTo(Convert.ToDecimal(txtBeginningAIR.Text)) < 0)
                            ||
                            (a.ID == "txtEndingGAS" && Convert.ToDecimal(txtEndingGAS.Text).CompareTo(Convert.ToDecimal(txtBeginningGAS.Text)) < 0)) 
                            && TextBox6.Text == "")
                        {
                            GF.ConfirmMsg(p_AspxPage: this,
                                        p_ControlID: TextBox6.ClientID,
                                        p_Msg: "Ending is less than Beginning...<br/>Are you sure want to continue ?",
                                        p_MB_VS: "BS-5.3.0", p_ReturnValue: "Y");
                            string s = "$('#SCBOXBS .modal-footer :contains(\"No\")').on('click', function() { " +
                                        "  $(\"#ContentPlaceHolder1_TextBox6\").val('N'); " +
                                        "  __doPostBack('ContentPlaceHolder1_TextBox6', ''); " +
                                        "});";
                            ClientScript.RegisterStartupScript(this.GetType(), "script", s, true);
                            return;
                        }
                        a.Text = Convert.ToDecimal(a.Text).ToString(GF.FormatCurrency2);
                        _CalculateCharges();
                    }
                    break;
            }
        }


        #endregion

        #region Main Function (CRUD)
        private void InitToolbar(bool a=true)
        {
            Master.TB_VisibleToolbar(true);
            Master.TB_VisibleButton(ToolbarItem_2.New, a);
            Master.TB_VisibleButton(ToolbarItem_2.Save, true);
            Master.TB_VisibleButton(ToolbarItem_2.Delete, true);
            Master.TB_VisibleButton(ToolbarItem_2.Previous, a);
            Master.TB_VisibleButton(ToolbarItem_2.Next, a);
            //Master.TB_IsConfirmMessage(ToolbarItem_2.Save, false);
            Master.TB_IsConfirmMessage(ToolbarItem_2.Delete, false);
        }   
        private void _PrepareScreen(bool _new = true)
        {
            txtBeginningELC1.Text = txtEndingELC1.Text = txtUsageELC1.Text = "0.00";
            txtBeginningELC2.Text = txtEndingELC2.Text = txtUsageELC2.Text = txtWattage.Text = "0.00";
            txtFeeMeterELC.Text = txtFeeUsage1.Text = txtFeeUsage2.Text = txtFeeAdminELC.Text = txtFeeBPJU.Text = txtTotalAmountELC.Text = "0.00";
            txtBeginningAIR.Text = txtEndingAIR.Text = txtMeterUsageAIR.Text = txtPipeSize.Text = txtFeeMeterAIR.Text = "0.00";
            txtFeeMaintenance.Text = txtFeeUsage.Text = txtFeeAdminAIR.Text = txtTotalAmountAIR.Text = txtMeterUsageGAS.Text = "0.00";
            txtBeginningGAS.Text = txtEndingGAS.Text = txtTotalAmountGAS.Text = "0.00";
            TextBox6.Text = txt_H_UpdateDate.Text = lblStatus.Text = "";
            txtTenantID.Text = txtTenantName.Text = txtSuiteNo.Text = txtRateGroup.Text = txtMeterFactor.Text = txtRateGroupDesc.Text = "";
            lBtnMeterNo.Attributes.Add("onClick", GF.JSOpenSearchList_2("34", "Meter No", txtMeterNo.ClientID, false, Master.Mn_CompanyID + GF.Str + ";" + Master.Mn_LocationID + GF.Str + ";" + ddlType.SelectedValue + GF.Str + ";" + GF.Str + ";" + GF.Str, true, 0, "1000", "600"));
            txtMeterNo.Attributes.Add("onKeyDown", GF.JSOpenSearchList_2("34", "Meter No", txtMeterNo.ClientID, true, Master.Mn_CompanyID + GF.Str + ";" + Master.Mn_LocationID + GF.Str + ";" + ddlType.SelectedValue + GF.Str + ";" + GF.Str + ";" + GF.Str, true, 0, "1000", "600"));
            txtEndingELC2.ReadOnly = false;
            txtRemark.Text = txtPeriod.Text = txtFileNames.Text = "";
            F_ClearConsumptionPhotos();
            if (_new)
            {
                Master.TB_EnableButton(ToolbarItem_2.Delete, false);
                Master.TB_EnableButton(ToolbarItem_2.Save, true);
                txtActivePeriod.Text = GF.ActivePeriod("UTL" + Master.Mn_CompanyID + Master.Mn_LocationID).ToString(GF.FormatDate);
                txtMeterNo.Text = "";
            }
            mv_0.SetActiveView((View)mv_1.FindControl("Vw_mv_0_Blank"));
            GF.Focus(this, txtMeterNo.ClientID, "BS-5.3.0");
        }
        private bool _ValidSave()
        {
            string _strmsg = string.Empty;

            if (txtMeterNo.Text == "")
                _strmsg = "Meter No must be filled..";

            if (_strmsg.Trim() != string.Empty)
            {
                GF.MsgBox(this, _strmsg, "BS-5.3.0");
                return false;
            }

            return true;
        }
        
        private bool _Save()
        {
            if (!_ValidSave())
                return false;

            string _errMsg = "";
            using (var br = new WAL.BR.CF())
            {
                SqlParameter[] _prm = new SqlParameter[] 
                {
                    new SqlParameter("@p_Tipe", "12"),
                    new SqlParameter("@p_CompanyID", Master.Mn_CompanyID),
                    new SqlParameter("@p_LocationID", Master.Mn_LocationID),
                    new SqlParameter("@p_MeterNo", txtMeterNo.Text),
                    new SqlParameter("@p_Period", GF.CDate(txtActivePeriod.Text)),
                    new SqlParameter("@p_IncomeCode", ddlType.SelectedValue),
                    new SqlParameter("@p_Ending1", Convert.ToDecimal((ddlType.SelectedValue == "ELC" ? txtEndingELC1.Text : (ddlType.SelectedValue == "AIR" ? txtEndingAIR.Text : txtEndingGAS.Text)))),
                    new SqlParameter("@p_Ending2", (ddlType.SelectedValue == "ELC" ? Convert.ToDecimal(txtEndingELC2.Text) : 0)),
                    new SqlParameter("@p_LastStatusTransDate", (txt_H_UpdateDate.Text == "" ? GF.MinDate() : Convert.ToDateTime(txt_H_UpdateDate.Text))),
                    new SqlParameter("@p_UpdateUser", Master.Mn_EmployeeID)
                };
                DataTable dt = br.EQueryP(p_CommandText: "spUTL_T_Consumption_Update", p_ListParam: _prm, p_IsSP: true, p_IsWithBeginTrans: true);
                _errMsg = dt.Rows[0]["ErrMsg"] + "";
                if (_errMsg != "")
                {
                    GF.MsgBox(this, _errMsg, "BS-5.3.0");
                    return false;
                }
                _Open();
                if (F_QS_InfoID() != "")
                    _RefreshGridOpener();
                
            }
            return true;
        }

        private void _Delete(string _statusDelete)
        {
            string _errMsg = "";
            if (txtFileNames.Text != "")
            {
                try
                {
                    string v_root = HttpContext.Current.Request.ApplicationPath.Replace("/", "");
                    string v_tblname = (ddlType.SelectedValue == "ELC" ? "UTL_T_ELC_Consumption" : (ddlType.SelectedValue == "AIR" ? "UTL_T_WTR_Consumption" : "UTL_T_GAS_Consumption"));
                    string pathupload = PB.Path_WebFolder1 + v_root + "\\" + v_tblname + "\\" + Master.Mn_CompanyID + "_" + Master.Mn_LocationID + "\\" + GF.CDate(txtPeriod.Text).ToString(GF.FormatYearMonth3) + "\\";
                    foreach (string photoName in F_ParseConsumptionPhotoNames(txtFileNames.Text))
                    {
                        string photoPath = Path.Combine(pathupload, photoName);
                        if (File.Exists(photoPath))
                            File.Delete(photoPath);
                    }
                }
                catch (Exception ex) { }
            }
            using (var br = new WAL.BR.CF())
            {

                SqlParameter[] _prm = new SqlParameter[] 
                {
                    new SqlParameter("@p_CompanyID", Master.Mn_CompanyID),
                    new SqlParameter("@p_LocationID", Master.Mn_LocationID),
                    new SqlParameter("@p_UpdateUser", Master.Mn_EmployeeID),
                    new SqlParameter("@p_MeterNo", txtMeterNo.Text),
                    new SqlParameter("@p_Period", GF.CDate(txtActivePeriod.Text)),
                    new SqlParameter("@p_IncomeCode", ddlType.SelectedValue),
                    new SqlParameter("@p_LastStatusTransDate", (txt_H_UpdateDate.Text == "" ? GF.MinDate() : Convert.ToDateTime(txt_H_UpdateDate.Text))),
                    new SqlParameter("@p_Tipe", "3"),
                    new SqlParameter("@p_DeletedStatus", _statusDelete)
                };
                DataTable dt = br.EQueryP("spUTL_T_Consumption_Update", _prm, true);
                _errMsg = dt.Rows[0]["ErrMsg"] + "";
                lbtn_Cancel_Click(lbtn_Cancel.ClientID, null);
                if (_errMsg != "")
                {
                    GF.MsgBox(this, _errMsg, "BS-5.3.0");
                }
                else
                {
                    if (F_QS_InfoID() != "")
                        _RefreshGridOpener();
                    _PrepareScreen();
                    GF.MsgBox(this, "Data has been deleted...", "BS-5.3.0");
                }
            }
            GF.Focus(this, txtMeterNo.ClientID);
            return;
        }

        #endregion

        #region Private Functions
        //private string F_QS_MenuID()
        //{
        //    string _retval = "";

        //    try
        //    {
        //        string[] V_QS = GF.SplitStr(Convert.ToString(Request.QueryString["mid"]), GF.Str2);
        //        _retval = V_QS[0];
        //    }
        //    catch (Exception e) { }

        //    return _retval;
        //}
        private string F_QS_InfoID()
        {
            string _retval = "";

            try
            {
                string V_QS = GF.GetString(Request.QueryString["infoid"]);
                _retval = V_QS;
            }
            catch (Exception e) { }

            return _retval;
        }
        //private void _OpenTenant()
        //{
        //    using (var br = new BRC.THD_M_GeneralInformation() { CompanyID = Master.Mn_CompanyID, LocationID = Master.Mn_LocationID, TenantID = txtTenantID.Text })
        //    {
        //        if (br.SelectOne().Rows.Count > 0)
        //        {
        //            txtTenantID.Text = br.TenantID;
        //            txtTenantName.Text = (Master.Mn_LocationID == "L01" && Master.Mn_CompanyID != _companyIdKTA ? br.TradeName : br.TenantName);
        //        }
        //        else
        //        {
        //            txtTenantID.Text = string.Empty;
        //            txtTenantName.Text = string.Empty;
        //        }
        //        GF.Focus(this, txtTenantID.ClientID);
        //    }
        //}
        private void _CalculateCharges()
        {
            SqlParameter[] _prm = new SqlParameter[] 
                {
                    new SqlParameter("@p_CompanyID", Master.Mn_CompanyID),
                    new SqlParameter("@p_LocationID", Master.Mn_LocationID),
                    new SqlParameter("@p_MeterNo", txtMeterNo.Text),
                    new SqlParameter("@p_IncomeCode", ddlType.SelectedValue),
                    new SqlParameter("@p_Period", GF.CDate(txtActivePeriod.Text)),
                    new SqlParameter("@p_Tipe", "61"),
                    new SqlParameter("@p_Ending1", (ddlType.SelectedValue == "ELC" ? Convert.ToDecimal(txtEndingELC1.Text) : (ddlType.SelectedValue == "AIR" ? Convert.ToDecimal(txtEndingAIR.Text) : Convert.ToDecimal(txtEndingGAS.Text)))),
                    new SqlParameter("@p_Ending2", (ddlType.SelectedValue == "ELC" ? Convert.ToDecimal(txtEndingELC2.Text) : 0))
                };

            using (var br = new WAL.BR.CF())
            {
                DataTable dt = br.EQueryP("spUTL_T_Consumption_Update", _prm, true);
                if (ddlType.SelectedValue == "ELC")
                {
                    txtEndingELC1.Text = Convert.ToDecimal(dt.Rows[0]["Ending1"]).ToString(GF.FormatCurrency2);
                    txtEndingELC2.Text = Convert.ToDecimal(dt.Rows[0]["Ending2"]).ToString(GF.FormatCurrency2);
                    txtUsageELC1.Text = Convert.ToDecimal(dt.Rows[0]["MeterUsage1"]).ToString(GF.FormatCurrency2);
                    txtUsageELC2.Text = Convert.ToDecimal(dt.Rows[0]["MeterUsage2"]).ToString(GF.FormatCurrency2);
                    txtFeeMeterELC.Text = Convert.ToDecimal(dt.Rows[0]["FeeMeter"]).ToString(GF.F_FormatCurrency(Master.Mn_HomeCurrencyID, Master.Mn_HomeCurrencyID, Convert.ToInt32(Master.Mn_HomeDecimal), Master.Mn_ForeignCurrencyID, Convert.ToInt32(Master.Mn_ForeignDecimal)));
                    txtFeeUsage1.Text = Convert.ToDecimal(dt.Rows[0]["FeeUsage1"]).ToString(GF.F_FormatCurrency(Master.Mn_HomeCurrencyID, Master.Mn_HomeCurrencyID, Convert.ToInt32(Master.Mn_HomeDecimal), Master.Mn_ForeignCurrencyID, Convert.ToInt32(Master.Mn_ForeignDecimal)));
                    txtFeeUsage2.Text = Convert.ToDecimal(dt.Rows[0]["FeeUsage2"]).ToString(GF.F_FormatCurrency(Master.Mn_HomeCurrencyID, Master.Mn_HomeCurrencyID, Convert.ToInt32(Master.Mn_HomeDecimal), Master.Mn_ForeignCurrencyID, Convert.ToInt32(Master.Mn_ForeignDecimal)));
                    txtFeeAdminELC.Text = Convert.ToDecimal(dt.Rows[0]["FeeAdmin"]).ToString(GF.F_FormatCurrency(Master.Mn_HomeCurrencyID, Master.Mn_HomeCurrencyID, Convert.ToInt32(Master.Mn_HomeDecimal), Master.Mn_ForeignCurrencyID, Convert.ToInt32(Master.Mn_ForeignDecimal)));
                    txtFeeBPJU.Text = Convert.ToDecimal(dt.Rows[0]["FeeBPJU"]).ToString(GF.F_FormatCurrency(Master.Mn_HomeCurrencyID, Master.Mn_HomeCurrencyID, Convert.ToInt32(Master.Mn_HomeDecimal), Master.Mn_ForeignCurrencyID, Convert.ToInt32(Master.Mn_ForeignDecimal)));
                    txtTotalAmountELC.Text = Convert.ToDecimal(dt.Rows[0]["TotalAmount"]).ToString(GF.F_FormatCurrency(Master.Mn_HomeCurrencyID, Master.Mn_HomeCurrencyID, Convert.ToInt32(Master.Mn_HomeDecimal), Master.Mn_ForeignCurrencyID, Convert.ToInt32(Master.Mn_ForeignDecimal)));
                }
                else if (ddlType.SelectedValue == "AIR")
                {
                    txtEndingAIR.Text = Convert.ToDecimal(dt.Rows[0]["Ending"]).ToString(GF.FormatCurrency2);
                    txtMeterUsageAIR.Text = Convert.ToDecimal(dt.Rows[0]["MeterUsage"]).ToString(GF.FormatCurrency2);
                    txtFeeMeterAIR.Text = Convert.ToDecimal(dt.Rows[0]["FeeMeter"]).ToString(GF.F_FormatCurrency(Master.Mn_HomeCurrencyID, Master.Mn_HomeCurrencyID, Convert.ToInt32(Master.Mn_HomeDecimal), Master.Mn_ForeignCurrencyID, Convert.ToInt32(Master.Mn_ForeignDecimal)));
                    txtFeeMaintenance.Text = Convert.ToDecimal(dt.Rows[0]["FeeMaintenance"]).ToString(GF.F_FormatCurrency(Master.Mn_HomeCurrencyID, Master.Mn_HomeCurrencyID, Convert.ToInt32(Master.Mn_HomeDecimal), Master.Mn_ForeignCurrencyID, Convert.ToInt32(Master.Mn_ForeignDecimal)));
                    txtFeeUsage.Text = Convert.ToDecimal(dt.Rows[0]["FeeUsage"]).ToString(GF.F_FormatCurrency(Master.Mn_HomeCurrencyID, Master.Mn_HomeCurrencyID, Convert.ToInt32(Master.Mn_HomeDecimal), Master.Mn_ForeignCurrencyID, Convert.ToInt32(Master.Mn_ForeignDecimal)));
                    txtFeeAdminAIR.Text = Convert.ToDecimal(dt.Rows[0]["FeeAdmin"]).ToString(GF.F_FormatCurrency(Master.Mn_HomeCurrencyID, Master.Mn_HomeCurrencyID, Convert.ToInt32(Master.Mn_HomeDecimal), Master.Mn_ForeignCurrencyID, Convert.ToInt32(Master.Mn_ForeignDecimal)));
                    txtTotalAmountAIR.Text = Convert.ToDecimal(dt.Rows[0]["TotalAmount"]).ToString(GF.F_FormatCurrency(Master.Mn_HomeCurrencyID, Master.Mn_HomeCurrencyID, Convert.ToInt32(Master.Mn_HomeDecimal), Master.Mn_ForeignCurrencyID, Convert.ToInt32(Master.Mn_ForeignDecimal)));
                }
                else
                {
                    txtEndingGAS.Text = Convert.ToDecimal(dt.Rows[0]["Ending"]).ToString(GF.FormatCurrency2);
                    txtMeterUsageGAS.Text = Convert.ToDecimal(dt.Rows[0]["MeterUsage"]).ToString(GF.FormatCurrency2);
                    txtTotalAmountGAS.Text = Convert.ToDecimal(dt.Rows[0]["TotalAmount"]).ToString(GF.F_FormatCurrency(Master.Mn_HomeCurrencyID, Master.Mn_HomeCurrencyID, Convert.ToInt32(Master.Mn_HomeDecimal), Master.Mn_ForeignCurrencyID, Convert.ToInt32(Master.Mn_ForeignDecimal)));
                }
            }
        }
        private void _Open(RecStatus recStatus = RecStatus.Current)
        {
            using (var br = new WAL.BR.CF())
            {
                SqlParameter[] _prm = new SqlParameter[] 
                {
                    new SqlParameter("@p_CompanyID", Master.Mn_CompanyID),
                    new SqlParameter("@p_LocationID", Master.Mn_LocationID),
                    new SqlParameter("@p_MeterNo", txtMeterNo.Text),
                    new SqlParameter("@p_IncomeCode", ddlType.SelectedValue),
                    new SqlParameter("@p_Period", GF.CDate(txtActivePeriod.Text)),
                    new SqlParameter("@p_Tipe", "5" + (recStatus == RecStatus.Next ? "1" : (recStatus == RecStatus.Previous ? "2" : "0")))
                };
                DataTable dt = br.EQueryP("spUTL_T_Consumption_Update", _prm, true);
                bool _lNew = true;
                TextBox6.Text = "";
                if (dt.Rows.Count > 0)
                {
                    txt_H_UpdateDate.Text = Convert.ToDateTime(dt.Rows[0]["UpdateDate"]).ToString("yyyy-MM-dd HH:mm:ss.fff");
                    GF.Focus(this, txtMeterNo.ClientID, "BS-5.3.0");
                    _lNew = false;
                    //Master.TB_SetConfirmMessage(ToolbarItem_2.Delete, true, "Are you sure you want to Delete this selected data ?");
                    Master.TB_SetConfirmMessage(ToolbarItem_2.Save, true, "Are you sure you want to Save ?");
                    lblStatus.Text = (GF.GetString(dt.Rows[0]["SendNo"]) != "" ? "SENT" : "");
                    if (lblStatus.Text != "")
                    {
                        Master.TB_EnableButton(ToolbarItem_2.Save, false);
                        Master.TB_EnableButton(ToolbarItem_2.Delete, false);
                        mv_0.SetActiveView((View)mv_1.FindControl("Vw_mv_0_PopupStatus"));
                    }
                    else
                    {
                        Master.TB_EnableButton(ToolbarItem_2.Save, true);
                        Master.TB_EnableButton(ToolbarItem_2.Delete, true);
                        mv_0.SetActiveView((View)mv_1.FindControl("Vw_mv_0_Blank"));
                    }
                }
                else
                {
                    _lNew = true;
                    _PrepareScreen(false);
                    Master.TB_EnableButton(ToolbarItem_2.Delete, false);
                    Master.TB_EnableButton(ToolbarItem_2.Save, true);
                    _prm = new SqlParameter[] 
                    {
                        new SqlParameter("@p_CompanyID", Master.Mn_CompanyID),
                        new SqlParameter("@p_LocationID", Master.Mn_LocationID),
                        new SqlParameter("@p_MeterNo", txtMeterNo.Text),
                        new SqlParameter("@p_IncomeCode", ddlType.SelectedValue),
                        new SqlParameter("@p_Period", GF.CDate(txtActivePeriod.Text)),
                        new SqlParameter("@p_Tipe", "60")
                    };
                    dt = br.EQueryP("spUTL_T_Consumption_Update", _prm, true);
                }
                if (_lNew && dt.Rows.Count == 0)
                    _PrepareScreen();
                else
                {
                    txtMeterNo.Text = dt.Rows[0]["MeterNo"] + "";
                    txtTenantID.Text = dt.Rows[0]["TenantID"] + "";
                    txtSuiteNo.Text = dt.Rows[0]["SuiteNo"] + "";
                    txtTenantName.Text = (Master.Mn_LocationID == "L01" && Master.Mn_CompanyID != _companyIdKTA ? dt.Rows[0]["TradeName"] + "" : dt.Rows[0]["TenantName"] + "");
                    txtRateGroup.Text = dt.Rows[0]["RateGroup"] + "";
                    F_OpenRateGroup();
                    txtMeterFactor.Text = Convert.ToDecimal(dt.Rows[0]["MeterFactor"]).ToString(GF.FormatCurrency2);
                    if (!_lNew) 
                    {
                        txtRemark.Text = dt.Rows[0]["Remark"] + "";
                        txtFileNames.Text = Convert.ToString(dt.Rows[0]["FileName"]);
                        DateTime photoPeriod = Convert.ToDateTime(dt.Rows[0]["Period"]);
                        txtPeriod.Text = photoPeriod.ToString(GF.FormatDate);
                        F_BindConsumptionPhotos(txtFileNames.Text, photoPeriod);
                    }
                    else
                    {
                        F_ClearConsumptionPhotos();
                        txtRemark.Text = txtPeriod.Text = txtFileNames.Text = "";
                    }
                    if (ddlType.SelectedValue == "ELC")
                    {
                        txtBeginningELC1.Text = Convert.ToDecimal(dt.Rows[0]["Beginning1"]).ToString(GF.FormatCurrency2);
                        txtBeginningELC2.Text = Convert.ToDecimal(dt.Rows[0]["Beginning2"]).ToString(GF.FormatCurrency2);
                        txtEndingELC1.Text = Convert.ToDecimal(dt.Rows[0]["Ending1"]).ToString(GF.FormatCurrency2);
                        txtEndingELC2.Text = Convert.ToDecimal(dt.Rows[0]["Ending2"]).ToString(GF.FormatCurrency2);
                        txtUsageELC1.Text = Convert.ToDecimal(dt.Rows[0]["MeterUsage1"]).ToString(GF.FormatCurrency2);
                        txtUsageELC2.Text = Convert.ToDecimal(dt.Rows[0]["MeterUsage2"]).ToString(GF.FormatCurrency2);
                        txtWattage.Text = Convert.ToDecimal(dt.Rows[0]["Wattage"]).ToString(GF.FormatCurrency2);
                        txtFeeMeterELC.Text = Convert.ToDecimal(dt.Rows[0]["FeeMeter"]).ToString(GF.F_FormatCurrency(Master.Mn_HomeCurrencyID, Master.Mn_HomeCurrencyID, Convert.ToInt32(Master.Mn_HomeDecimal), Master.Mn_ForeignCurrencyID, Convert.ToInt32(Master.Mn_ForeignDecimal)));
                        txtFeeUsage1.Text = Convert.ToDecimal(dt.Rows[0]["FeeUsage1"]).ToString(GF.F_FormatCurrency(Master.Mn_HomeCurrencyID, Master.Mn_HomeCurrencyID, Convert.ToInt32(Master.Mn_HomeDecimal), Master.Mn_ForeignCurrencyID, Convert.ToInt32(Master.Mn_ForeignDecimal)));
                        txtFeeUsage2.Text = Convert.ToDecimal(dt.Rows[0]["FeeUsage2"]).ToString(GF.F_FormatCurrency(Master.Mn_HomeCurrencyID, Master.Mn_HomeCurrencyID, Convert.ToInt32(Master.Mn_HomeDecimal), Master.Mn_ForeignCurrencyID, Convert.ToInt32(Master.Mn_ForeignDecimal)));
                        txtFeeAdminELC.Text = Convert.ToDecimal(dt.Rows[0]["FeeAdmin"]).ToString(GF.F_FormatCurrency(Master.Mn_HomeCurrencyID, Master.Mn_HomeCurrencyID, Convert.ToInt32(Master.Mn_HomeDecimal), Master.Mn_ForeignCurrencyID, Convert.ToInt32(Master.Mn_ForeignDecimal)));
                        txtFeeBPJU.Text = Convert.ToDecimal(dt.Rows[0]["FeeBPJU"]).ToString(GF.F_FormatCurrency(Master.Mn_HomeCurrencyID, Master.Mn_HomeCurrencyID, Convert.ToInt32(Master.Mn_HomeDecimal), Master.Mn_ForeignCurrencyID, Convert.ToInt32(Master.Mn_ForeignDecimal)));
                        txtTotalAmountELC.Text = Convert.ToDecimal(dt.Rows[0]["TotalAmount"]).ToString(GF.F_FormatCurrency(Master.Mn_HomeCurrencyID, Master.Mn_HomeCurrencyID, Convert.ToInt32(Master.Mn_HomeDecimal), Master.Mn_ForeignCurrencyID, Convert.ToInt32(Master.Mn_ForeignDecimal)));
                        txtEndingELC2.ReadOnly = (dt.Rows[0]["WBP"] + "" != "Y");
                        GF.Focus(this, txtEndingELC1.ClientID);
                    }
                    else if (ddlType.SelectedValue == "AIR")
                    {
                        txtBeginningAIR.Text = Convert.ToDecimal(dt.Rows[0]["Beginning"]).ToString(GF.FormatCurrency2);
                        txtEndingAIR.Text = Convert.ToDecimal(dt.Rows[0]["Ending"]).ToString(GF.FormatCurrency2);
                        txtMeterUsageAIR.Text = Convert.ToDecimal(dt.Rows[0]["MeterUsage"]).ToString(GF.FormatCurrency2);
                        txtPipeSize.Text = Convert.ToDecimal(dt.Rows[0]["PipeSize"]).ToString(GF.FormatCurrency2);
                        txtFeeMeterAIR.Text = Convert.ToDecimal(dt.Rows[0]["FeeMeter"]).ToString(GF.F_FormatCurrency(Master.Mn_HomeCurrencyID, Master.Mn_HomeCurrencyID, Convert.ToInt32(Master.Mn_HomeDecimal), Master.Mn_ForeignCurrencyID, Convert.ToInt32(Master.Mn_ForeignDecimal)));
                        txtFeeMaintenance.Text = Convert.ToDecimal(dt.Rows[0]["FeeMaintenance"]).ToString(GF.F_FormatCurrency(Master.Mn_HomeCurrencyID, Master.Mn_HomeCurrencyID, Convert.ToInt32(Master.Mn_HomeDecimal), Master.Mn_ForeignCurrencyID, Convert.ToInt32(Master.Mn_ForeignDecimal)));
                        txtFeeUsage.Text = Convert.ToDecimal(dt.Rows[0]["FeeUsage"]).ToString(GF.F_FormatCurrency(Master.Mn_HomeCurrencyID, Master.Mn_HomeCurrencyID, Convert.ToInt32(Master.Mn_HomeDecimal), Master.Mn_ForeignCurrencyID, Convert.ToInt32(Master.Mn_ForeignDecimal)));
                        txtFeeAdminAIR.Text = Convert.ToDecimal(dt.Rows[0]["FeeAdmin"]).ToString(GF.F_FormatCurrency(Master.Mn_HomeCurrencyID, Master.Mn_HomeCurrencyID, Convert.ToInt32(Master.Mn_HomeDecimal), Master.Mn_ForeignCurrencyID, Convert.ToInt32(Master.Mn_ForeignDecimal)));
                        txtTotalAmountAIR.Text = Convert.ToDecimal(dt.Rows[0]["TotalAmount"]).ToString(GF.F_FormatCurrency(Master.Mn_HomeCurrencyID, Master.Mn_HomeCurrencyID, Convert.ToInt32(Master.Mn_HomeDecimal), Master.Mn_ForeignCurrencyID, Convert.ToInt32(Master.Mn_ForeignDecimal)));
                        GF.Focus(this, txtEndingAIR.ClientID);
                    }
                    else
                    {
                        txtBeginningGAS.Text = Convert.ToDecimal(dt.Rows[0]["Beginning"]).ToString(GF.FormatCurrency2);
                        txtEndingGAS.Text = Convert.ToDecimal(dt.Rows[0]["Ending"]).ToString(GF.FormatCurrency2);
                        txtMeterUsageGAS.Text = Convert.ToDecimal(dt.Rows[0]["MeterUsage"]).ToString(GF.FormatCurrency2);
                        txtTotalAmountGAS.Text = Convert.ToDecimal(dt.Rows[0]["TotalAmount"]).ToString(GF.F_FormatCurrency(Master.Mn_HomeCurrencyID, Master.Mn_HomeCurrencyID, Convert.ToInt32(Master.Mn_HomeDecimal), Master.Mn_ForeignCurrencyID, Convert.ToInt32(Master.Mn_ForeignDecimal)));
                        GF.Focus(this, txtEndingGAS.ClientID);
                    }
                }

            }
        }
        private List<string> F_ParseConsumptionPhotoNames(string fileNames)
        {
            List<string> result = new List<string>();
            if (String.IsNullOrWhiteSpace(fileNames))
                return result;

            string[] parts = fileNames.Split(new[] { ';' }, StringSplitOptions.RemoveEmptyEntries);
            foreach (string part in parts)
            {
                string fileName = Path.GetFileName((part ?? "").Trim());
                if (String.IsNullOrWhiteSpace(fileName) || result.Contains(fileName))
                    continue;

                result.Add(fileName);
                if (result.Count == 2)
                    break;
            }
            return result;
        }

        private void F_ClearConsumptionPhotos()
        {
            div_photo.Visible = false;

            divPhoto1.Visible = false;
            hlPhoto1.Visible = false;
            hlPhoto1.NavigateUrl = "";
            imgPhoto1.ImageUrl = "";

            divPhoto2.Visible = false;
            hlPhoto2.Visible = false;
            hlPhoto2.NavigateUrl = "";
            imgPhoto2.ImageUrl = "";
        }

        private void F_BindConsumptionPhotos(string fileNames, DateTime period)
        {
            F_ClearConsumptionPhotos();

            List<string> photos = F_ParseConsumptionPhotoNames(fileNames);
            if (photos.Count == 0)
                return;

            string folderUrl = F_Url_FolderView(period);

            hlPhoto1.NavigateUrl = folderUrl + Uri.EscapeDataString(photos[0]);
            imgPhoto1.ImageUrl = hlPhoto1.NavigateUrl;
            hlPhoto1.Visible = true;
            divPhoto1.Visible = true;

            if (photos.Count > 1)
            {
                hlPhoto2.NavigateUrl = folderUrl + Uri.EscapeDataString(photos[1]);
                imgPhoto2.ImageUrl = hlPhoto2.NavigateUrl;
                hlPhoto2.Visible = true;
                divPhoto2.Visible = true;
            }

            div_photo.Visible = true;
        }

        private string F_Url_FolderView(DateTime _prd)
        {
            string _retval = "";
            string v_tblname = (ddlType.SelectedValue == "ELC" ? "UTL_T_ELC_Consumption" : (ddlType.SelectedValue == "AIR" ? "UTL_T_WTR_Consumption" : "UTL_T_GAS_Consumption"));
            _retval = _retval + PB.Url_WebFolder1 + Context.Request.ApplicationPath.Replace("/", "") + "/" + v_tblname + "/" + Master.Mn_CompanyID + "_" + Master.Mn_LocationID + "/" + _prd.ToString(GF.FormatYearMonth3) + "/";
            return _retval;
        }

        private void _RefreshGridOpener()
        {
            Page.ClientScript.RegisterStartupScript(Page.GetType(), "__OnLoad", "<script> javascript:closeWindowPostBackReturnValue('REFRESH','ContentPlaceHolder1_TextBox6'); </script> ");
        }
        private void F_OpenRateGroup()
        {
            using (var br=new WAL.BR.CF())
            {
                DataTable dt = br.EQuery("select * from " + (ddlType.SelectedValue == "ELC" ? "utl_m_elc_rate" : (ddlType.SelectedValue == "AIR" ? "utl_m_wtr_h_rate" : "utl_m_gas_rate")) + " where isactive=1 and rategroup=@rategroup",
                    "@rategroup=" + txtRateGroup.Text);
                if (dt.Rows.Count > 0)
                {
                    txtRateGroup.Text = dt.Rows[0]["rategroup"] + "";
                    txtRateGroupDesc.Text = dt.Rows[0]["description"] + "";
                }
                else
                {
                    txtRateGroup.Text = txtRateGroupDesc.Text = "";
                }
            }
        }
        #endregion



        #region DataGrid Command Center
        #endregion


        #region Public Function
        #endregion

    }
}

