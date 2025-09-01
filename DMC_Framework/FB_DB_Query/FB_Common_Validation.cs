using FBUtility;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using TFEntity.DMC;

namespace FB_DB_Query
{
    public class FB_Common_Validation
    {

        public DataTable ValidateCustomer(string customerCode, FormMaster fMaster, List<FormFields> fParameters)
        {


            DataTable dt = new DataTable();
            string branchCode = "";
            string CustomerName = "";
            string CustomerAddress = "";
            string PrevilegeYN = "";
            string approveYN = "";
            string checkCustomerCode = "";
			string BLACKLIST_YN = "";
			DataTable rvDt = new DataTable();
            rvDt.Columns.Add("vCode");
            rvDt.Columns.Add("vMsg");

            if (!customerCode.isNullOrEmpty())
            {
                try
                {

                    string sql = "";
                    sql = $@"select customer,sub_head_name,sub_head_addr,branch_code,approveYN,privilegeYN,BLACKLIST_YN from gl_sub_head_mstr_1_2 WHERE customer ='{customerCode}'";
                    dt = sql.getDataTable();
                    if (dt.hasRow())
                    {
                        checkCustomerCode = dt.Rows[0]["customer"].ToString();
                        branchCode = dt.Rows[0]["branch_code"].ToString();
                        CustomerName = dt.Rows[0]["sub_head_name"].ToString();
                        CustomerAddress = dt.Rows[0]["sub_head_addr"].ToString();
                        PrevilegeYN = dt.Rows[0]["privilegeYN"].ToString();
                        approveYN = dt.Rows[0]["approveYN"].ToString();
						BLACKLIST_YN = dt.Rows[0]["BLACKLIST_YN"].ToString();
					}
                    else
                    {
                        rvDt = getRvDT("-2", "Customer does not exist.");
                        return rvDt;
                    }

                    if (!string.IsNullOrEmpty(checkCustomerCode) && checkCustomerCode != customerCode)
                    {
                        rvDt = getRvDT("-3", "Customer does not match.");
                        return rvDt;
                    }

                    if (approveYN == "N")
                    {
                        rvDt = getRvDT("-4", "Sorry! Customer is not Authorized.");
                        return rvDt;
                    }

                    if (approveYN == "C")
                    {
                        rvDt = getRvDT("-5", "Sorry! This Customer is Closed.");
                        return rvDt;
                    }

					if (BLACKLIST_YN == "Y")
					{
						rvDt = getRvDT("-6", "Sorry! This customer is blacklisted.");
						return rvDt;
					}

					rvDt.Columns.Add("customer");
                    rvDt.Columns.Add("branch_code");
                    rvDt.Columns.Add("sub_head_name");
                    rvDt.Columns.Add("sub_head_addr");
                    rvDt.Columns.Add("privilegeYN");
                    rvDt.Columns.Add("approveYN");
					rvDt.Columns.Add("BLACKLIST_YN");

					DataRow dr = rvDt.NewRow();
                    dr[0] = "1";
                    dr[1] = "Success";
                    dr[2] = checkCustomerCode;
                    dr[3] = branchCode;
                    dr[4] = CustomerName;
                    dr[5] = CustomerAddress;
                    dr[6] = PrevilegeYN;
                    dr[7] = approveYN;
					dr[8] = BLACKLIST_YN;
					rvDt.Rows.Add(dr);
                }
                catch (Exception ex)
                {
                    rvDt = getRvDT("-1", ex.Message);
                }

            }

            return rvDt;
        }

