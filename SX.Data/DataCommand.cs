using System;
using System.Collections.Generic;
using System.Text;
using System.Data;
using System.Data.SqlClient;
using System.Reflection;
using System.Configuration;
using System.Data.Common;

namespace SX.Data
{

    public abstract class DataCommand
    {
        public DbCommandInfo CommandInfo { get; internal set; }
        internal string ConnectionString { get; set; }
        public abstract string ExecuteScalar();
        public abstract T ExecuteScalar<T>() where T : struct;
        public abstract void ExecuteReader(Action<IDataReader> readData);
        public abstract int ExecuteNonQuery();
        public abstract DataTable ExecuteDataTable();
        public abstract DataSet ExecuteDataSet();

        /// <summary>
        ///  SQL命令中只能是一个单一的查询语句，此查询语句返回分页前所有的数据。
        /// </summary>
        /// <param name="orderFields">排序字段,字段名为最终返回表的字段名，如："ID DESC,Name ASC"</param>
        /// <param name="pageSize">每页的数据量,小于0时取所有，dataCount =0</param>
        /// <param name="pageIndex">页数，小于0时，当0处理，为第一页</param>
        /// <param name="dataCount">总记录数</param>
        /// <returns></returns>
        public abstract DataTable ExecuteDataTableByPageIndex(string orderFields, int pageSize, int pageIndex, out int dataCount, bool isQueryCount = true);

        /// <summary>
        ///  SQL命令中只能是一个单一的查询语句，此查询语句返回分页前所有的数据。
        /// </summary>
        /// <param name="orderFields">排序字段，如："ID DESC,Name ASC"</param>
        /// <param name="pageSize">每页的数据量,小于0时取所有，dataCount =0</param>
        /// <param name="pageIndex">页数，小于0时，当0处理，为第一页</param>
        /// <param name="dataCount">总记录数</param>
        /// <returns></returns>
        public abstract void ExecuteReaderByPageIndex(string orderFields, int pageSize, int pageIndex, out int dataCount, Action<IDataReader> readData, bool isQueryCount = true);

        private void SetParametersValue<T>(T info)
        {
            CommandInfo.SetParameterValue<T>(info);
        }

        public virtual List<T> ExecuteListByPageIndex<T>(string orderFields, int pageSize, int pageIndex, out int dataCount, FieldValueTransform transform = null, bool isQueryCount = true) where T : class ,new()
        {
            List<T> tList = new List<T>();
            ExecuteReaderByPageIndex(orderFields, pageSize, pageIndex, out dataCount, dr =>
            {
                tList = ExecuteList<T>(dr, pageSize, transform);
            });
            return tList;
        }


        //public QueryResult<T> ExecuteListByPageIndex<T>(QueryInfo query) where T : class ,new()
        //{
        //    List<T> tList = new List<T>();
        //    int dataCount;
        //    ExecuteListByPageIndex<T>(query.OrderFields, query.PageSize, query.PageIndex, out dataCount);
        //    QueryResult<T> result = new QueryResult<T>(query);
        //    result.TotalCount = dataCount;
        //    return result;
        //}

        public T ExecuteEntity<T>(FieldValueTransform transform = null) where T : class ,new()
        {
            T t = default(T);
            ExecuteReader(dr =>
            {
                t = ExecuteEntity<T>(dr, transform);
            });
            return t;
        }

        public List<T> ExecuteList<T>(FieldValueTransform transform = null) where T : class ,new()
        {
            List<T> tList = new List<T>();
            ExecuteReader(dr =>
            {
                tList = ExecuteList<T>(dr, transform);
            });
            return tList;
        }

        public T ExecuteEntity<T>(DataRow dr, FieldValueTransform transform = null) where T : class, new()
        {
            if (dr != null)
            {
                return DataMapper.DataRowToEntity<T>(dr, transform);
            }
            return null;
        }

        public T ExecuteEntity<T>(IDataReader dr, FieldValueTransform transform = null) where T : class, new()
        {
            return DataMapper.DataReaderToEntity<T>(dr, transform);
        }

        public List<T> ExecuteList<T>(IDataReader dr, FieldValueTransform transform = null) where T : class, new()
        {
            return DataMapper.DataReaderToList<T>(dr, transform);
        }

        public List<T> ExecuteList<T>(IDataReader dr, int readCount, FieldValueTransform transform = null) where T : class, new()
        {
            return DataMapper.DataReaderToList<T>(dr, transform, true, readCount);
        }

        public List<T> ExecuteList<T>(DataTable dt, FieldValueTransform transform = null) where T : class, new()
        {
            if (dt != null)
            {
                return DataMapper.DataTableToList<T>(dt, transform);
            }
            return null;
        }

        public List<T> ExecuteList<T>(DataRowCollection drs) where T : class, new()
        {
            List<T> list = new List<T>();
            if (drs != null)
            {
                foreach (DataRow dr in drs)
                {
                    list.Add(ExecuteEntity<T>(dr));
                }
            }
            return list;
        }

