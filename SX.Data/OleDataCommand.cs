using System;
using System.Collections.Generic;
using System.Text;
using System.Data;
using System.Data.OleDb;
using System.Data.SqlClient;
using System.Reflection;
using SX.Data;

namespace SX.Data
{
    public class OleDataCommand : DataCommand<OleDbConnection, OleDbCommand, OleDbDataAdapter, OleDbParameter>
    {
        public OleDataCommand(DbCommandInfo commandInfo)
            : base(commandInfo)
        {
        }
        public OleDataCommand() : this(null) { }

        public override DataTable ExecuteDataTableByPageIndex(string orderFields, int pageSize, int pageIndex, out int dataCount, bool isQueryCount = true)
        {
            if (pageIndex < 0) { pageIndex = 0; }
            OleDataCommand commnd = new OleDataCommand(ObjectSerializer.Copy(CommandInfo));
            commnd.ConnectionString = ConnectionString;

            dataCount = 0;
            DataTable dt = null;
            if (pageSize < 1)
            {
                dt = ExecuteDataTable();
                dataCount = dt == null ? 0 : dt.Rows.Count;
                return dt;
            }
            commnd.CommandInfo.CommandText = string.Format("SELECT * FROM ( {0} )TB__Page__1 {1}", commnd.CommandInfo.CommandText, string.IsNullOrWhiteSpace(orderFields) ? "" : string.Format("ORDER BY {0}", orderFields));
            dt = commnd.ExecuteDataTable();
            dataCount = dt.Rows.Count;


            int startIndex = pageSize * pageIndex;
            int endIndex = startIndex + pageSize;
            if (endIndex > dataCount)
            {
                endIndex = dataCount;
            }
            if (startIndex >= endIndex - 1)
            {
                startIndex = endIndex - pageSize;
            }
            if (startIndex < 0) startIndex = 0;


            for (int i = dataCount - 1; i >= endIndex; i--)
            {
                dt.Rows.RemoveAt(i);
            }
            for (int i = startIndex - 1; i >= 0; i--)
            {
                dt.Rows.RemoveAt(i);
            }
            return dt;
        }

        public override void ExecuteReaderByPageIndex(string orderFields, int pageSize, int pageIndex, out int dataCount, Action<IDataReader> readData, bool isQueryCount = true)
        {
            if (pageIndex < 0) { pageIndex = 0; }
            OleDataCommand commnd = new OleDataCommand(ObjectSerializer.Copy(CommandInfo));
            commnd.ConnectionString = ConnectionString;

            OleDataCommand commndForCount = new OleDataCommand(ObjectSerializer.Copy(CommandInfo));
            commndForCount.ConnectionString = ConnectionString;
            dataCount = 0;
            if (isQueryCount)
            {
                commndForCount.CommandInfo.CommandText = string.Format(" SELECT COUNT(*) as DataCount FROM({0}) TB__321__Page__789 ; ", commnd.CommandInfo.CommandText);
                dataCount = commndForCount.ExecuteScalar<int>();
            }
            if (pageSize < 1)
            {
                ExecuteReader(readData);
                return;
            }
            commnd.CommandInfo.CommandText = string.Format("SELECT * FROM ( {0} )TB__Page__1 {1}", commnd.CommandInfo.CommandText, string.IsNullOrWhiteSpace(orderFields) ? "" : string.Format("ORDER BY {0}", orderFields));

            int startIndex = pageSize * pageIndex;
            int endIndex = startIndex + pageSize;
            if (endIndex > dataCount)
            {
                endIndex = dataCount;
            }
            if (startIndex >= endIndex - 1)
            {
                startIndex = endIndex - pageSize;
            }
            if (startIndex < 0) startIndex = 0;
            Action<IDataReader> innerReadData = (reader) =>
            {
                for (int i = 0; i < startIndex && reader.Read(); )
                {
                    i++;
                }
                readData(reader);
            };
            commnd.ExecuteReader(innerReadData);
        }
    }
}
