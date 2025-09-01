using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;

namespace TFEntity
{

    /* working but commented at 08-06-2023
    public class SessionClass
    {
        private string trnMode;

        public SessionClass()
        {
            UserID = -1;
        }

        public string Accformatcode { get; set; }
        public string AccformatcodeSubCode { get; set; }
        public string TrnSlipPrintYn { get; set; }
        public DateTime ServerDate { get; set; }
        public int FloraBankID { get; set; }
        public string RoutingNo { get; set; }
        public string CurrencyCode { get; set; }
        public string BranchCode { get; set; }
        public string PubBankName { get; set; }
        public string PubBankAddr { get; set; }
        public string PubFbankPhone { get; set; }
        public string PubBankFax { get; set; }
        public string PubZoneName { get; set; }
        public string PubBankBranch { get; set; }
        public string PubZoneCode { get; set; }
        public string PubBbbankCode { get; set; }
        public string PubBankPalace { get; set; }
        public string InchDesig { get; set; }
        public char OdallowonCDYN { get; set; }

        public string SQLServerDate { get; set; }

        public string WebSiteUrl { get; set; }

        public bool UserLogIn
        {
            get { return UserID > 0 ? true : false; }
        }

        public bool IsAdminUser
        {
            get
            {
                return UserLevel == 1 ? true : false;
                //return UserID == 101 ? true : false; 
            }
        }

        public bool IsGlobalUser
        {
            get { return UserLevel == 9 ? true : false; }
        }

        public bool IsSpecialUser
        {
            get { return UserLevel == 10 ? true : false; }
        }

        public string PeriodServer { get; set; }
        public string HeadOfficeBranch { get; set; }
        public int UserID { get; set; }
        public char OnLineYN { get; set; }
        public char IslamicBankYN { get; set; }
        public string Username { get; set; }
        public int UserLevel { get; set; }
        public decimal Debitpower { get; set; }
        public double CashDRPassingPower { get; set; }
        public double CashCRPassingPower { get; set; }
        public double SanctionAutPower { get; set; }
        public double TransferEntryPower { get; set; }
        public double ClearingEntryPower { get; set; }
        public string BioFingReqYN { get; set; }
        public string BioFingSoterData { get; set; }
        public char CentralLockYN { get; set; }
        public int PasswordHistoryNo { get; set; }

        public string TrnMode
        {
            get
            {
                if (string.IsNullOrEmpty(trnMode))
                {
                    return "Ledger";
                }
                else
                {
                    return trnMode;
                }
            }
            set { trnMode = value; }
        }

        public string BANKCOMAPNYNAME { get; set; }

        public int BankCompanyID { get; set; }

        public string RoleBansedYn { get; set; }

        //public bool IsDayEnd
        //{
        //    get
        //    {
        //        var _fBankBranchInfo = FBankBranchInfo.GetInstance();
        //        return _fBankBranchInfo.IsDayEnd(BranchCode);
        //    }
        //}

        //public bool IsDayEndProcessing
        //{
        //    get
        //    {
        //        var _fBankBranchInfo = FBankBranchInfo.GetInstance();
        //        return _fBankBranchInfo.IsDayEndProcessing(BranchCode);
        //    }
        //}



        public string ReportYear { get; set; }

        #region System Data Format

        private string syscrate_viewformat;
        private string sysfcamt_viewformat;
        private string syslcamt_viewformat;
        public string Sysdate_entryformat { get; set; }
        public string Sysdate_viewformat { get; set; }
        public string Syslcamt_viewformat
        {
            get
            {
                if (string.IsNullOrEmpty(syslcamt_viewformat))
                {
                    syslcamt_viewformat = "99,99,99,99,999.99";
                }
                return syslcamt_viewformat;
            }
            set { syslcamt_viewformat = value; }
        }

        public string Sysfcamt_viewformat
        {
            get
            {
                if (string.IsNullOrEmpty(sysfcamt_viewformat))
                {
                    sysfcamt_viewformat = "99,99,99,999.9999";
                }
                return sysfcamt_viewformat;
            }
            set { sysfcamt_viewformat = value; }
        }

        public string Syscrate_viewformat
        {
            get
            {
                if (string.IsNullOrEmpty(syscrate_viewformat))
                {
                    syscrate_viewformat = "9999.9999";
                }
                return syscrate_viewformat;
            }
            set { syscrate_viewformat = value; }
        }

        #endregion

        #region System Data Format Mathod

        public string FormatLocalCurrencyAmount(double Amount)
        {
            var _formatedAmount = string.Empty;
            _formatedAmount = Amount.ToString(Syslcamt_viewformat.Replace('9', '#'));
            return _formatedAmount;
        }

        public string FormatForeignCurrencyAmount(double Amount)
        {
            var _formatedAmount = string.Empty;
            _formatedAmount = Amount.ToString(Sysfcamt_viewformat.Replace('9', '#'));
            return _formatedAmount;
        }

        public string FormatCurrencyRate(double Amount)
        {
            var _formatedAmount = string.Empty;
            _formatedAmount = Amount.ToString(Syscrate_viewformat.Replace('9', '#'));
            return _formatedAmount;
        }

        #endregion

        public int Logout()
        {
            UserID = 0;
            return 1;
        }

        public int InitializedFromDatabase(string FBBranchCode)
        {
            var _initializationSuccess = 0;

            return _initializationSuccess;
        }

    }

    */