        public DataTable ValidateGLAccountNo(string GLAccountNo, FormMaster fMaster, List<FormFields> fParameters)
        {
            DataTable rvDt = new DataTable();
            rvDt.Columns.Add("vCode");
            rvDt.Columns.Add("vMsg");

            DataTable dt = new DataTable();
            string accountno = "";
            string glcode = "";
            string account_name = "";
            string sql = "";

            if (!GLAccountNo.isNullOrEmpty())
            {
                try
                {


                    sql = $@"SELECT accountno,glcode,account_name  FROM glhead WHERE accountno ='{GLAccountNo}'";
                    dt = sql.getDataTable();
                    if (dt.hasRow())
                    {
                        accountno = dt.Rows[0]["accountno"].ToString();
                        glcode = dt.Rows[0]["glcode"].ToString();
                        account_name = dt.Rows[0]["account_name"].ToString();
                    }
                    else
                    {
                        rvDt = getRvDT("-2", "GL Account Number does not exist.");
                        return rvDt;
                    }

                    rvDt.Columns.Add("accountno");
                    rvDt.Columns.Add("glcode");
                    rvDt.Columns.Add("account_name");

                    DataRow dr = rvDt.NewRow();
                    dr[0] = "1";
                    dr[1] = "Success";
                    dr[2] = accountno;
                    dr[3] = glcode;
                    dr[4] = account_name;
                    rvDt.Rows.Add(dr);

                }
                catch (Exception ex)
                {
                    rvDt = getRvDT("-1", ex.Message);
                }
            }

            return rvDt;
        }

		public DataTable ValidateCustomerAccountNo(string cusAcNo, FormMaster fMaster, List<FormFields> fParameters)
		{
			DataTable rvDt = new DataTable();
			rvDt.Columns.Add("vCode");
			rvDt.Columns.Add("vMsg");

			DataTable dt = new DataTable();
			string accountno = "";
			string module = "";
			string acname = "";
			string atype_code = "";
			string branch_code = "";
			string status = "";
			string apprYN = "";
			string privilegeYN = "";
			string sql = "";

			if (!cusAcNo.isNullOrEmpty())
			{
				try
				{


					sql = $@"SELECT accountno,module,acname,atype_code,branch_code,status,apprYN,privilegeYN FROM cus_ac_1 WHERE accountno = '{cusAcNo}'";
					dt = sql.getDataTable();
					if (dt.hasRow())
					{
						accountno = dt.Rows[0]["accountno"].ToString();
						module = dt.Rows[0]["module"].ToString();
						acname = dt.Rows[0]["acname"].ToString();
						atype_code = dt.Rows[0]["atype_code"].ToString();
						branch_code = dt.Rows[0]["branch_code"].ToString();
						status = dt.Rows[0]["status"].ToString();
						apprYN = dt.Rows[0]["apprYN"].ToString();
						privilegeYN = dt.Rows[0]["privilegeYN"].ToString();
					}
					else
					{
						rvDt = getRvDT("-2", "Invalid Account Number.");
						return rvDt;
					}

					sql = $@"SELECT para_value FROM FX_Common_parameter WHERE para_id='INGNOR_AC_AUTH_STATUS_CHECK_FORMIDS' AND status =1";
					string para_value = sql.getValue();
					string[] formIds = new string[0];

					if (!string.IsNullOrEmpty(para_value))
					{
						formIds = para_value.Split(',');
					}

					if (apprYN.isNullOrEmpty())
					{
						rvDt = getRvDT("-3", $@"Invalid Authorize Status of this Account Number");
						return rvDt;
					}
					else if (apprYN.toTrim() != "Y")
					{
						if (formIds.Contains(fMaster.FormID))
						{
							//do nothing. ignor checking auth status due to parameter INGNOR_AC_AUTH_STATUS_CHECK_FORMIDS
						}
						else
						{
							rvDt = getRvDT("-4", $@"Account is not authorize.");
							return rvDt;
						}
					}
					else if (status.isNullOrEmpty())
					{
						rvDt = getRvDT("-5", $@"Account status is unknown.");
						return rvDt;
					}
					else if (status.toUpper().In("CLOSE", "FREEZE", "STOP"))
					{
						rvDt = getRvDT("-6", $@"Account status is {status}.");
						return rvDt;
					}

					if (privilegeYN == "Y")
					{
						acname = $@"<span style='color:red'>( PC )</span> {acname}";
					}

					rvDt.Columns.Add("accountno");
					rvDt.Columns.Add("module");
					rvDt.Columns.Add("acname");
					rvDt.Columns.Add("atype_code");
					rvDt.Columns.Add("branch_code");
					rvDt.Columns.Add("status");
					rvDt.Columns.Add("apprYN");

					DataRow dr = rvDt.NewRow();
					dr[0] = "1";
					dr[1] = "Success";
					dr[2] = accountno;
					dr[3] = module;
					dr[4] = acname;
					dr[5] = atype_code;
					dr[6] = branch_code;
					dr[7] = status;
					dr[8] = apprYN;
					rvDt.Rows.Add(dr);

				}
				catch (Exception ex)
				{
					rvDt = getRvDT("-1", ex.Message);
				}
			}

			return rvDt;
		}


