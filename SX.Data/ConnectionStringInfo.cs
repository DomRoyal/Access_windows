using System;
using System.Collections.Generic;
using System.Text;
using System.Data;
using System.Linq;
using System.Reflection;
using System.Data.Common;
using System.Transactions;

namespace SX.Data
{
    public class ConnectionStringInfo
    {
        public string Name { get; set; }
        public string ConnectionString { get; set; }
        public DBType DBType { get; set; }
    }
    public enum DBType
    {
        /// <summary>
        /// SQL Server
        /// </summary>
        Sql,
        /// <summary>
        /// Ole DB
        /// </summary>
        Ole,
        /// <summary>
        /// Oracle 
        /// </summary>
        Oracle,
        /// <summary>
        /// SQLite 
        /// </summary>
        SQLite
    }
}
