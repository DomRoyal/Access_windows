using System;
using System.Collections.Generic;
using System.IO;
using System.Configuration;
using System.Xml;
using System.Data;
using System.Data.Common;
using System.Data.SQLite;
using System.Data.OleDb;
using System.Runtime.InteropServices;
using ADOX;
namespace SX.Data
{
    public class DataCommandManager
    {
        private static Dictionary<DBType, Type> dicDataCommandType;
        private static List<ConnectionStringInfo> connectionStringList;
        private static string dataFilesDirectory;

        static DataCommandManager()
        {
            dataFilesDirectory = Path.Combine(AppDomain.CurrentDomain.SetupInformation.ApplicationBase, "Config/Data/");

            #region 注册默认SQL命令处理程序
            dicDataCommandType = new Dictionary<DBType, Type>();
            dicDataCommandType.Add(DBType.Sql, typeof(SqlDataCommand));
            dicDataCommandType.Add(DBType.Ole, typeof(OleDataCommand));
            dicDataCommandType.Add(DBType.SQLite, typeof(SQLiteDataCommand));
            #endregion

            #region  注册默认连接字符串
            connectionStringList = new List<ConnectionStringInfo>();
            if (System.Configuration.ConfigurationManager.ConnectionStrings != null)
            {
                foreach (ConnectionStringSettings setting in System.Configuration.ConfigurationManager.ConnectionStrings)
                {
                    SX.Data.ConnectionStringInfo info = new SX.Data.ConnectionStringInfo
                    {
                        DBType = SX.Data.DBType.Sql,
                        Name = setting.Name,
                        ConnectionString = setting.ConnectionString
                    };
                    if (setting.ProviderName == "System.Data.OleDb")
                    {
                        info.DBType = SX.Data.DBType.Ole;
                    }
                    else if (setting.ProviderName == "System.Data.OracleClient")
                    {
                        info.DBType = SX.Data.DBType.Oracle;
                    }
                    else if (setting.ProviderName == "System.Data.SqlClient")
                    {
                        info.DBType = SX.Data.DBType.Sql;
                    }
                    else if (setting.ProviderName == "System.Data.SQLite")
                    {
                        info.DBType = SX.Data.DBType.SQLite;
                    }
                    else
                    {
                        continue;
                    }
                    connectionStringList.Add(info);
                }
            }
            #endregion
        }
        #region 创建SqlLite文件
        public static string CreataSqlFile(string path, string fileName)
        {
            string databaseFilePath = path + "\\" + fileName;
            var directoryPath = System.IO.Path.GetDirectoryName(databaseFilePath);
            if (!System.IO.Directory.Exists(directoryPath))
            {
                System.IO.Directory.CreateDirectory(directoryPath);
            }
            // 创建新的SQLite数据库文件
            string connectionString = $"Provider=Microsoft.ACE.OLEDB.12.0;Data Source={databaseFilePath};";
            // 创建新的SQLite数据库文件

            string directory = Path.GetDirectoryName(databaseFilePath);
            if (!Directory.Exists(directory))
                Directory.CreateDirectory(directory);

            Catalog catalog = new Catalog();
            catalog.Create($"Provider=Microsoft.ACE.OLEDB.12.0;Data Source={databaseFilePath};");
            Marshal.ReleaseComObject(catalog);
            catalog = null;


            using (var connection = new OleDbConnection(connectionString))
            {
                connection.Open();

            

               string sql = @"CREATE TABLE ProjectInfo (
                              [ProjectName]  VARCHAR(255),
                              [Password]  VARCHAR(255),
                              [Step]  VARCHAR(255),
                              [CreateTime]  VARCHAR(255),
                              [EditTime] VARCHAR(255),
                              [Data]  MEMO,
                              [SYLX] VARCHAR(255)
                            );";
                using (var command = new OleDbCommand(sql, connection))
                {
                    command.ExecuteNonQuery();
                }
                sql = @"CREATE TABLE FileInfo (
                              [NO]    AUTOINCREMENT PRIMARY KEY,
                              [GUID]  VARCHAR(255),
                              [Name]   VARCHAR(255),
                              [Path]  VARCHAR(255),
                              [Velocity]  VARCHAR(255),
                              [SFJQ]  VARCHAR(255),
                              [SFXYFX]  VARCHAR(255),
                              [Data] MEMO
                            )";
                using (var command = new OleDbCommand(sql, connection))
                {
                    command.ExecuteNonQuery();
                }
                sql = @"CREATE TABLE SensorData (
                              [FileGUID] VARCHAR(255),
                              [GUID] VARCHAR(255),
                              [Name] VARCHAR(255),
                              [Data] MEMO
                            )";
                using (var command = new OleDbCommand(sql, connection))
                {
                    command.ExecuteNonQuery();
                }
                sql = @"CREATE TABLE SensorSJData (
                              [FileGUID] VARCHAR(255),
                              [GUID] VARCHAR(255),
                              [Data] MEMO
                            )";
                using (var command = new OleDbCommand(sql, connection))
                {
                    command.ExecuteNonQuery();
                }
                sql = @"CREATE TABLE CSSensorData (
                              [FileGUID] VARCHAR(255),
                              [GUID] VARCHAR(255),
                              [Data] MEMO
                            )";
                using (var command = new OleDbCommand(sql, connection))
                {
                    command.ExecuteNonQuery();
                }

                // 这里可以创建表等数据库对象
                // 例如：connection.CreateTable<YourTableClass>();
                connection.Close();
            }

            return databaseFilePath;
        }
        #endregion


        public static void WriteBatchSensorSJData(List<SensorSJData> dataList, string datapath)
        {
            using (var con = new SQLiteConnection($"Data Source={datapath}"))
            {
                con.Open();
                using (SQLiteCommand command = new SQLiteCommand(con))
                {
                    using (var trans = con.BeginTransaction())
                    {
                        try
                        {

                            command.CommandText = "INSERT INTO SensorSJData (FileGUID, GUID,X,Y) VALUES (@FileGUID, @GUID,@X,@Y);";
                            // 使用 Dapper 批量插入
                            foreach (var data in dataList)
                            {
                                SQLiteParameter col1Param = new SQLiteParameter("@FileGUID", DbType.String);
                                col1Param.Value = data.FileGUID;
                                command.Parameters.Add(col1Param);

                                SQLiteParameter col2Param = new SQLiteParameter("@GUID", DbType.String);
                                col2Param.Value = data.GUID;
                                command.Parameters.Add(col2Param);

                                SQLiteParameter col3Param = new SQLiteParameter("@X", DbType.Double);
                                col3Param.Value = data.X;
                                command.Parameters.Add(col3Param);

                                SQLiteParameter col4Param = new SQLiteParameter("@Y", DbType.Double);
                                col4Param.Value = data.Y;
                                command.Parameters.Add(col4Param);
                                // 执行插入
                                command.ExecuteNonQuery();

                                // 清除参数，以便下一次迭代
                                command.Parameters.Clear();
                            }

                            trans.Commit();
                        }
                        catch (Exception ex)
                        {
                            trans.Rollback();
                            throw new Exception("写入数据失败");
                        }
                    }
                }
                con.Close();
            }
        }

        #region 取得SQL配置命令列表
        private const string DataFilesConfigName = "DataFiles.config";

        private string GetFileFullName(string fileName)
        {
            return Path.Combine(dataFilesDirectory, fileName);
        }

        private List<string> GetDataFiles()
        {
            string fullName = GetFileFullName(DataFilesConfigName);
            XmlDocument xmlDoc = new XmlDocument();
            xmlDoc.Load(fullName);
            XmlNodeList xnList = xmlDoc.SelectNodes("//files/add");
            List<string> fileNameList = new List<string>(xnList.Count);
            foreach (XmlNode xn in xnList)
            {
                string fileName = xn.InnerText.Trim().ToLower();
                if (!fileNameList.Contains(fileName))
                {
                    fileNameList.Add(fileName);
                }
            }
            return fileNameList;
        }

        private DbCommandInfoList _dbCommandInfoList;
        private DbCommandInfoList ALLDbCommandInfoList
        {
            get
            {
                if (_dbCommandInfoList == null || _dbCommandInfoList.Count == 0)
                {
                    lock (this)
                    {
                        if (_dbCommandInfoList == null || _dbCommandInfoList.Count == 0)
                        {
                            //List<string> commandFiles = GetDataFiles();
                            string[] commandFiles = Directory.GetFiles(dataFilesDirectory, "*_data.config", SearchOption.AllDirectories);
                            _dbCommandInfoList = new DbCommandInfoList();
                            foreach (string fileName in commandFiles)
                            {
                                string fullName = fileName;// GetFileFullName(fileName);
                                DbCommandInfoList tlist = XmlSerializer.DeserializeFromFile<DbCommandInfoList>(fullName);
                                if (tlist != null && tlist.Count > 0)
                                {
                                    _dbCommandInfoList.AddRange(tlist);
                                }
                            }
                        }
                    }
                }
                return _dbCommandInfoList;
            }
        }

        private static object instanceLocker = new object();
        private static DataCommandManager _instance;
        private static DataCommandManager Instance
        {
            get
            {
                if (_instance == null)
                {
                    lock (instanceLocker)
                    {
                        if (_instance == null)
                        {
                            _instance = new DataCommandManager();
                        }
                    }
                }
                return _instance;
            }
        }
        #endregion

        #region 注册连接字符串
        /// <summary>
        /// 注册连接字符串信息
        /// </summary>
        /// <param name="info"></param>
        public static void RegisterConnectionStringInfo(ConnectionStringInfo info)
        {
            if (info != null && !connectionStringList.Exists(i => i.Name == info.Name))
            {
                connectionStringList.Add(info);
            }
        }

        public static void ClearAllConnectionStringInfo()
        {
            connectionStringList.Clear();
        }

        private static ConnectionStringInfo GetConnectionStringByName(string name)
        {
            var info = connectionStringList.Find(i => name == i.Name);
            return info;
        }
        #endregion

        /// <summary>
        /// 注册数据库查询命令处理程序：T
        /// </summary>
        /// <typeparam name="T">要注册的类型</typeparam>
        /// <param name="dbType">数据库类型</param>
        /// <param name="isReplace">如果已经注册过，是否用当前注册程序覆盖</param>
        public static void RegisterDataCommandType<T, TDbConnection, TDbCommand, TDbDataAdapter, TDbParameter>(DBType dbType, bool isReplace = false)
            where T : DataCommand<TDbConnection, TDbCommand, TDbDataAdapter, TDbParameter>, new()
            where TDbConnection : DbConnection, new()
            where TDbCommand : DbCommand, new()
            where TDbDataAdapter : DbDataAdapter, new()
            where TDbParameter : DbParameter, new()
        {
            if (!dicDataCommandType.ContainsKey(dbType))
            {
                dicDataCommandType.Add(dbType, typeof(T));
            }
            else if (isReplace)
            {
                dicDataCommandType[dbType] = typeof(T);
            }
        }

        public static TDataCommand CreateCommand<TDataCommand, TDbConnection, TDbCommand, TDbDataAdapter, TDbParameter>(string commandName)
            where TDataCommand : DataCommand<TDbConnection, TDbCommand, TDbDataAdapter, TDbParameter>
            where TDbConnection : DbConnection, new()
            where TDbCommand : DbCommand, new()
            where TDbDataAdapter : DbDataAdapter, new()
            where TDbParameter : DbParameter, new()
        {
            DataCommand command = CreateCommand(commandName);
            return command as TDataCommand;
        }
        /// <summary>
        /// 根据配置文件中的SQL命令名称创建SQL命令
        /// </summary>
        /// <param name="commandName"></param>
        /// <returns></returns>
        public static DataCommand CreateCommand(string commandName)
        {
            DbCommandInfo commandInfo = Instance.ALLDbCommandInfoList[commandName];

            if (commandInfo == null)
            {
                throw new Exception(string.Format("没有找到名为“{0}”的SQL命令", commandName));
            }
            if (String.IsNullOrWhiteSpace(commandInfo.ConnectionName))
            {
                throw new Exception(string.Format("请为名为“{0}”的SQL命令，配置数据库连接字符串名称。", commandName));
            }
            ConnectionStringInfo csInfo = GetConnectionStringByName(commandInfo.ConnectionName);
            if (csInfo == null)
            {
                throw new Exception(string.Format("没有找到名称“{0}”的连接字符串，请通过“SX.Data.DataCommandManager.RegisterConnectionString(ConnectionStringInfo info)”注册连接字符串。", commandInfo.ConnectionName));
            }

            DataCommand command = null;
            if (dicDataCommandType.ContainsKey(csInfo.DBType))
            {
                Type dcType = dicDataCommandType[csInfo.DBType];
                command = Activator.CreateInstance(dcType) as DataCommand;
            }
            else
            {
                throw new NotImplementedException(string.Format("还没有实现，数据库类型为“{0}”的数据查询管理。", csInfo.DBType.ToString()));
            }
            command.CommandInfo = ObjectSerializer.Copy(commandInfo);
            command.ConnectionString = csInfo.ConnectionString;
            return command;
        }

        /// <summary>
        ///自定义链接使用根据配置文件中的SQL
        /// </summary>
        /// <param name="commandName"></param>
        /// <param name="connectionName"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        /// <exception cref="NotImplementedException"></exception>
        public static DataCommand CreateCustomeCommand(string commandName, string connectionName)
        {
            DbCommandInfo commandInfo = Instance.ALLDbCommandInfoList[commandName];
            commandInfo.ConnectionName = connectionName;
            if (commandInfo == null)
            {
                throw new Exception(string.Format("没有找到名为“{0}”的SQL命令", commandName));
            }
            //if (String.IsNullOrWhiteSpace(commandInfo.ConnectionName))
            //{
            //    throw new Exception(string.Format("请为名为“{0}”的SQL命令，配置数据库连接字符串名称。", commandName));
            //}
            ConnectionStringInfo csInfo = GetConnectionStringByName(connectionName);
            if (csInfo == null)
            {
                throw new Exception(string.Format("没有找到名称“{0}”的连接字符串，请通过“SX.Data.DataCommandManager.RegisterConnectionString(ConnectionStringInfo info)”注册连接字符串。", commandInfo.ConnectionName));
            }

            DataCommand command = null;
            if (dicDataCommandType.ContainsKey(csInfo.DBType))
            {
                Type dcType = dicDataCommandType[csInfo.DBType];
                command = Activator.CreateInstance(dcType) as DataCommand;
            }
            else
            {
                throw new NotImplementedException(string.Format("还没有实现，数据库类型为“{0}”的数据查询管理。", csInfo.DBType.ToString()));
            }
            command.CommandInfo = ObjectSerializer.Copy(commandInfo);
            command.ConnectionString = csInfo.ConnectionString;
            return command;
        }

        /// <summary>
        /// 创建自定义的SQL命令，而不是从配置文件中读取
        /// </summary>
        /// <param name="connectionName"></param>
        /// <param name="commandText"></param>
        /// <param name="commandType"></param>
        /// <returns></returns>
        public static DataCommand CreateCustomeCommand(string connectionName, string commandText, CommandType commandType = CommandType.Text)
        {
            DbCommandInfo commandInfo = new DbCommandInfo
            {
                ConnectionName = connectionName,
                CommandType = commandType,
                CommandText = commandText,
                Name = "自定义SQL命令"
            };

            if (String.IsNullOrWhiteSpace(commandInfo.ConnectionName))
            {
                throw new Exception("数据库连接字符串名称不能为空，请与系统配置文件中的连接字串名称一致。");
            }
            ConnectionStringInfo csInfo = GetConnectionStringByName(commandInfo.ConnectionName);
            if (csInfo == null)
            {
                throw new Exception(string.Format("没有找到名称“{0}”的连接字符串，请通过“SX.Data.DataCommandManager.RegisterConnectionString(ConnectionStringInfo info)”注册连接字符串。", commandInfo.Name));
            }

            DataCommand command = null;
            if (dicDataCommandType.ContainsKey(csInfo.DBType))
            {
                Type dcType = dicDataCommandType[csInfo.DBType];
                command = Activator.CreateInstance(dcType) as DataCommand;
            }
            else
            {
                throw new NotImplementedException(string.Format("还没有实现，数据库类型为“{0}”的数据查询管理。", csInfo.DBType.ToString()));
            }
            command.CommandInfo = ObjectSerializer.Copy(commandInfo);
            command.ConnectionString = csInfo.ConnectionString;
            return command;
        }

    }
}