		public DataTable ValidateCustomer_Or_AccountNo(string cusOrAcNo, FormMaster fMaster, List<FormFields> fParameters)
        {
            DataTable rvDt = new DataTable();
            rvDt.Columns.Add("vCode");
            rvDt.Columns.Add("vMsg");

            if (!cusOrAcNo.isNullOrEmpty())
            {
                try
                {
                    DataTable cusDt = ValidateCustomer(cusOrAcNo, fMaster, fParameters);
                    if (cusDt.hasRow())
                    {
                        string vCode = cusDt.Rows[0]["vCode"].toString();
                        if (vCode.In("1", "0"))
                        {
                            cusDt.Columns.Add("InfoType");
                            cusDt.Rows[0]["InfoType"] = "CUS";
                            return cusDt;
                        }
                    }


                    DataTable acDt = ValidateCustomerAccountNo(cusOrAcNo, fMaster, fParameters);
                    if (acDt.hasRow())
                    {
                        string vCode = acDt.Rows[0]["vCode"].toString();
                        string vMsg = acDt.Rows[0]["vMsg"].toString();
                        if (vCode.In("1", "0"))
                        {
                            acDt.Columns.Add("InfoType");
                            acDt.Rows[0]["InfoType"] = "ACNO";
                            return acDt;
                        }
                        else
                        {
                            rvDt = getRvDT(vCode, vMsg);
                            return rvDt;
                        }

                    }


                    rvDt = getRvDT("-2", "Data not found");


                }
                catch (Exception ex)
                {
                    rvDt = getRvDT("-1", ex.Message);
                }
            }

            return rvDt;
        }

        public DataTable ValidateGL_Or_AccountNo(string GlOrAcNo, FormMaster fMaster, List<FormFields> fParameters)
        {
            DataTable rvDt = new DataTable();
            rvDt.Columns.Add("vCode");
            rvDt.Columns.Add("vMsg");

            if (!GlOrAcNo.isNullOrEmpty())
            {
                try
                {
                    DataTable glDt = ValidateGLAccountNo(GlOrAcNo, fMaster, fParameters);
                    if (glDt.hasRow())
                    {
                        string vCode = glDt.Rows[0]["vCode"].toString();
                        if (vCode.In("1", "0"))
                        {
                            glDt.Columns.Add("InfoType");
                            glDt.Rows[0]["InfoType"] = "GLNO";
                            return glDt;
                        }
                    }


                    DataTable acDt = ValidateCustomerAccountNo(GlOrAcNo, fMaster, fParameters);
                    if (acDt.hasRow())
                    {
                        string vCode = acDt.Rows[0]["vCode"].toString();
                        string vMsg = acDt.Rows[0]["vMsg"].toString();
                        if (vCode.In("1", "0"))
                        {
                            acDt.Columns.Add("InfoType");
                            acDt.Rows[0]["InfoType"] = "ACNO";
                            return acDt;
                        }
                        else
                        {
                            rvDt = getRvDT(vCode, vMsg);
                            return rvDt;
                        }

                    }


                    rvDt = getRvDT("-2", "Data not found");


                }
                catch (Exception ex)
                {
                    rvDt = getRvDT("-1", ex.Message);
                }
            }

            return rvDt;
        }

