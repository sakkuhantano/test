<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPages/Site_BS_5.Master" AutoEventWireup="true" CodeBehind="T_Consumption.aspx.cs" Inherits="UTL1.Secure.T_Consumption" %>
<%@ MasterType VirtualPath="~/MasterPages/Site_BS_5.Master" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link rel="stylesheet" href="../../WebFolder/bootstrap/css/bootstrap-datepicker3.css"/>
    <script type="text/javascript" src="../../WebFolder/bootstrap/js/bootstrap-datepicker.min.js"></script>   
<style>
.meter-photo-thumb{
    display:block;
    max-width:180px;
    padding:.25rem;
    border:1px solid #dee2e6;
    border-radius:.5rem;
    background:#fff;
}
.meter-photo-thumb img{
    display:block;
    width:100%;
    height:112px;
    object-fit:contain;
}
.delete-action-card{
    cursor:pointer;
    transition:.18s;
}
.delete-action-card:hover{
    border-color:#0d6efd !important;
    background:#f8f9ff;
    transform:translateY(-2px);
    box-shadow:0 .25rem .75rem rgba(0,0,0,.12);
}
</style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="d-none">
        <asp:TextBox ID="TextBox6" runat="server" AutoPostBack="true" OnTextChanged="TextBox_TextChanged"></asp:TextBox>
        <asp:TextBox    id="txt_H_UpdateDate" runat="server" /><asp:TextBox    id="txtPeriod" runat="server" />
        <asp:TextBox    id="txtFileNames" runat="server" />
    </div>
    <asp:MultiView ID="mv_0" runat="server" ActiveViewIndex="0">
    <asp:View ID="Vw_mv_0_Blank" runat="server">
    </asp:View>
    <asp:View ID="Vw_mv_0_PopupStatus" runat="server">
        <div id="PopupSend" style="text-align:center;top:50%;left:50%;position:fixed; transform: translate(-50%, -50%) rotate(-45deg);opacity:0.4;z-index:10;pointer-events: none;">
            <p style="color:lime;font-size:60px;"><asp:Label runat="server" ID="lblStatus"></asp:Label></p>
        </div>
    </asp:View>
    <asp:View ID="Vw_mv_0_Delete" runat="server">
    <div class="modal fade"
         id="pnlDelete" runat="server"
         tabindex="-1" role="dialog" aria-hidden="false"
         data-bs-backdrop="static"
         data-bs-keyboard="false">
        <div class="modal-dialog modal-dialog-centered">
            <div class="modal-content">
                <div class="modal-header bg-danger text-white">
                    <h5 class="modal-title">
                        <i class="bi bi-trash3 me-2"></i>
                        Delete Meter Reading
                    </h5>
