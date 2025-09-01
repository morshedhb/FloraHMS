using AdminApp.ApiDictionary;
using AdminApp.Services;
using CommonApp.Infrastructure.UserLog;
using CommonApp.Infrastructure.Utility;
using CommonApp.Utility;
using FBUtility;
//using FB.WebApi.Security.Infrastructure.UserLog;
using FloraBank.DataContract;
using Login_App.Data;
using LoginApp.Services;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using TFEntity;

namespace AdminApp.Pages
{
    public class admin_infoBase : ComponentBase
    {
        #region Inject JavaScript Interoperablity and Service
        [Inject] protected IJSRuntime js { get; set; }
        [Inject] protected IAdminService AdminService { get; set; }
        [Inject] IAppUserLog appUserLog { get; set; }
        [Inject] protected ILoginService loginService { get; set; }
        #endregion

        #region Variable
        public SessionClass SessionClass { get; set; }
        protected string msgLabel { get; set; } = string.Empty;
        protected string IslamicBankYN { get; set; } = "N";
        #endregion
        public string msg { get; set; } = string.Empty;
        protected bool GridAuth { get; set; } = false;

        protected LoanCLmapping loan { set; get; } = new LoanCLmapping();
        protected List<GetItemList> productlist = new List<GetItemList>();

        protected List<LoanCLmapping> mappinglist = new List<LoanCLmapping>();
        protected List<LoanCLmapping> gridlist = new List<LoanCLmapping>();


        #region ForeColor
        protected string BgColor { get; set; }
        #endregion

        protected override async Task OnInitializedAsync()
        {
            try
            {
                SessionClass = await loginService.GetSessionValueAsync();
                if (SessionClass != null)
                {
                    IslamicBankYN = SessionClass.IslamicBankYN.ToString();
                    Page_Load();
                }
            }
            catch (Exception ex)
            {
                BgColor = "Red";
                msgLabel = ex.Message;
            }
            StateHasChanged();
        }

        protected void Page_Load()
        {
            try
            {
                load_product_code();
                loan.procode = "";
                if (SessionClass.IslamicBankYN.ToString() == "Y")
                {
                    msg = @"Investment CL Mapping";
                }
            }
            catch (Exception ex)
            {
                BgColor = "Red";
                msgLabel = ex.Message;
            }
            StateHasChanged();
        }


        private void load_product_code()
        {
            try
            {
                productlist = AdminService.PostAysnc<List<GetItemList>>(AdminApiDictionary.Load_atypeCode, "");

                clsUtility.FillInputSelectWithEmptyString<GetItemList>(productlist, "0", "--Select--");
            }
            catch (Exception ex)
            {
                BgColor = "Red";
                msgLabel = ex.Message;
            }
            StateHasChanged();
        }


        private void load_grid(string atypeCode)
        {
            try
            {
                mappinglist = AdminService.PostAysnc<List<LoanCLmapping>>(AdminApiDictionary.Getwclsubgrouploaddata, atypeCode);


                //DataTable dt = converter.ToDataTable(Getwclsubgrouploaddata);

                if (mappinglist.Count > 0)
                {
                    GridAuth = true;
                }
                else
                {
                    GridAuth = false;
                    msgLabel = "Data not found";
                    BgColor = "red";

                }
            }
            catch (Exception ex)
            {
                BgColor = "Red";
                msgLabel = ex.Message;
            }

        }

        protected void cmbprodcode_SelectedIndexChanged()
        {
            try
            {
                clearforDDL();
                load_grid(loan.procode.ToString());
            }
            catch (Exception ex)
            {
                BgColor = "Red";
                msgLabel = ex.Message;
            }

        }

        protected void insertMapping()
        {
            try
            {

                foreach (var item in mappinglist)
                {
                    var code = item.cl_subgroup_code;
                    var ch = item.Allow;

                    string[] ans = new string[3];

                    int clcode = Convert.ToInt32(item.cl_subgroup_code);
                    int allowval = 0;

                    if (item.Allow == true)
                    {
                        allowval = 1;
                    }
                    else
                    {
                        allowval = 0;
                    }

                    ans = AdminService.PostAysnc<string[]>(AdminApiDictionary.InsertLoanCLMApping + "/" + loan.procode.ToString() + "/" + code + "/" + allowval + "/" + SessionClass.UserID, SessionClass.ServerDate);

                    if (ans[1] == "OK")
                    {
                        msgLabel = ans[0];
                        BgColor = "Green";
                    }
                    else
                    {
                        msgLabel = ans[0];
                        BgColor = "Red";
                    }

                }
            }
            catch (Exception ex)
            {
                BgColor = "Red";
                msgLabel = ex.Message;
            }
            StateHasChanged();
        }
        protected void Allow_click(LoanCLmapping InsYN, object ValueYN)
        {
            try
            {
                msgLabel = string.Empty;
                foreach (var item in mappinglist)
                {
                    if (item.cl_subgroup_code == InsYN.cl_subgroup_code)
                    {
                        item.Allow = Convert.ToBoolean(ValueYN);
                        break;
                    }
                }
            }
            catch (Exception ex)
            {
                BgColor = "Red";
                msgLabel = ex.Message;
            }

        }

        protected void save_click()
        {
            try
            {
                if (!loan.procode.isNullOrEmpty())
                {
                    if (loan.procode == "0")
                    {
                        msgLabel = "Please select Product Code.";
                        BgColor = "Red";

                        return;
                    }
                    else
                    {
                        insertMapping();
                    }
                }
                else
                {
                    msgLabel = "Please select Product Code.";
                    BgColor = "Red";

                    return;
                }

            }
            catch (Exception ex)
            {
                BgColor = "Red";
                msgLabel = ex.Message;
            }
            StateHasChanged();

        }
        protected void ckhead_CheckedChanged(LoanCLmapping obj, object checkedValue)
        {
            try
            {

                foreach (var item in mappinglist)
                {

                    if (item.Headcheckbox == obj.Allow)
                    {
                        if (item.Headcheckbox == true)
                        {
                            item.Headcheckbox = false;

                        }
                        item.Allow = Convert.ToBoolean(checkedValue);

                    }
                    else
                    {
                        if (item.Headcheckbox == true)
                        {
                            item.Headcheckbox = false;

                        }
                        item.Allow = Convert.ToBoolean(checkedValue);
                    }
                }
            }
            catch (Exception ex)
            {
                BgColor = "Red";
                msgLabel = ex.Message;
            }
            StateHasChanged();
        }

        protected void clearforDDL()
        {
            try
            {
                msgLabel = String.Empty;
                GridAuth = false;
                mappinglist.Clear();
            }
            catch (Exception ex)
            {
                BgColor = "Red";
                msgLabel = ex.Message;
            }
            StateHasChanged();

        }

    }
}