        public DataTable Validate_UserCode(string userCode, FormMaster fMaster, List<FormFields> fParameters)
        {
            DataTable rvDt = new DataTable();
            rvDt.Columns.Add("vCode");
            rvDt.Columns.Add("vMsg");


            string user_code = "";
            string username = "";
            string branch_code = "";
            string enabledYN = "";



            if (!userCode.isNullOrEmpty())
            {
                try
                {
                    string sql = "";
                    sql = $@"SELECT user_code,username,branch_code,enabledYN FROM user_login WHERE user_code = {userCode}";
                    DataTable dt = sql.getDataTable();
                    if (dt.hasRow())
                    {
                        user_code = dt.Rows[0]["user_code"].ToString();
                        username = dt.Rows[0]["username"].ToString();
                        branch_code = dt.Rows[0]["branch_code"].ToString();
                        enabledYN = dt.Rows[0]["enabledYN"].ToString();
                    }
                    else
                    {
                        rvDt = getRvDT("-2", "User does not exist.");
                        return rvDt;
                    }


                    rvDt.Columns.Add("user_code");
                    rvDt.Columns.Add("username");
                    rvDt.Columns.Add("branch_code");
                    rvDt.Columns.Add("enabledYN");

                    DataRow dr = rvDt.NewRow();
                    dr[0] = "1";
                    dr[1] = "Success";
                    dr[2] = user_code;
                    dr[3] = username;
                    dr[4] = branch_code;
                    dr[5] = enabledYN;
                    rvDt.Rows.Add(dr);
                }
                catch (Exception ex)
                {
                    rvDt = getRvDT("-1", ex.Message);
                }
            }

            return rvDt;
        }

        public DataTable Validate_UserInputAsNumber(string inputStr, FormMaster fMaster, List<FormFields> fParameters)
        {
            DataTable rvDt = new DataTable();
            rvDt.Columns.Add("vCode");
            rvDt.Columns.Add("vMsg");

            if (!inputStr.isNullOrEmpty())
            {
                try
                {
                    if (!inputStr.isValidDigit())
                    {
                        rvDt = getRvDT("-2", $@"invalid user input ({inputStr}). Numeric Digits Only.");
                        return rvDt;

                    }

                    DataRow dr = rvDt.NewRow();
                    dr[0] = "1";
                    dr[1] = "Success";
                    rvDt.Rows.Add(dr);
                }
                catch (Exception ex)
                {
                    rvDt = getRvDT("-1", ex.Message);
                }
            }

            return rvDt;
        }


        public DataTable Validate_ATYPECODE(string atypeCode, FormMaster fMaster, List<FormFields> fParameters)
        {
            DataTable rvDt = new DataTable();
            rvDt.Columns.Add("vCode");
            rvDt.Columns.Add("vMsg");


            string glhead = "";
            string module = "";
            string interst_rate = "";
            string CloseYN = "";



            if (!atypeCode.isNullOrEmpty())
            {
                try
                {
                    string sql = "";
                    sql = $@"SELECT glhead,module,interst_rate,CloseYN FROM Interest_rate WHERE atype_code = '{atypeCode}'";
                    DataTable dt = sql.getDataTable();
                    if (dt.hasRow())
                    {
                        glhead = dt.Rows[0]["glhead"].ToString();
                        module = dt.Rows[0]["module"].ToString();
                        interst_rate = dt.Rows[0]["interst_rate"].ToString();
                        CloseYN = dt.Rows[0]["CloseYN"].ToString();
                    }
                    else
                    {
                        rvDt = getRvDT("-2", "User does not exist.");
                        return rvDt;
                    }


                    rvDt.Columns.Add("glhead");
                    rvDt.Columns.Add("module");
                    rvDt.Columns.Add("interst_rate");
                    rvDt.Columns.Add("CloseYN");

                    DataRow dr = rvDt.NewRow();
                    dr[0] = "1";
                    dr[1] = "Success";
                    dr[2] = glhead;
                    dr[3] = module;
                    dr[4] = interst_rate;
                    dr[5] = CloseYN;
                    rvDt.Rows.Add(dr);
                }
                catch (Exception ex)
                {
                    rvDt = getRvDT("-1", ex.Message);
                }
            }

            return rvDt;
        }
        
