using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Runtime.Serialization.Formatters.Binary;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace TFEntity.DMC
{
    public class DynamicQueryManager
    {

        public string getInlineInsertSQL(FormMaster fMaster, List<FormFields> fParameters, MySession mSession, string tableName)
        {
            string insertSql = "";

            string cols = "";
            string values = "";

            List<FormFields> fParameters_copy = DeepCopy_FormFields(fParameters);

            List<FormFields> metaValueList = fParameters.Where(r => r.tbl_col_name_remap_List != null && r.tbl_col_name_remap_List.Count > 0).ToList();
            foreach(FormFields fParam in metaValueList)
            {
                foreach(TBL_COL_NAME_REMAP r in fParam.tbl_col_name_remap_List)
                {
                    if(r.TBL_NAME == tableName)
                    {
                        fParameters_copy.FirstOrDefault(x => x.RID == r.RID).TBL_NAME = tableName;
                        fParameters_copy.FirstOrDefault(x => x.RID == r.RID).tbl_col_name = r.tbl_col_name;
                    }
                }
            }

            foreach (FormFields f in fParameters_copy)
            {
                if (f.TBL_NAME == tableName)
                {
                    string pValue = "";

                    if (string.IsNullOrWhiteSpace(cols))
                    {
                        cols = cols + f.tbl_col_name;
                    }
                    else
                    {
                        cols = cols + "," + f.tbl_col_name;
                    }

                    if (f.FieldDataType.ToUpper() == "DATE" || f.FieldDataType.ToUpper() == "DATETIME" || f.FieldDataType.ToUpper() == "TIMESTAMP")
                    {
                        if (f.FieldDateValue == DateTime.MinValue)
                        {
                            pValue = "NULL";
                        }
                        else
                        {
                            pValue = Convert.ToDateTime(f.FieldDateValue).ToString("dd-MMM-yyyy");
                        }
                    }
                    else
                    {
                        if(f.Control_Type == "DD")
                        {
                            if(f.FieldValue == "-1")
                            {
                                pValue = "NULL";
                            }
                            else
                            {
                                pValue = f.FieldValue;
                            }
                        }
                        else
                        {
                            pValue = f.FieldValue;
                        }
                    }



                    if (string.IsNullOrWhiteSpace(pValue))
                    {
                        pValue = "NULL";
                    }
                    else
                    {
                        pValue = pValue.Trim();
                    }

                    if (pValue == "SPACE")
                    {
                        pValue = " ";
                    }

                    pValue = pValue.Replace(",", "^");


                    if (string.IsNullOrWhiteSpace(values))
                    {
                        if (pValue == "NULL")
                        {
                            //values = string.Format(@"{0} {1}", values, pValue);
                            values = $@"{pValue}";
                        }
                        else
                        {
                            if (f.FieldDataType.ToUpper() == "INT" || f.FieldDataType.ToUpper() == "INTEGER" || f.FieldDataType.ToUpper() == "DECIMAL" || f.FieldDataType.ToUpper() == "NUMERIC" || f.FieldDataType.ToUpper() == "FLOAT" || f.FieldDataType.ToUpper() == "NUMBER")
                            {
                                values = $@"{pValue}";
                            }
                            else
                            {
                                if (f.FieldDataType.ToUpper() == "DATE" || f.FieldDataType.ToUpper() == "DATETIME" || f.FieldDataType.ToUpper() == "TIMESTAMP")
                                {
                                    if (!string.IsNullOrWhiteSpace(f.DefaultValues) && f.DefaultValues.ToUpper() == "TSYSDATE")
                                    {
                                        if (mSession.appSettings.DatabaseType == "ORACLE")
                                        {
                                            values = $@"SYSDATE";
                                        }
                                        else
                                        {
                                            values = $@"GETDATE()";
                                        }
                                    }
                                    else
                                    {
                                        values = $@"'{pValue}'";
                                    }
                                }
                                else
                                {
                                    values = $@"N'{pValue}'";
                                }
                            }
                        }
                    }
                    else
                    {

                        //bid09112021>>pValue = pValue.Replace("'", "''");
                        pValue = pValue.Replace("'", "''");

                        if (pValue == "NULL")
                        {
                            //values = string.Format(@"{0}, {1}", values, pValue);
                            values = $@"{values},{pValue}";
                        }
                        else
                        {
                            if (f.FieldDataType.ToUpper() == "INT" || f.FieldDataType.ToUpper() == "INTEGER" || f.FieldDataType.ToUpper() == "DECIMAL" || f.FieldDataType.ToUpper() == "NUMERIC" || f.FieldDataType.ToUpper() == "FLOAT" || f.FieldDataType.ToUpper() == "NUMBER")
                            {
                                values = $@"{values},{pValue}";
                            }
                            else
                            {
                                if (f.FieldDataType.ToUpper() == "DATE" || f.FieldDataType.ToUpper() == "DATETIME" || f.FieldDataType.ToUpper() == "TIMESTAMP")
                                {
                                    if (!string.IsNullOrWhiteSpace(f.DefaultValues) && f.DefaultValues.ToUpper() == "TSYSDATE")
                                    {
                                        if (mSession.appSettings.DatabaseType == "ORACLE")
                                        {
                                            values = $@"{values},SYSDATE";
                                        }
                                        else
                                        {
                                            values = $@"{values},GETDATE()";
                                        }
                                    }
                                    else
                                    {
                                        values = $@"{values},'{pValue}'";
                                    }
                                }
                                else
                                {
                                    values = $@"{values},N'{pValue}'";
                                }
                            }
                            //values = string.Format(@"{0}, '{1}'", values, pValue);
                        }
                    }
                }
            }

            insertSql = $@"INPUT INTO {tableName}({cols}) values({values})";


            return insertSql;
        }



        public string getInlineUpdateSQL(FormMaster fMaster, List<FormFields> fParameters, MySession mSession, string tableName, string whereClause)
        {

            if (string.IsNullOrWhiteSpace(whereClause))
            {
                return "";
            }

            string rv = "";
            string updateSql = "";

            Dictionary<string, string> pSet = new Dictionary<string, string>();


            List<FormFields> fParameters_copy = DeepCopy_FormFields(fParameters);

            List<FormFields> metaValueList = fParameters.Where(r => r.tbl_col_name_remap_List != null && r.tbl_col_name_remap_List.Count > 0).ToList();
            foreach (FormFields fParam in metaValueList)
            {
                foreach (TBL_COL_NAME_REMAP r in fParam.tbl_col_name_remap_List)
                {
                    if (r.TBL_NAME == tableName)
                    {
                        fParameters_copy.FirstOrDefault(x => x.RID == r.RID).TBL_NAME = tableName;
                        fParameters_copy.FirstOrDefault(x => x.RID == r.RID).tbl_col_name = r.tbl_col_name;
                    }
                }
            }




            foreach (FormFields dr in fParameters_copy)
            {
                if (dr.Update_Col_YN == "Y" && dr.TBL_NAME == tableName)
                {
                    #region if value is not changed

                    if (dr.FieldDataType.ToUpper() == "DATE" || dr.FieldDataType.ToUpper() == "DATETIME")
                    {
                        if (dr.old_value == dr.FieldDateValue.ToString("dd-MMM-yyyy"))
                        {
                            continue;
                        }
                    }
                    else
                    {
                        if (dr.old_value == dr.FieldValue)
                        {
                            continue;
                        }
                    }

                    #endregion


                    string colName = dr.tbl_col_name;
                    string DefaultValues = dr.DefaultValues;
                    string sessionToken = dr.SessionValueToken;
                    string pValue = "";

                    if (DefaultValues == "tSysDate")
                    {
                        pValue = DateTime.Now.ToString(); //.ToString("dd-MMM-yyyy");
                    }

                    if (!string.IsNullOrWhiteSpace(sessionToken))
                    {
                        pValue = mSession.getSessionValueByToken(mSession, sessionToken);
                    }

                    foreach (FormFields p in fParameters)
                    {
                        if (p.tbl_col_name == colName)
                        {
                            if (p.FieldDataType.ToUpper() == "DATE" || p.FieldDataType.ToUpper() == "DATETIME")
                            {
                                //pValue = p.FieldDateValue.ToString("dd-MMM-yyyy");
                                if (p.FieldDateValue == DateTime.MinValue)
                                {
                                    pValue = "NULL";
                                }
                                else
                                {
                                    pValue = p.FieldDateValue.ToLocalTime().ToString("dd-MMM-yyyy");
                                }

                            }
                            else
                            {
                                //pValue = p.FieldValue;
                                if (p.Control_Type == "DD")
                                {
                                    if (p.FieldValue == "-1")
                                    {
                                        pValue = "NULL";
                                    }
                                    else
                                    {
                                        pValue = p.FieldValue;
                                    }
                                }
                                else
                                {
                                    pValue = p.FieldValue;
                                }

                            }

                            break;
                        }
                    }

                    if (string.IsNullOrWhiteSpace(pValue))
                    {
                        pValue = "NULL";
                    }
                    else
                    {
                        pValue = pValue.Trim();
                    }


                    if (pValue == "SPACE")
                    {
                        pValue = " ";
                    }

                    pValue = pValue.Replace(",", "^");



                    pSet.Add(colName, pValue);

                }//if Update Col Yes

            }

            string setValues = "";
            foreach (KeyValuePair<string, string> k in pSet)
            {
                string updateValue = k.Value;

                //bid09112021>>updateValue = updateValue.Replace("'", "''");
                updateValue = updateValue.Replace("'", "''");

                if (k.Value == "NULL")
                {
                    if (string.IsNullOrWhiteSpace(setValues))
                    {
                        setValues = setValues + string.Format(@"{0} = {1}", k.Key, updateValue);
                    }
                    else
                    {
                        setValues = setValues + string.Format(@",{0} = {1}", k.Key, updateValue);
                    }
                }
                else
                {
                    if (string.IsNullOrWhiteSpace(setValues))
                    {
                        var a = fParameters.Where(r => r.tbl_col_name == k.Key).FirstOrDefault();

                        if (a.FieldDataType.ToUpper() == "INT" || a.FieldDataType.ToUpper() == "INTEGER" || a.FieldDataType.ToUpper() == "DECIMAL" || a.FieldDataType.ToUpper() == "NUMERIC" || a.FieldDataType.ToUpper() == "FLOAT" || a.FieldDataType.ToUpper() == "NUMBER")
                        {
                            setValues = setValues + string.Format(@"{0} = {1}", k.Key, updateValue);
                        }
                        else
                        {

                            if (a.FieldDataType.ToUpper() == "DATE" || a.FieldDataType.ToUpper() == "DATETIME" || a.FieldDataType.ToUpper() == "TIMESTAMP")
                            {
                                if (!string.IsNullOrWhiteSpace(a.DefaultValues) && a.DefaultValues.ToUpper() == "TSYSDATE")
                                {
                                    if (mSession.appSettings.DatabaseType == "ORACLE")
                                    {
                                        setValues = setValues + string.Format(@"{0} = SYSDATE", k.Key, updateValue);
                                    }
                                    else
                                    {
                                        setValues = setValues + string.Format(@"{0} = GETDATE()", k.Key, updateValue);
                                    }
                                }
                                else
                                {
                                    setValues = setValues + string.Format(@"{0} = '{1}'", k.Key, updateValue);
                                }
                            }
                            else
                            {
                                setValues = setValues + string.Format(@"{0} = N'{1}'", k.Key, updateValue);
                            }





                        }
                    }
                    else
                    {
                        var a = fParameters.Where(r => r.tbl_col_name == k.Key).FirstOrDefault();

                        if (a.FieldDataType.ToUpper() == "INT" || a.FieldDataType.ToUpper() == "INTEGER" || a.FieldDataType.ToUpper() == "DECIMAL" || a.FieldDataType.ToUpper() == "NUMERIC" || a.FieldDataType.ToUpper() == "FLOAT" || a.FieldDataType.ToUpper() == "NUMBER")
                        {
                            setValues = setValues + string.Format(@",{0} = {1}", k.Key, updateValue);
                        }
                        else
                        {
                            if (a.FieldDataType.ToUpper() == "DATE" || a.FieldDataType.ToUpper() == "DATETIME" || a.FieldDataType.ToUpper() == "TIMESTAMP")
                            {
                                if (!string.IsNullOrWhiteSpace(a.DefaultValues) && a.DefaultValues.ToUpper() == "TSYSDATE")
                                {
                                    if (mSession.appSettings.DatabaseType == "ORACLE")
                                    {
                                        setValues = setValues + string.Format(@",{0} = SYSDATE", k.Key, updateValue);
                                    }
                                    else
                                    {
                                        setValues = setValues + string.Format(@",{0} = GETDATE()", k.Key, updateValue);
                                    }
                                }
                                else
                                {
                                    setValues = setValues + string.Format(@",{0} = '{1}'", k.Key, updateValue);
                                }
                            }
                            else
                            {
                                setValues = setValues + string.Format(@",{0} = N'{1}'", k.Key, updateValue);
                            }


                        }
                    }

                }
            }


            //updateSql = string.Format(@"UPD INTO {0} set {1} where {2}", tableName, setValues, whereCondition);

            if (string.IsNullOrWhiteSpace(setValues))
            {
                updateSql = "";
            }
            else
            {
                updateSql = $@"UPD INTO {tableName} set {setValues} where {whereClause}";
            }

            return updateSql;
        }


        public string getFindSQL(FormMaster fMaster, List<FormFields> fParameters, MySession mSession, string tableName, string From_And_whereClause)
        {
			string rv = "";
			string findSql = "";

			if (string.IsNullOrWhiteSpace(From_And_whereClause))
			{
				return "";
			}

			List<FormFields> fParameters_copy = DeepCopy_FormFields(fParameters);

			List<FormFields> metaValueList = fParameters.Where(r => r.tbl_col_name_remap_List != null && r.tbl_col_name_remap_List.Count > 0).ToList();
			foreach (FormFields fParam in metaValueList)
			{
				foreach (TBL_COL_NAME_REMAP r in fParam.tbl_col_name_remap_List)
				{
					if (r.TBL_NAME == tableName)
					{
						fParameters_copy.FirstOrDefault(x => x.RID == r.RID).TBL_NAME = tableName;
						fParameters_copy.FirstOrDefault(x => x.RID == r.RID).tbl_col_name = r.tbl_col_name;
					}
				}
			}

            string selectCols = "";
			foreach (FormFields f in fParameters_copy)
			{
                if(string.IsNullOrWhiteSpace(selectCols))
                {
                    selectCols = $@"{f.TBL_NAME}.{f.tbl_col_name}";
				}
                else
                {
					selectCols = $@"{selectCols},{f.TBL_NAME}.{f.tbl_col_name}";
				}
			}

			if (string.IsNullOrWhiteSpace(selectCols))
			{
				rv = "";
			}
			else
			{
				rv = $@"Select {selectCols} from {From_And_whereClause}";
			}

			return rv;
		}

		public List<FormFields> DeepCopy_FormFields(List<FormFields> other)
        {
            using (MemoryStream ms = new MemoryStream())
            {
                BinaryFormatter formatter = new BinaryFormatter();
                formatter.Serialize(ms, other);
                ms.Position = 0;
                return (List<FormFields>)formatter.Deserialize(ms);
            }
        }


    }//End Class
}//End Namespace