        public List<T> ExecuteList<T>(DataRow[] drs) where T : class, new()
        {
            List<T> list = new List<T>();
            if (drs != null)
            {
                foreach (DataRow dr in drs)
                {
                    list.Add(ExecuteEntity<T>(dr));
                }
            }
            return list;
        }
    }

    public abstract class DataCommand<TDbConnection, TDbCommand, TDbDataAdapter, TDbParameter> : DataCommand
        where TDbConnection : DbConnection, new()
        where TDbCommand : DbCommand, new()
        where TDbDataAdapter : DbDataAdapter, new()
        where TDbParameter : DbParameter, new()
    {
        public DataCommand(DbCommandInfo commandInfo)
        {
            this.CommandInfo = commandInfo;
        }
        public DataCommand() : this(null) { }

        protected virtual TransactionConnection CreateConnection()
        {
            return TransactionConnectionManager<TDbConnection>.CreateDbConnection(ConnectionString);
        }

        protected virtual System.Data.Common.DbCommand CreateDbCommand()
        {
            return new TDbCommand();
        }

        protected virtual System.Data.Common.DbDataAdapter CreateDbDataAdapter()
        {
            return new TDbDataAdapter();
        }

        protected event Action PreExecute;

        protected virtual void ExecuteSqlText(string sqlCommandText, CommandType commandType, DbParameterInfoList parameters, Action<DbCommand> commandHandler)
        {
            using (TransactionConnection connection = CreateConnection())
            {
                using (DbCommand command = CreateDbCommand())
                {
                    if (parameters != null && parameters.Count > 0)
                    {
                        foreach (DbParameterInfo info in parameters)
                        {
                            if (string.IsNullOrWhiteSpace(info.Name))
                            {
                                continue;
                            }
                            object value = FormatConditionValue(info.Value, info.DbType);
                            DbParameter dbPar = new TDbParameter();
                            dbPar.ParameterName = info.Name;
                            dbPar.Value = value;
                            dbPar.DbType = info.DbType;
                            dbPar.Direction = info.Direction;
                            dbPar.Size = info.Size;
                            command.Parameters.Add(dbPar);
                        }
                    }

                    command.CommandText = sqlCommandText;
                    command.CommandType = commandType;
                    command.Connection = connection.Connection;
                    commandHandler(command);

                    if (parameters != null && parameters.Count > 0)
                    {
                        foreach (DbParameter par in command.Parameters)
                        {
                            parameters[par.ParameterName].Value = par.Value;
                        }
                    }
                }
            }
        }

        public void ExecuteSqlText(string sqlCommandText, DbParameterInfoList parameters, Action<DbCommand> commandHandler)
        {
            ExecuteSqlText(sqlCommandText, CommandType.Text, parameters, commandHandler);
        }
        public void ExecuteSqlText(string sqlCommandText, Action<DbCommand> commandHandler)
        {
            ExecuteSqlText(sqlCommandText, CommandType.Text, null, commandHandler);
        }
        private void ExecuteCommand(Action<DbCommand> commandHandler)
        {
            if (PreExecute != null)
            {
                PreExecute();
            }

            ExecuteSqlText(CommandInfo.CommandText, CommandInfo.CommandType, CommandInfo.Parameters, commandHandler);
        }

        #region DataCommand 成员

        public override string ExecuteScalar()
        {
            object value = null;
            ExecuteCommand(command =>
            {
                value = command.ExecuteScalar();
            });
            return value == null ? null : value.ToString();
        }

        public override T ExecuteScalar<T>()
        {
            object value = null;
            ExecuteCommand(command =>
            {
                value = command.ExecuteScalar();
            });
            if (value == null || value == DBNull.Value)
            {
                return default(T);
            }
            return (T)Convert.ChangeType(value, typeof(T));
        }

        public override void ExecuteReader(Action<IDataReader> readData)
        {
            ExecuteCommand(command =>
            {
                using (IDataReader reader = command.ExecuteReader())
                {
                    readData(reader);
                }
            });
        }

        public override int ExecuteNonQuery()
        {
            int value = 0;
            ExecuteCommand(command =>
            {
                value = command.ExecuteNonQuery();
            });
            return value;
        }

        public override DataTable ExecuteDataTable()
        {
            DataTable dt = new DataTable();
            int rowCount = 0;
            ExecuteCommand(command =>
            {
                using (DbDataAdapter adapter = CreateDbDataAdapter())
                {
                    adapter.SelectCommand = command;
                    rowCount = adapter.Fill(dt);
                }
            });
            return dt;
        }

        public override DataSet ExecuteDataSet()
        {
            DataSet ds = new DataSet();
            int rowCount = 0;
            ExecuteCommand(command =>
            {
                using (DbDataAdapter adapter = CreateDbDataAdapter())
                {
                    adapter.SelectCommand = command;
                    rowCount = adapter.Fill(ds);
                }
            });
            return ds;
        }

        #endregion

        protected virtual object FormatConditionValue(object value, DbType dbType)
        {
            return SqlHelper.FormatConditionValue(value, dbType);
        }
    }
}
