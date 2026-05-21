using System;
using System.Collections.Generic;
using System.Text;
using System.Data;
using System.Data.Sql;
using System.Data.SqlClient;
using System.Xml;
using System.Reflection;

namespace XQY.Framework.Data
{ 

    public class SqlDataCommon
    {

        private static string GetSqlString(string tableName, string fields, string filter, string sort, string declareVariable, int pageSize, int pageIndex, out SqlParameter[] parameters)
        {
            parameters = new SqlParameter[]
				{
					new SqlParameter("@RowCount", SqlDbType.Int)
				};
            parameters[0].Direction = ParameterDirection.Output;

            int beginRowIndex = 0;
            int endRowIndex = 0;

            if (pageIndex >= 0 && pageSize > 0)
            {
                beginRowIndex = pageIndex * pageSize;
                endRowIndex = beginRowIndex++ + pageSize;
            }
            if (fields == null || fields.Trim() == "")
            {
                fields = "*";
            }
            StringBuilder sqlBuilder = new StringBuilder(declareVariable);
            sqlBuilder.Append(String.Format(" select Row_Number() Over(order by {0}) as __SortID,{1} ", sort, fields));
            sqlBuilder.Append(String.Format(" into #TempDataTable from {0} ", tableName));

            if (filter != null && filter.Trim() != "")
            {
                sqlBuilder.Append(String.Format(" where {0} ", filter));
            }
            sqlBuilder.Append(" select @RowCount=count(*) from #TempDataTable ");
            sqlBuilder.Append(" select * from  #TempDataTable ");
            if (beginRowIndex > 0)
            {
                sqlBuilder.Append(String.Format("where __SortID between {0} and {1} ", beginRowIndex, endRowIndex));
            }
            sqlBuilder.Append("order by __SortID ");
            return sqlBuilder.ToString();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="tableName">表或视图名</param>
        /// <param name="fields">取出的字段，默认为"*"</param>
        /// <param name="filter">过滤参数，格式为" [ID]>10 and [Name] like '%名称%'"</param>
        /// <param name="sort">排序参数，格式为" [ID] desc,[Name] asc"</param>
        /// <param name="declareVariable">定义变量，格式为declare @name int</param>
        /// <param name="pageSize"></param>
        /// <param name="pageIndex"></param>
        /// <param name="itemCount"></param>
        /// <returns></returns> 
        public static DataTable GetDataTableByPageIndex(string connectionString, string tableName, string fields, string filter, string sort, string declareVariable, int pageSize, int pageIndex, out int itemCount)
        {
            try
            {
                itemCount = 0;
                SqlParameter[] parameters = null;
                string sqlString = GetSqlString(tableName, fields, filter, sort, declareVariable, pageSize, pageIndex, out parameters);
                List<SqlParameter> parList = new List<SqlParameter>();
                parList.AddRange(parameters);
                DataTable dt = SqlExecuter.ExecuteDataTable(sqlString, parList, connectionString, CommandType.Text);
                itemCount = parameters[0].Value == DBNull.Value ? 0 : Convert.ToInt32(parameters[0].Value);
                return dt;
            }
            catch (Exception e)
            {
                throw e;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="tableName">表或视图名</param>
        /// <param name="fields">取出的字段，默认为"*"</param>
        /// <param name="filter">过滤参数，格式为" [ID]>10 and [Name] like '%名称%'"</param>
        /// <param name="sort">排序参数，格式为" [ID] desc,[Name] asc"</param>
        /// <param name="pageSize"></param>
        /// <param name="pageIndex"></param>
        /// <param name="itemCount"></param>
        /// <returns></returns> 
        public static DataTable GetDataTableByPageIndex(string connectionString, string tableName, string fields, string filter, string sort, int pageSize, int pageIndex, out int itemCount)
        {
            return GetDataTableByPageIndex(connectionString, tableName, fields, filter, sort, null, pageSize, pageIndex, out itemCount);
        }

        public static List<T> GetDataTableByPageIndex<T>(string connectionString, string tableName, string fields, string filter, string sort, string declareVariable, int pageSize, int pageIndex, out int itemCount) where T : class, new()
        {
            DataTable dt = GetDataTableByPageIndex(connectionString, tableName, fields, filter, sort, declareVariable, pageSize, pageIndex, out itemCount);
            return DataHelper. TableToList<T>(dt);
        }

        public static DataTable GetDataTable(string connectionString, string tableName, string fields, string filter, string sort, string declareVariable)
        {
            try
            {
                if (fields == null || fields.Trim() == "")
                {
                    fields = "*";
                }
                StringBuilder sqlBuilder = new StringBuilder(declareVariable);
                sqlBuilder.Append(String.Format(" select {0} from {1} ", fields, tableName));

                if (filter != null && filter.Trim() != "")
                {
                    sqlBuilder.Append(String.Format(" where {0} ", filter));
                }
                if (sort != null && sort.Trim() != "")
                {
                    sqlBuilder.Append(String.Format(" order by {0} ", sort));
                }
                DataTable dt = SqlExecuter.ExecuteDataTable(sqlBuilder.ToString(), connectionString, CommandType.Text);
                return dt;
            }
            catch (Exception e)
            {
                throw e;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="tableName">表或视图名</param>
        /// <param name="fields">取出的字段，默认为"*"</param>
        /// <param name="filter">过滤参数，格式为" [ID]>10 and [Name] like '%名称%'"</param>
        /// <param name="sort">排序参数，格式为" [ID] desc,[Name] asc"</param>
        /// <param name="pageSize"></param>
        /// <param name="pageIndex"></param>
        /// <param name="itemCount"></param>
        /// <returns></returns>
        public static SqlDataReader GetSqlDataReaderByPageIndex(string connectionString, string tableName, string fields, string filter, string sort, string declareVariable, int pageSize, int pageIndex, out int itemCount)
        {
            try
            {
                itemCount = 0;
                SqlParameter[] parameters = null;
                string sqlString = GetSqlString(tableName, fields, filter, sort, declareVariable, pageSize, pageIndex, out parameters);
                List<SqlParameter> parList = new List<SqlParameter>();
                parList.AddRange(parameters);
                SqlDataReader sdr = SqlExecuter.ExecuteReader(sqlString, parList, connectionString, CommandType.Text);
                itemCount = parameters[0].Value == DBNull.Value ? 0 : Convert.ToInt32(parameters[0].Value);
                return sdr;
            }
            catch (Exception e)
            {
                throw e;
            }
        }

        public static string FormatSqlFilterValue(string value)
        {
            if (!string.IsNullOrEmpty(value))
            {
                return value.Trim().Replace("'", "");
            }
            return null;
        }
    }
}