    public class SessionClass
    {
        private string trnMode;
        public string SessionKey { get; set; }

        public SessionClass()
        {
            UserID = -1;
        }

        public string tabId { get; set; }

        public string Accformatcode { get; set; }
        public string AccformatcodeSubCode { get; set; }
        public string TrnSlipPrintYn { get; set; }
        public DateTime ServerDate { get; set; }
        public int FloraBankID { get; set; }
        public string RoutingNo { get; set; }
        public string CurrencyCode { get; set; }
        public string BranchCode { get; set; }
        public string PubBankName { get; set; }
        public string PubBankAddr { get; set; }
        public string PubFbankPhone { get; set; }
        public string PubBankFax { get; set; }
        public string PubZoneName { get; set; }
        public string PubBankBranch { get; set; }
        public string PubZoneCode { get; set; }
        public string PubBbbankCode { get; set; }
        public string PubBankPalace { get; set; }
        public string InchDesig { get; set; }
        public char OdallowonCDYN { get; set; }

        public string SQLServerDate
        {
            get { return ServerDate.ToString("dd-MMM-yyyy"); }
        }

        public string WebSiteUrl { get; set; }

        public bool UserLogIn
        {
            get { return UserID > 0 ? true : false; }
        }

        public bool IsAdminUser
        {
            get
            {
                return UserLevel == 1 ? true : false;
                //return UserID == 101 ? true : false; 
            }
        }

        public bool IsGlobalUser
        {
            get { return UserLevel == 9 ? true : false; }
        }

        public bool IsSpecialUser
        {
            get { return UserLevel == 10 ? true : false; }
        }

        public string PeriodServer { get; set; }
        public string HeadOfficeBranch { get; set; }
        public int UserID { get; set; }
        public char OnLineYN { get; set; }
        public char IslamicBankYN { get; set; }
        public string Username { get; set; }
        public int UserLevel { get; set; }
        public decimal Debitpower { get; set; }
        public double CashDRPassingPower { get; set; }
        public double CashCRPassingPower { get; set; }
        public double SanctionAutPower { get; set; }
        public double TransferEntryPower { get; set; }
        public double ClearingEntryPower { get; set; }
        public string BioFingReqYN { get; set; }
        public string BioFingSoterData { get; set; }
        public char CentralLockYN { get; set; }
        public int PasswordHistoryNo { get; set; }

        public string TrnMode
        {
            get
            {
                if (string.IsNullOrEmpty(trnMode))
                {
                    return "Ledger";
                }
                else
                {
                    return trnMode;
                }
            }
            set { trnMode = value; }
        }

        public string BANKCOMAPNYNAME { get; set; }

        public int BankCompanyID { get; set; }

        public string RoleBansedYn { get; set; }


        public string SignOnName { get; set; }


        public double InterBranchDebit { get; set; }
        public double InterBranchCredit { get; set; }


        public double LocalEntryPowerCR { get; set; }
        public double LocalTransferPowerCR { get; set; }
        public double LocalClearingPowerCR { get; set; }
        public double GLDebitAuthPower { get; set; }
        public double GLCreditAuthPower { get; set; }


        public string ReportYear { get; set; }

        #region System Data Format

        private string syscrate_viewformat;
        private string sysfcamt_viewformat;
        private string syslcamt_viewformat;
        public string Sysdate_entryformat { get; set; }
        public string Sysdate_viewformat { get; set; }
        public string Syslcamt_viewformat
        {
            get
            {
                if (string.IsNullOrEmpty(syslcamt_viewformat))
                {
                    syslcamt_viewformat = "99,99,99,99,999.99";
                }
                return syslcamt_viewformat;
            }
            set { syslcamt_viewformat = value; }
        }

        public string Sysfcamt_viewformat
        {
            get
            {
                if (string.IsNullOrEmpty(sysfcamt_viewformat))
                {
                    sysfcamt_viewformat = "99,99,99,999.9999";
                }
                return sysfcamt_viewformat;
            }
            set { sysfcamt_viewformat = value; }
        }

        public string Syscrate_viewformat
        {
            get
            {
                if (string.IsNullOrEmpty(syscrate_viewformat))
                {
                    syscrate_viewformat = "9999.9999";
                }
                return syscrate_viewformat;
            }
            set { syscrate_viewformat = value; }
        }

        #endregion

        #region System Data Format Mathod

        public string FormatLocalCurrencyAmount(double Amount)
        {
            var _formatedAmount = string.Empty;
            _formatedAmount = Amount.ToString(Syslcamt_viewformat.Replace('9', '#'));
            return _formatedAmount;
        }

        public string FormatForeignCurrencyAmount(double Amount)
        {
            var _formatedAmount = string.Empty;
            _formatedAmount = Amount.ToString(Sysfcamt_viewformat.Replace('9', '#'));
            return _formatedAmount;
        }

        public string FormatCurrencyRate(double Amount)
        {
            var _formatedAmount = string.Empty;
            _formatedAmount = Amount.ToString(Syscrate_viewformat.Replace('9', '#'));
            return _formatedAmount;
        }

        #endregion

        public int Logout()
        {
            UserID = 0;
            return 1;
        }

        public int InitializedFromDatabase(string FBBranchCode)
        {
            var _initializationSuccess = 0;

            return _initializationSuccess;
        }

    }


}
