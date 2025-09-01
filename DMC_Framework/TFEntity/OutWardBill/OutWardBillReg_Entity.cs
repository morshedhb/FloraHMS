using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TFEntity.OutWardBill
{
    public class OutWardBillReg_Entity
    {
        public int florabank_id { get; set; }
        public DateTime ServerDate { get; set; }
        public string Doc_NO { get; set; }//(18)	NOT NULL, ;
        public DateTime tdate { get; set; }
        public string advice_NO { get; set; }//	(16)	NULL, ;
        public DateTime Date_present { get; set; }//		NULL, ;
        public string Curr_Code { get; set; }//(4)	NULL, ;
        public decimal Rate { get; set; }//(8,4) NULL,;
        public decimal Amount { get; set; }//(13,3)	NULL, ;
        public string Trn_Doc_Name { get; set; }//	(20)	NULL, ;
        public DateTime Trn_Doc_Date { get; set; }
        public string Mode_Shipment { get; set; }//(50)	NULL, ;
        public DateTime Date_shipment { get; set; }//		NULL, ;
        public string Name_Career { get; set; }//	(50)	NULL, ;
        public DateTime Date_Negotiation { get; set; }//		NULL, ;
        public string Goods_Dec { get; set; }//	(600)	NULL,;
        public string master_lc_no { get; set; }
        public string exp_no { get; set; }//C	(4)	NULL, ;
        public string measuring_unit { get; set; }

        public int quantity { get; set; }
        public int user_code { get; set; }
        public string branch_code { get; set; }
        public string port_of_shipment { get; set; }

        /***************Register Details**************/

        public int DrfOri { get; set; }
        public int DrfCopy { get; set; }
        public int InvOri { get; set; }
        public int InvCopy { get; set; }
        public int BillOri { get; set; }
        public int BillCopy { get; set; }
        public int AWBOri { get; set; }
        public int AWBCopy { get; set; }
        public int TruckOri { get; set; }
        public int TruckCopy { get; set; }
        public int CooOri { get; set; }
        public int CooCopy { get; set; }
        public int InsOri { get; set; }
        public int InsCopy { get; set; }
        public int HealthOri { get; set; }
        public int HealthCopy { get; set; }
        public int PhyOri { get; set; }
        public int PhyCopy { get; set; }
        public int FumOri { get; set; }
        public int FumCopy { get; set; }
        public int BeneOri { get; set; }
        public int BeneCopy { get; set; }
        public int OtherOri1 { get; set; }
        public int OtherCopy1 { get; set; }
        public int OtherOri2 { get; set; }
        public int OtherCopy2 { get; set; }
        public int OtherOri3 { get; set; }
        public int OtherCopy3 { get; set; }
        public int OtherOri4 { get; set; }
        public int OtherCopy4 { get; set; }
        public int OtherOri5 { get; set; }
        public int OtherCopy5 { get; set; }
        public int OtherOri6 { get; set; }
        public int OtherCopy6 { get; set; }
    }
}
