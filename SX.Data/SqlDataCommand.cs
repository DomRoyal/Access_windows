using System;
using System.Collections.Generic;
using System.Text;
using System.Data;
using System.Data.SqlClient;
using System.Reflection;
using System.Configuration;

namespace SX.Data
{
    public class SqlDataCommand : DataCommand<SqlConnection, SqlCommand, SqlDataAdapter, SqlParameter>
    {
        public SqlDataCommand(DbCommandInfo commandInfo)
            : base(commandInfo)
        {

        }
        public SqlDataCommand() : this(null) { }

        #region 分页查询
        /// <summary>
        /// 
        /// </summary>
        /// <param name="sqlString"></param>
        /// <param name="orderFields"></param>
        /// <param name="pageSize"></param>
        /// <param name="pageIndex"></param>
        /// <param name="isIncludeCountSql">是否包括查询数量的SQL</param>
        /// <returns></returns>
        private string FormatPageSQL(string sqlString, string orderFields, int pageSize, int pageIndex, bool isIncludeCountSql = true)
        {
            pageIndex = pageIndex < 0 ? 0 : pageIndex;
            int topDataNumber = pageSize * pageIndex + pageSize;

            string ascFields = orderFields;

            string[] orderFieldStringList = orderFields.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries);

            string descFields = "";

            for (int i = 0; i < orderFieldStringList.Length; i++)
            {
                if (i > 0)
                {
                    descFields += ",";
                }
                string of = orderFieldStringList[i];
                string[] ofs = of.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                string fn = ofs[0];
                string ot = null;
                if (ofs.Length > 1)
                {
                    ot = ofs[1].ToUpper();
                }
                descFields += fn + (ot == "DESC" ? " ASC" : " DESC");
            }

            string dataCountSqlString = string.Format(" SELECT @Data13458Count02579 = COUNT(*) FROM({0}) TB__321__Page__789 ; ", sqlString);

            string tbSqlString = string.Format("SELECT * FROM ( SELECT TOP({0}) * FROM ( SELECT TOP({1})  * FROM ( {2} )TB__Page__1 ORDER BY {3} )TB__Page__2 ORDER BY {4})TB__Page__3 ORDER BY {3}"
                , pageSize, topDataNumber, sqlString, ascFields, descFields);

            return isIncludeCountSql ? (dataCountSqlString + tbSqlString) : tbSqlString;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="orderFields"></param>
        /// <param name="pageSize"></param>
        /// <param name="pageIndex"></param>
        /// <param name="dataCount"></param>
        /// <returns></returns>
        public override DataTable ExecuteDataTableByPageIndex(string orderFields, int pageSize, int pageIndex, out int dataCount, bool isQueryCount = true)
        {
            if (orderFields == null || orderFields.Trim() == "")
            {
                throw new ArgumentException(String.Format("参数“{0}”不能为null或String.Empty。", "orderFields"), "orderFields");
            }
            dataCount = 0;
            DataTable dt = null;
            if (pageSize < 1)
            {
                dt = ExecuteDataTable();
                dataCount = dt == null ? 0 : dt.Rows.Count;
                return dt;
            }
            string commandText = FormatPageSQL(CommandInfo.CommandText, orderFields, pageSize, pageIndex, isQueryCount);

            DbParameterInfoList parList = ObjectSerializer.Copy(CommandInfo.Parameters);
            parList.Add(new DbParameterInfo
            {
                DbType = DbType.Int32,
                Direction = ParameterDirection.Output,
                Name = "@Data13458Count02579"
            });

            ExecuteSqlText(commandText, parList, (cmd) =>
            {
                using (var adapter = CreateDbDataAdapter())
                {
                    adapter.SelectCommand = cmd;
                    adapter.Fill(dt);
                }
            });

            dataCount = (int)parList["@Data13458Count02579"].Value;
            return dt;

            //SqlDataCommand commnd = new SqlDataCommand(ObjectSerializer.Copy(CommandInfo));
            //commnd.ConnectionString = ConnectionString;
            //if (string.IsNullOrWhiteSpace(orderFields))
            //{
            //    throw new ArgumentException(String.Format("参数“{0}”不能为null或String.Empty。", "orderFields"), "orderFields");
            //}
            //dataCount = 0;
            //DataTable dt = null;
            //if (pageSize < 1)
            //{
            //    dt = ExecuteDataTable();
            //    dataCount = dt == null ? 0 : dt.Rows.Count;
            //    return dt;
            //}
            //commnd.CommandInfo.CommandText = FormatPageSQL(commnd.CommandInfo.CommandText, orderFields, pageSize, pageIndex);

            //commnd.CommandInfo.Parameters.Add(new DbParameterInfo
            //{
            //    DbType = DbType.Int32,
            //    Direction = ParameterDirection.Output,
            //    Name = "@Data13458Count02579"
            //});

            //dt = commnd.ExecuteDataTable();
            //dataCount = (int)commnd.CommandInfo.Parameters["@Data13458Count02579"].Value;
            //return dt;

        }

        public override void ExecuteReaderByPageIndex(string orderFields, int pageSize, int pageIndex, out int dataCount, Action<IDataReader> readData, bool isQueryCount = true)
        {
            if (orderFields == null || orderFields.Trim() == "")
            {
                throw new ArgumentException(String.Format("参数“{0}”不能为null或String.Empty。", "orderFields"), "orderFields");
            }
            dataCount = 0;
            if (pageSize < 1)
            {
                ExecuteReader(readData);
                return;
            }
            string commandText = FormatPageSQL(CommandInfo.CommandText, orderFields, pageSize, pageIndex, isQueryCount);

            DbParameterInfoList parList = ObjectSerializer.Copy(CommandInfo.Parameters);
            parList.Add(new DbParameterInfo
            {
                DbType = DbType.Int32,
                Direction = ParameterDirection.Output,
                Name = "@Data13458Count02579"
            });

            ExecuteSqlText(commandText, parList, (cmd) =>
            {
                using (IDataReader reader = cmd.ExecuteReader())
                {
                    readData(reader);
                }
            });

            dataCount = (int)parList["@Data13458Count02579"].Value;

            //SqlDataCommand commnd = new SqlDataCommand(ObjectSerializer.Copy(CommandInfo));
            //commnd.ConnectionString = ConnectionString;
            //if (string.IsNullOrWhiteSpace(orderFields))
            //{
            //    throw new ArgumentException(String.Format("参数“{0}”不能为null或String.Empty。", "orderFields"), "orderFields");
            //}
            //dataCount = 0;
            //if (pageSize < 1)
            //{
            //    ExecuteReader(readData);
            //    return;
            //}
            //commnd.CommandInfo.CommandText = FormatPageSQL(commnd.CommandInfo.CommandText, orderFields, pageSize, pageIndex);

            //commnd.CommandInfo.Parameters.Add(new DbParameterInfo
            //{
            //    DbType = DbType.Int32,
            //    Direction = ParameterDirection.Output,
            //    Name = "@Data13458Count02579"
            //});
            //commnd.ExecuteReader(readData);
            //dataCount = (int)commnd.CommandInfo.Parameters["@Data13458Count02579"].Value;
        }
        #endregion
    }
}