        // Added By Zaman 28_04_2024
        public DataTable ValidateAccountNo_OwnBranchOnly(string GlOrAcNo, FormMaster fMaster, List<FormFields> fParameters)
        {
            DataTable rvDt = new DataTable();
            rvDt.Columns.Add("vCode");
            rvDt.Columns.Add("vMsg");

            if (!GlOrAcNo.isNullOrEmpty())
            {
                try
                {
                    DataTable acDt = ValidateCustomerAccountNo(GlOrAcNo, fMaster, fParameters);
                    if (acDt.hasRow())
                    {
                        string vCode = acDt.Rows[0]["vCode"].toString();
                        if (vCode.In("1", "0"))
                        {
                            string acBranchCode = acDt.Rows[0]["branch_code"].toString().toTrim();
                            if (fMaster.mSession.generalInfo.branch_code != acBranchCode)
                            {
                                rvDt = getRvDT("-2", "Online branch are not accepted");
                                return rvDt;
                            }
                            else
                            {
                                return acDt;
                            }
                        }
                        else
                        {
                            return acDt;
                        }
                    }
                    rvDt = getRvDT("-2", "Data not found");


                }
                catch (Exception ex)
                {
                    rvDt = getRvDT("-1", ex.Message);
                }
            }

            return rvDt;
        }


        public DataTable Validate_BRANCHCODE(string branchCode, FormMaster fMaster, List<FormFields> fParameters)
        {
            DataTable rvDt = new DataTable();
            rvDt.Columns.Add("vCode");
            rvDt.Columns.Add("vMsg");


            string Pub_bank_id = "";
            string pub_bank_branch = "";
            string hobr = "";
            //string CloseYN = "";



            if (!branchCode.isNullOrEmpty())
            {
                try
                {
                    string sql = "";
                    sql = $@"SELECT Pub_bank_id,pub_bank_branch,hobr FROM parameter_online WHERE Pub_bank_id = '{branchCode}'";
                    DataTable dt = sql.getDataTable();
                    if (dt.hasRow())
                    {
                        Pub_bank_id = dt.Rows[0]["glhead"].ToString();
                        pub_bank_branch = dt.Rows[0]["pub_bank_branch"].ToString();
                        hobr = dt.Rows[0]["hobr"].ToString();
                    }
                    else
                    {
                        rvDt = getRvDT("-2", "User does not exist.");
                        return rvDt;
                    }


                    rvDt.Columns.Add("Pub_bank_id");
                    rvDt.Columns.Add("pub_bank_branch");
                    rvDt.Columns.Add("hobr");

                    DataRow dr = rvDt.NewRow();
                    dr[0] = "1";
                    dr[1] = "Success";
                    dr[2] = Pub_bank_id;
                    dr[3] = pub_bank_branch;
                    dr[4] = hobr;
                    rvDt.Rows.Add(dr);
                }
                catch (Exception ex)
                {
                    rvDt = getRvDT("-1", ex.Message);
                }
            }

            return rvDt;
        }
        public DataTable Validate_RM(string rmId, FormMaster fMaster, List<FormFields> fParameters)
        {
            DataTable rvDt = new DataTable();
            rvDt.Columns.Add("vCode");
            rvDt.Columns.Add("vMsg");


            string rm_name = "";
            string empid_pa = "";
            //string CloseYN = "";



            if (!rmId.isNullOrEmpty())
            {
                try
                {
                    string sql = "";
                    sql = $@"select rm_name,empid_pa from crm_relationship_manager WHERE rm_id = '{rmId}'";
                    DataTable dt = sql.getDataTable();
                    if (dt.hasRow())
                    {
						rm_name = dt.Rows[0]["rm_name"].ToString();
						empid_pa = dt.Rows[0]["empid_pa"].ToString();
                    }
                    else
                    {
                        rvDt = getRvDT("-2", "RM ID does not exist.");
                        return rvDt;
                    }


                    rvDt.Columns.Add("rm_name");
                    rvDt.Columns.Add("empid_pa");

                    DataRow dr = rvDt.NewRow();
                    dr[0] = "1";
                    dr[1] = "Success";
                    dr[2] = rm_name;
                    dr[3] = empid_pa;
                    rvDt.Rows.Add(dr);
                }
                catch (Exception ex)
                {
                    rvDt = getRvDT("-1", ex.Message);
                }
            }

            return rvDt;
        }

