using System;
using System.Collections.Generic;
using System.Text;
using System.Data;
using System.Data.OleDb;

namespace SX.Data
{
    public class SelectData
    {
        public static DataTable SelectExcel(string excelPath, string sheetName)
        {
            string constring = @"Provider=Microsoft.Jet.OLEDB.4.0;Data Source=" + excelPath + ";Extended Properties=Excel 8.0";

            DataTable dt = new DataTable();
            using (OleDbConnection connection = new OleDbConnection(constring))
            {
                connection.Open();
                string sqlString = "select * from [" + sheetName + "$]";
                using (OleDbDataAdapter dataAdapter = new OleDbDataAdapter(sqlString, connection))
                {
                    using (OleDbCommandBuilder commandBuilder = new OleDbCommandBuilder(dataAdapter))
                    {
                        dataAdapter.Fill(dt);
                    }
                }
                connection.Close();
            }
            return dt;
        }

    }
}