<%--                    <button type="button"
                            class="btn-close btn-close-white"
                            data-bs-dismiss="modal">
                    </button>--%>
                </div>
                <div class="modal-body">
                    <div class="alert alert-warning mb-4">
                        <div><b>Meter No :</b> <span id="lblDeleteMeterNo"><%= txtMeterNo.Text %></span></div>
                        <div><b>Tenant :</b> <span id="lblDeleteTenant"><%= txtTenantID.Text + " " + txtTenantName.Text %></span></div>
                    </div>
                    <p class="text-center mb-4">
                        What do you want to do with this meter reading?
                    </p>
                    <div class="row g-3">
                        <!-- DELETE -->
                        <div class="col-12">
                            <div id="cardDeleteOnly"
                                 class="delete-action-card border rounded p-3">
                                <div class="d-flex">
                                    <div class="me-3">
                                        <i class="bi bi-trash3 fs-2 text-danger"></i>
                                    </div>
                                    <div>
                                        <div class="fw-bold">
                                            Delete Permanently
                                        </div>
                                        <div class="text-muted small">
                                            Remove this reading permanently.<br/>
                                            It will NOT be included in billing.
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </div>
                        <!-- REOPEN -->
                        <div class="col-12">
                            <div id="cardReopen"
                                 class="delete-action-card border rounded p-3">
                                <div class="d-flex">
                                    <div class="me-3">
                                        <i class="bi bi-arrow-repeat fs-2 text-primary"></i>
                                    </div>
                                    <div>
                                        <div class="fw-bold">
                                            Delete & Reopen
                                        </div>
                                        <div class="text-muted small">
                                            Delete this reading and allow the
                                            technician to scan and input it again
                                            during the next synchronization.
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
                <div class="modal-footer">
                    <asp:LinkButton id="lbtn_Cancel"  
                                Runat="server" 
                                text="Cancel"
                                CssClass="btn btn-secondary"
                                OnClick="lbtn_Cancel_Click"
                                >
                    </asp:LinkButton>
                </div>
            </div>
        </div>
    </div>
    </asp:View>
    </asp:MultiView>

    <table border="0" cellspacing="0" cellpadding="0" style="width:100%;">
        <tr>
            <td>
                <div class="row mt-1 py-2 border rounded shadow-sm" style="margin:auto;"> 
                    <div class="col">
                        <div class="row">
                            <div class="col-sm-6 mb-1">
                                <div class="row mt-1">
                                    <div class="col-sm-4">
                                        Type
                                    </div>
                                    <div class="col-sm-8">
                                        <asp:DropDownList ID="ddlType" OnSelectedIndexChanged="ddlType_SelectedIndexChanged"
                                                            runat="server" AutoPostBack="true"
                                                            CssClass="form-select form-select-sm rounded fz-custom1">
                                            <asp:ListItem Text="ELECTRICITY" Value="ELC" Selected="True"></asp:ListItem>
                                            <asp:ListItem Text="WATER" Value="AIR"></asp:ListItem>
                                            <asp:ListItem Text="GAS" Value="GAS"></asp:ListItem>
                                        </asp:DropDownList>  
                                    </div>
                                </div>
                                <div class="row mt-1">
                                    <div class="col-sm-4">
                                        <asp:LinkButton id="lBtnMeterNo" CssClass="CUS-lbtn-1"
									                    Runat="server" OnPreRender="lbtn_PreRender" 
									                    text="Meter No" 
									                    CausesValidation="False">
                                        </asp:LinkButton>
                                    </div>
                                    <div class="col-sm-8">
                                        <div class="input-group">
                                            <asp:TextBox    id="txtMeterNo" MaxLength="20" 
		                                                    runat="server" AutoPostBack="true" OnTextChanged="TextBox_TextChanged"
		                                                    CssClass="form-control form-control-sm rounded fz-custom1"
		                                                    />
                                            </div>
                                    </div>
                                </div>
                                <div class="row mt-2" runat="server" id="div_photo" visible="false">
                                    <div class="col-sm-4">
                                        Meter Photo(s)
                                    </div>
                                    <div class="col-sm-8">
                                        <div class="row g-2">
                                            <div class="col-6" runat="server" id="divPhoto1" visible="false">
                                                <asp:HyperLink ID="hlPhoto1" runat="server" Target="_blank" CssClass="meter-photo-thumb" ToolTip="Open meter photo 1">
                                                    <asp:Image ID="imgPhoto1" runat="server" AlternateText="Meter photo 1" CssClass="img-fluid rounded" />
                                                </asp:HyperLink>
                                                <div class="small text-muted mt-1">Photo 1</div>
                                            </div>
                                            <div class="col-6" runat="server" id="divPhoto2" visible="false">
                                                <asp:HyperLink ID="hlPhoto2" runat="server" Target="_blank" CssClass="meter-photo-thumb" ToolTip="Open meter photo 2">
                                                    <asp:Image ID="imgPhoto2" runat="server" AlternateText="Meter photo 2" CssClass="img-fluid rounded" />
                                                </asp:HyperLink>
                                                <div class="small text-muted mt-1">Photo 2</div>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                                <div class="row mt-1">
                                    <div class="col-sm-4">
                                        Tenant ID
                                    </div>
                                    <div class="col-sm-8">
                                        <div class="input-group">
                                        <asp:TextBox    id="txtTenantID" ReadOnly="true"
		                                                runat="server" 
		                                                CssClass="form-control form-control-sm rounded fz-custom1"
		                                                />
                                        <asp:TextBox    id="txtTenantName" ReadOnly="true"
		                                                runat="server" 
		                                                CssClass="form-control form-control-sm rounded fz-custom1"
		                                                />
                                        </div>
                                    </div>
                                </div>
                                <div class="row mt-1">
                                    <div class="col-sm-4">
                                        Suite No
                                    </div>
                                    <div class="col-sm-8">
                                        <asp:TextBox    id="txtSuiteNo" ReadOnly="true"
		                                                runat="server" 
		                                                CssClass="form-control form-control-sm rounded fz-custom1"
		                                                />
                                    </div>
                                </div>

                            </div>
                            <div class="col-sm-6 mb-1">
                                <div class="row mt-1">
                                    <div class="col-sm-4">
                                        Active Period
                                    </div>
                                    <div class="col-sm-8">
                                        <asp:TextBox    id="txtActivePeriod" ReadOnly="true"
		                                                runat="server" 
		                                                CssClass="form-control form-control-sm rounded fz-custom1"
		                                                />
                                    </div>
                                </div>
                                <div class="row mt-1" runat="server">
                                    <div class="col-sm-4">
                                        Rate Group
                                    </div>
                                    <div class="col-sm-8">
                                        <div class="input-group">
		                                <asp:TextBox    id="txtRateGroup" ReadOnly="true"
					                                    runat="server"  
                                                        CssClass="form-control form-control-sm fz-custom1"
                                                        />
                                        <asp:TextBox    id="txtRateGroupDesc" ReadOnly="true"
		                                                runat="server" 
		                                                CssClass="form-control form-control-sm rounded fz-custom1"
		                                                />
                                        </div>
                                    </div>
                                </div>
                                <div class="row mt-1">
                                    <div class="col-sm-4">
                                        Meter Factor
                                    </div>
                                    <div class="col-sm-8">
		                                <asp:TextBox    id="txtMeterFactor" ReadOnly="true"
					                                    runat="server"  
                                                        CssClass="form-control form-control-sm fz-custom1"
                                                        />
                                    </div>
                                </div>
                                <div class="row mt-1">
                                    <div class="col-sm-4">
                                        Remark
                                    </div>
                                    <div class="col-sm-8">
		                                <asp:TextBox    id="txtRemark" ReadOnly="true"
					                                    runat="server"  
                                                        CssClass="form-control form-control-sm fz-custom1"
                                                        />
                                    </div>
                                </div>
                            </div>
                        </div>
                        <asp:MultiView ID="mv_1" runat="server">
                        <asp:View ID="mv_1_1" runat="server">
                        <div class="row mt-2">
                            <div class="col-sm-6 mb-1">
                                <div class="row mt-1">
                                    <div class="col-sm-4">
                                        Beginning &lt;L&gt;
                                    </div>
                                    <div class="col-sm-8">
		                                <asp:TextBox    id="txtBeginningELC1" 
					                                    runat="server" CssClass="form-control form-control-sm fz-custom1"
					                                    ReadOnly="true"
					                                    />

                                    </div>
                                </div>
                                <div class="row mt-1">
                                    <div class="col-sm-4">
                                        Ending &lt;L&gt;
                                    </div>
                                    <div class="col-sm-8">
		                                <asp:TextBox    id="txtEndingELC1" AutoPostBack="true"
					                                    runat="server" CssClass="form-control form-control-sm fz-custom1"
					                                    OnTextChanged="TextBox_TextChanged"
					                                    />

                                    </div>
                                </div>
                                <div class="row mt-1">
                                    <div class="col-sm-4">
                                        Usage &lt;L&gt;
                                    </div>
                                    <div class="col-sm-8">
		                                <asp:TextBox    id="txtUsageELC1" 
					                                    runat="server" CssClass="form-control form-control-sm fz-custom1"
					                                    ReadOnly="true"
					                                    />

                                    </div>
                                </div>
                            </div>
                            <div class="col-sm-6 mb-1">
                                <div class="row mt-1">
                                    <div class="col-sm-4">
                                        Beginning &lt;W&gt;
                                    </div>
                                    <div class="col-sm-8">
		                                <asp:TextBox    id="txtBeginningELC2" 
					                                    runat="server" CssClass="form-control form-control-sm fz-custom1"
					                                    ReadOnly="true"
					                                    />

                                    </div>
                                </div>
                                <div class="row mt-1">
                                    <div class="col-sm-4">
                                        Ending &lt;W&gt;
                                    </div>
                                    <div class="col-sm-8">
		                                <asp:TextBox    id="txtEndingELC2" AutoPostBack="true"
					                                    runat="server" CssClass="form-control form-control-sm fz-custom1"
					                                    OnTextChanged="TextBox_TextChanged"
					                                    />

                                    </div>
                                </div>
                                <div class="row mt-1">
                                    <div class="col-sm-4">
                                        Usage &lt;W&gt;
                                    </div>
                                    <div class="col-sm-8">
		                                <asp:TextBox    id="txtUsageELC2" 
					                                    runat="server" CssClass="form-control form-control-sm fz-custom1"
					                                    ReadOnly="true"
					                                    />

                                    </div>
                                </div>
                                <div class="row mt-1">
                                    <div class="col-sm-4">
                                        Wattage
                                    </div>
                                    <div class="col-sm-8">
		                                <asp:TextBox    id="txtWattage" 
					                                    runat="server" CssClass="form-control form-control-sm fz-custom1"
					                                    ReadOnly="true"
					                                    />

                                    </div>
                                </div>

                            </div>
                        </div>
                        <div class="row mt-2">
                            <div class="col-sm-6 mb-1">
                                <div class="row mt-1">
                                    <div class="col-sm-4">
                                        Rental Meter Fee
                                    </div>
                                    <div class="col-sm-8">
		                                <asp:TextBox    id="txtFeeMeterELC" ReadOnly="true"
					                                    runat="server"  
                                                        CssClass="form-control form-control-sm fz-custom1"
                                                        />
                                    </div>
                                </div>
                                <div class="row mt-1">
                                    <div class="col-sm-4">
                                        Usage Fee 1
                                    </div>
                                    <div class="col-sm-8">
		                                <asp:TextBox    id="txtFeeUsage1" ReadOnly="true"
					                                    runat="server"  
                                                        CssClass="form-control form-control-sm fz-custom1"
                                                        />
                                    </div>
                                </div>
                                <div class="row mt-1">
                                    <div class="col-sm-4">
                                        Usage Fee 2
                                    </div>
                                    <div class="col-sm-8">
		                                <asp:TextBox    id="txtFeeUsage2" ReadOnly="true"
					                                    runat="server"  
                                                        CssClass="form-control form-control-sm fz-custom1"
                                                        />
                                    </div>
                                </div>
                                <div class="row mt-1">
                                    <div class="col-sm-4">
                                        Admin Fee
                                    </div>
                                    <div class="col-sm-8">
		                                <asp:TextBox    id="txtFeeAdminELC" ReadOnly="true"
					                                    runat="server"  
                                                        CssClass="form-control form-control-sm fz-custom1"
                                                        />
                                    </div>
                                </div>
                                <div class="row mt-1">
                                    <div class="col-sm-4">
                                        BPJU
                                    </div>
                                    <div class="col-sm-8">
		                                <asp:TextBox    id="txtFeeBPJU" ReadOnly="true"
					                                    runat="server"  
                                                        CssClass="form-control form-control-sm fz-custom1"
                                                        />
                                    </div>
                                </div>
                                <div class="row mt-1">
                                    <div class="col-sm-4">
                                        Total Charges
                                    </div>
                                    <div class="col-sm-8">
		                                <asp:TextBox    id="txtTotalAmountELC" ReadOnly="true"
					                                    runat="server"  
                                                        CssClass="form-control form-control-sm fz-custom1"
                                                        />
                                    </div>
                                </div>
                            </div>
                            <div class="col-sm-6 mb-1"></div>
                        </div>
                        </asp:View>
                        <asp:View ID="mv_1_2" runat="server">
                        <div class="row mt-2">
                            <div class="col-sm-6 mb-1">
                                <div class="row mt-1">
                                    <div class="col-sm-4">
                                        Beginning
                                    </div>
                                    <div class="col-sm-8">
		                                <asp:TextBox    id="txtBeginningAIR" 
					                                    runat="server" CssClass="form-control form-control-sm fz-custom1"
					                                    ReadOnly="true"
					                                    />

                                    </div>
                                </div>
                                <div class="row mt-1">
                                    <div class="col-sm-4">
                                        Ending
                                    </div>
                                    <div class="col-sm-8">
		                                <asp:TextBox    id="txtEndingAIR" AutoPostBack="true"
					                                    runat="server" CssClass="form-control form-control-sm fz-custom1"
					                                    OnTextChanged="TextBox_TextChanged"
					                                    />

                                    </div>
                                </div>
                                <div class="row mt-1">
                                    <div class="col-sm-4">
                                        Meter Usage
                                    </div>
                                    <div class="col-sm-8">
		                                <asp:TextBox    id="txtMeterUsageAIR" 
					                                    runat="server" CssClass="form-control form-control-sm fz-custom1"
					                                    ReadOnly="true"
					                                    />

                                    </div>
                                </div>

                            </div>
                            <div class="col-sm-6 mb-1">
                                <div class="row mt-1">
                                    <div class="col-sm-4">
                                        Pipe Size
                                    </div>
                                    <div class="col-sm-8">
		                                <asp:TextBox    id="txtPipeSize" 
					                                    runat="server" CssClass="form-control form-control-sm fz-custom1"
					                                    ReadOnly="true"
					                                    />
                                    </div>
                                </div>
                                <div class="row mt-1">
                                    <div class="col-sm-4">
                                        Rental Meter Fee
                                    </div>
                                    <div class="col-sm-8">
		                                <asp:TextBox    id="txtFeeMeterAIR" 
					                                    runat="server" CssClass="form-control form-control-sm fz-custom1"
					                                    ReadOnly="true"
					                                    />
                                    </div>
                                </div>
                                <div class="row mt-1">
                                    <div class="col-sm-4">
                                        Maintenance Fee
                                    </div>
                                    <div class="col-sm-8">
		                                <asp:TextBox    id="txtFeeMaintenance" 
					                                    runat="server" CssClass="form-control form-control-sm fz-custom1"
					                                    ReadOnly="true"
					                                    />
                                    </div>
                                </div>
                                <div class="row mt-1">
                                    <div class="col-sm-4">
                                        Usage Fee
                                    </div>
                                    <div class="col-sm-8">
		                                <asp:TextBox    id="txtFeeUsage" 
					                                    runat="server" CssClass="form-control form-control-sm fz-custom1"
					                                    ReadOnly="true"
					                                    />
                                    </div>
                                </div>
                                <div class="row mt-1">
                                    <div class="col-sm-4">
                                        Admin Fee
                                    </div>
                                    <div class="col-sm-8">
		                                <asp:TextBox    id="txtFeeAdminAIR" 
					                                    runat="server" CssClass="form-control form-control-sm fz-custom1"
					                                    ReadOnly="true"
					                                    />
                                    </div>
                                </div>
                                <div class="row mt-1">
                                    <div class="col-sm-4">
                                        Total Charges
                                    </div>
                                    <div class="col-sm-8">
		                                <asp:TextBox    id="txtTotalAmountAIR" 
					                                    runat="server" CssClass="form-control form-control-sm fz-custom1"
					                                    ReadOnly="true"
					                                    />
                                    </div>
                                </div>
                            </div>
                        </div>
                        </asp:View>
                        <asp:View ID="mv_1_3" runat="server">
                        <div class="row mt-2">
                            <div class="col-sm-6 mb-1">
                                <div class="row mt-1">
                                    <div class="col-sm-4">
                                        Beginning
                                    </div>
                                    <div class="col-sm-8">
		                                <asp:TextBox    id="txtBeginningGAS" 
					                                    runat="server" CssClass="form-control form-control-sm fz-custom1"
					                                    ReadOnly="true"
					                                    />
                                    </div>
                                </div>
                                <div class="row mt-1">
                                    <div class="col-sm-4">
                                        Ending
                                    </div>
                                    <div class="col-sm-8">
		                                <asp:TextBox    id="txtEndingGAS" AutoPostBack="true"
					                                    runat="server" CssClass="form-control form-control-sm fz-custom1"
					                                    OnTextChanged="TextBox_TextChanged"
					                                    />
                                    </div>
                                </div>
                                <div class="row mt-1">
                                    <div class="col-sm-4">
                                        Meter Usage
                                    </div>
                                    <div class="col-sm-8">
		                                <asp:TextBox    id="txtMeterUsageGAS" 
					                                    runat="server" CssClass="form-control form-control-sm fz-custom1"
					                                    ReadOnly="true"
					                                    />

                                    </div>
                                </div>
                            </div>
                            <div class="col-sm-6 mb-1">
                                <div class="row mt-1">
                                    <div class="col-sm-4">
                                        Total Charges
                                    </div>
                                    <div class="col-sm-8">
		                                <asp:TextBox    id="txtTotalAmountGAS" 
					                                    runat="server" CssClass="form-control form-control-sm fz-custom1"
					                                    ReadOnly="true"
					                                    />
                                    </div>
                                </div>
                            </div>
                        </div>
                        </asp:View>
                        </asp:MultiView>
                    </div>
                </div>
                
            </td>
        </tr>
    </table>
<script>
    $(function (e) {
        try {
            var V_upload = new bootstrap.Modal(document.getElementById("ContentPlaceHolder1_pnlDelete"),
            {
                backdrop: 'static',
                keyboard: false,
                focus: true
            });
            V_upload.show();
        } catch (e) { }
    })
    $("#cardDeleteOnly").click(function () {
        $('#ContentPlaceHolder1_TextBox6').val('DELETE');
        __doPostBack('ctl00$ContentPlaceHolder1$TextBox6', '');
    });
    $("#cardReopen").click(function () {
        $('#ContentPlaceHolder1_TextBox6').val('REOPENED');
        __doPostBack('ctl00$ContentPlaceHolder1$TextBox6', '');
    });
</script>

</asp:Content>