        public DataTable Validate_LCNo(string lcNo, FormMaster fMaster, List<FormFields> fParameters)
        {
			DataTable rvDt = new DataTable();
			rvDt.Columns.Add("vCode");
			rvDt.Columns.Add("vMsg");

            string LC_No = "";
            string lclabelValue = "";
            string sql = "";
            string status = "";
            string PassYN = "";

            sql = $@"EXEC dwsp_check_LC_no_for_ctrl '{lcNo}',{fMaster.mSession.CurrentUser.user_code},'{fMaster.mSession.generalInfo.branch_code}','{fMaster.mSession.ServerDate.ToString("dd-MMM-yyyy")}'";
			DataTable dt = sql.getDataTable();
			if (dt.hasRow())
			{
				LC_No = dt.Rows[0]["lc_no"].ToString();
				lclabelValue = dt.Rows[0]["lclabelValue"].ToString();
				status = dt.Rows[0]["status"].ToString();
				PassYN = dt.Rows[0]["PassYN"].ToString();
			}
			else
			{
				rvDt = getRvDT("-2", "LC Number does not Exist.");
				return rvDt;
			}
            
            if (status.isNullOrEmpty())
			{
				rvDt = getRvDT("-3", $@"LC Status is Unknown.");
				return rvDt;
			}
			else if (status != "OPERATIVE")
			{
				rvDt = getRvDT("-4", $@"LC is not OPERATIVE.");
				return rvDt;
			}
			else if (PassYN.toTrim() !="Y")
			{
				rvDt = getRvDT("-5", $@"LC is not Authorize.");
				return rvDt;
			}


			rvDt.Columns.Add("LC_No");
			rvDt.Columns.Add("lclabelValue");

			DataRow dr = rvDt.NewRow();
			dr[0] = "1";
			dr[1] = "Success";
			dr[2] = LC_No;
			dr[3] = lclabelValue;
			rvDt.Rows.Add(dr);

			return rvDt;
		}

        public DataTable Validate_BIC_Code(string Swift_Code, FormMaster fMaster, List<FormFields> fParameters)
        {
            DataTable rvDt = new DataTable();
            rvDt.Columns.Add("vCode");
            rvDt.Columns.Add("vMsg");


            string bank_name_address = "";



            if (!Swift_Code.isNullOrEmpty())
            {
                try
                {
                    string sql = "";
                    sql = $@"exec dwsp_Swift_BankNameAdd '{Swift_Code}'";
                    DataTable dt = sql.getDataTable();
                    if (dt.hasRow())
                    {
                        bank_name_address = dt.Rows[0]["bank_name_address"].ToString();
                    }
                    else
                    {
                        rvDt = getRvDT("-2", "Swift Code does not exist.");
                        return rvDt;
                    }


                    rvDt.Columns.Add("bank_name_address");

                    DataRow dr = rvDt.NewRow();
                    dr[0] = "1";
                    dr[1] = "Success";
                    dr[2] = bank_name_address;
                    rvDt.Rows.Add(dr);
                }
                catch (Exception ex)
                {
                    rvDt = getRvDT("-1", ex.Message);
                }
            }

            return rvDt;
        }

        public DataTable getRvDT(string vCode, string vMsg)
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("vCode");
            dt.Columns.Add("vMsg");

            DataRow dr = dt.NewRow();
            dr[0] = vCode;
            dr[1] = vMsg;
            dt.Rows.Add(dr);

            return dt;
        }



    }
}
