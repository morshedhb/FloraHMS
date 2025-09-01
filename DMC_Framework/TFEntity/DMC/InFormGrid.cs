using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TFEntity.DMC
{
    [Serializable]
    public class InFormGrid
    {
        public string TabId { get; set; }
        public string TabName { get; set; }

        public int grid_id { get; set; } = 0;

        public int pageNum = 1;
        public int pageSize = 10;
        public bool showNextButton = false;
        public bool showPreviousButton = false;

        //public DataTable GridDataSource { get; set; }


        public DataTable GridDataSource_WithPaging { get; set; } = new DataTable();

        private DataTable _GridDataSource = new DataTable();
        public DataTable GridDataSource
        {
            get
            {
                return _GridDataSource;
            }
            set
            {
                _GridDataSource = value;
                pageNum = 1;
                pageSize = 10;
                GridDataSource_WithPaging = new DataTable();
                //FindGridDt_WithPage = value;

                if (value != null && value.Rows.Count > 0)
                {
                    if (value.Rows.Count > pageSize)
                    {
                        showNextButton = true;
                    }
                    else
                    {
                        showNextButton = false;
                    }

                    if (pageNum > 1)
                    {
                        showPreviousButton = true;
                    }
                    else
                    {
                        showPreviousButton = false;
                    }

                    GridDataSource_WithPaging = value.Rows.Cast<System.Data.DataRow>().Skip((pageNum - 1) * pageSize).Take(pageSize).CopyToDataTable();
                    resetGridUI();
                }
                else
                {
                    GridDataSource_WithPaging = new DataTable();
                }

            }
        }


        public string GridHeading { get; set; }
        public string GridHeading_Style { get; set; }
        public string Grid_Div_Style { get; set; }
        public string Grid_Div_Class { get; set; } = "col-sm-12";


        public bool hasInputField { get; set; } = false;
        public List<DMC_GridUI_Entity> SelectedRow { get; set; }// List of selected rows values. currently using for identify the event raise row for SAVE/UPDATE

        public List<DMC_GridUI_Entity> gridValueList { get; set; } = new List<DMC_GridUI_Entity>();
        public void resetGridUI()
        {
            gridValueList = new List<DMC_GridUI_Entity>();
            if (GridDataSource != null && GridDataSource.Rows.Count > 0 && GridDataSource.Columns.Count > 0)
            {
                for (int i = 0; i < GridDataSource.Rows.Count; i++)
                {
                    foreach (DataColumn dc in GridDataSource.Columns)
                    {
                        DMC_GridUI_Entity p = new DMC_GridUI_Entity();
                        p.rowid = i;
                        if(dc.ColumnName.ToUpper().StartsWith("INPUT>"))
                        {
                            hasInputField = true;
                            p.columnName = dc.ColumnName.ToUpper().Replace("INPUT>", "");
                            p.inputValueYN = "Y";
                        }
                        else
                        {
                            p.columnName = dc.ColumnName;
                            p.inputValueYN = "N";

                        }

                        if (dc.DataType == typeof(DateTime))
                        {
                            if (!string.IsNullOrWhiteSpace(Convert.ToString(GridDataSource.Rows[i][dc])))
                            {
                                p.date_value = Convert.ToDateTime(GridDataSource.Rows[i][dc]);
                            }
                        }
                        else
                        {
                            p.value = Convert.ToString(GridDataSource.Rows[i][dc]);
                        }
                        this.gridValueList.Add(p);
                    }
                }
            }
        }

        //public Dictionary<string,string> colWidth { get; set; }
        public string col_style { get; set; } // Common for all columns
        public string copy_colStyleToCell_YN { get; set; }

        public List<InFormGridAttributes> gridAttributes { get; set; } = new List<InFormGridAttributes>();

        public DataTable getGridDT()
        {
            DataTable dt = new DataTable();

            if(gridValueList != null && gridValueList.Count > 0)
            {
                foreach(DMC_GridUI_Entity a in gridValueList.Where(r=>r.rowid == 0).ToList())
                {
                    dt.Columns.Add(a.columnName);
                }

				var RowIds = gridValueList.DistinctBy(r => r.rowid).Select(x => x.rowid).ToList();
				foreach (var x in RowIds)
                {
                    var values = gridValueList.Where(r=>r.rowid == x).ToList();
                    DataRow dr = dt.NewRow();

                    foreach(var v in values)
                    {
                        dr[v.columnName] = v.value;
                    }

                    dt.Rows.Add(dr);
				}

			}

            return dt;
        }

		public bool ShowExportExcelButton { get; set; } = true;
		public bool ShowClearDataButton { get; set; } = true;
		public bool ShowCommand { get; set; } = true;

	}
}
