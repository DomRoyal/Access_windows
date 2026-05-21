using SX.Data;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Markup;
using System.Xml.Linq;
using Utf8Json;

namespace win_app
{

    public static class DataCommon
    {
        private static string dataGiud;
        private static string dataPath;


        public class DataResult
        {
            public string Data { get; set; }

        }
       
        public static void InitData()
        {
            if (string.IsNullOrEmpty(ProjectInfo.Project.DataPath))
            {
                throw new Exception("没有找到数据文件");
            }
            if (string.IsNullOrEmpty(ProjectInfo.Project.GUID))
            {
                string guid = Guid.NewGuid().ToString();
                ProjectInfo.Project.GUID = guid;
            }
            ConnectionStringInfo connectionStringInfo = new ConnectionStringInfo();
            string constr = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + ProjectInfo.Project.DataPath;
            connectionStringInfo.Name = ProjectInfo.Project.GUID;
            connectionStringInfo.ConnectionString = constr;
            connectionStringInfo.DBType = DBType.Ole;
            //DataCommandManager.ClearAllConnectionStringInfo();
            DataCommandManager.RegisterConnectionStringInfo(connectionStringInfo);
            dataGiud = ProjectInfo.Project.GUID;
            dataPath = ProjectInfo.Project.DataPath;
        }

        public static void AddFFile()
        {
            DataCommand dataCommand = DataCommandManager.CreateCommand("ProjectFile_Insert");
            dataCommand.CommandInfo.AddOrSetParameter("@Name", ProjectInfo.Project.ProjectName);
            dataCommand.CommandInfo.AddOrSetParameter("@CreateTime", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
            dataCommand.CommandInfo.AddOrSetParameter("@DataPath", ProjectInfo.Project.DataPath);
            dataCommand.CommandInfo.AddOrSetParameter("@GUID", ProjectInfo.Project.GUID);
            dataCommand.CommandInfo.AddOrSetParameter("@EditTime", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
            dataCommand.CommandInfo.AddOrSetParameter("@SYLX", ProjectInfo.Project.SYLX);
            dataCommand.ExecuteNonQuery();
        }


        public static List<Project> GetFile()
        {
            DataCommand dataCommand = DataCommandManager.CreateCommand("ProjectFile_Get");
            List<Project> res = dataCommand.ExecuteList<Project>();
            return res;
        }

        public static void DelFile(string guid)
        {
            DataCommand dataCommand = DataCommandManager.CreateCommand("ProjectFile_Del");
            dataCommand.CommandInfo.AddOrSetParameter("@GUID", guid);
            dataCommand.ExecuteNonQuery(); ;
        }
        public static void AddProject()
        {
            AddFFile();
            string json = Common.JsonSerializer(ProjectInfo.Project).ToString();
            DataCommand dataCommand = DataCommandManager.CreateCustomeCommand("ProjectInfo_Insert", dataGiud);
            dataCommand.CommandInfo.AddOrSetParameter("@ProjectName", ProjectInfo.Project.ProjectName);
            dataCommand.CommandInfo.AddOrSetParameter("@Password", ProjectInfo.Project.Password);
            dataCommand.CommandInfo.AddOrSetParameter("@Step", ProjectInfo.Project.Step);
            dataCommand.CommandInfo.AddOrSetParameter("@CreateTime", ProjectInfo.Project.CreateTime);
            dataCommand.CommandInfo.AddOrSetParameter("@EditTime", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
            dataCommand.CommandInfo.AddOrSetParameter("@Data", json);
            dataCommand.CommandInfo.AddOrSetParameter("@SYLX", ProjectInfo.Project.SYLX);
            dataCommand.ExecuteNonQuery();
        }

        public static void EditProject()
        {
            string json = Common.JsonSerializer(ProjectInfo.Project);
            DataCommand dataCommand = DataCommandManager.CreateCustomeCommand("ProjectInfo_Update", dataGiud);
            dataCommand.CommandInfo.AddOrSetParameter("@Step", ProjectInfo.Project.Step);
            dataCommand.CommandInfo.AddOrSetParameter("@EditTime", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
            dataCommand.CommandInfo.AddOrSetParameter("@Data", json);
            dataCommand.ExecuteNonQuery();
        }

        public static Project GetProject()
        {
            DataCommand dataCommand = DataCommandManager.CreateCustomeCommand("ProjectInfo_Select", dataGiud);
            DataResult res = dataCommand.ExecuteEntity<DataResult>();
            Project p = JsonSerializer.Deserialize<Project>(res.Data);
            return p;
        }

        public static void AddFileInfo(FileInfo data)
        {
            string json = Common.JsonSerializer(data);
            DataCommand dataCommand = DataCommandManager.CreateCustomeCommand("FileInfo_Insert", dataGiud);
            dataCommand.CommandInfo.AddOrSetParameter("@GUID", data.GUID);
            dataCommand.CommandInfo.AddOrSetParameter("@Name", data.Name);
            dataCommand.CommandInfo.AddOrSetParameter("@Path", data.Path);
            dataCommand.CommandInfo.AddOrSetParameter("@Velocity", data.Velocity);
            dataCommand.CommandInfo.AddOrSetParameter("@SFJQ", 0);
            dataCommand.CommandInfo.AddOrSetParameter("@SFXYFX", 0);
            dataCommand.CommandInfo.AddOrSetParameter("@Data", json);
            dataCommand.ExecuteNonQuery();
        }

       
        public static void AddSensorData(SensorData data)
        {
            SensorData nodata = data.DeepCopyNoData();
            string json = Common.JsonSerializer(nodata);
            DataCommand dataCommand = DataCommandManager.CreateCustomeCommand("SensorData_Insert", dataGiud);
            dataCommand.CommandInfo.AddOrSetParameter("@FileGUID", data.FileGuid);
            dataCommand.CommandInfo.AddOrSetParameter("@GUID", data.GUID);
            dataCommand.CommandInfo.AddOrSetParameter("@Name", data.Name);
            dataCommand.CommandInfo.AddOrSetParameter("@Data", json);
            dataCommand.ExecuteNonQuery();

            string ddata = Common.JsonSerializer(data.Data);
            DataCommand dataCommand1 = DataCommandManager.CreateCustomeCommand("SensorSJData_Insert", dataGiud);
            dataCommand1.CommandInfo.AddOrSetParameter("@FileGUID", data.FileGuid);
            dataCommand1.CommandInfo.AddOrSetParameter("@GUID", data.GUID);
            dataCommand1.CommandInfo.AddOrSetParameter("@Data", ddata);
            dataCommand1.ExecuteNonQuery();

            DataCommand dataCommand2 = DataCommandManager.CreateCustomeCommand("CSSensorData_Insert", dataGiud);
            dataCommand2.CommandInfo.AddOrSetParameter("@FileGUID", data.FileGuid);
            dataCommand2.CommandInfo.AddOrSetParameter("@GUID", data.GUID);
            dataCommand2.CommandInfo.AddOrSetParameter("@Data", ddata);
            dataCommand2.ExecuteNonQuery();
        }

        public static List<SensorData> GetSensorDataDataList(string fileguid)
        {
            List<SensorData> datas = new List<SensorData>();
            DataCommand dataCommand = DataCommandManager.CreateCustomeCommand("SensorData_DataList", dataGiud);
            dataCommand.CommandInfo.AddOrSetParameter("@FileGUID", fileguid);
            List<DataResult> res = dataCommand.ExecuteList<DataResult>();
            if (res != null)
            {
                foreach (var item in res)
                {
                    SensorData data = JsonSerializer.Deserialize<SensorData>(item.Data);
                    string d = GetSensorSJDataListByGUID(fileguid, data.GUID);
                    data.Data = JsonSerializer.Deserialize<MatrixXd>(d);
                    datas.Add(data);
                }
            }
            return datas;
        }

        public static List<SensorData> GetSensorDataNoDataList(string fileguid)
        {
            List<SensorData> datas = new List<SensorData>();
            DataCommand dataCommand = DataCommandManager.CreateCustomeCommand("SensorData_DataList", dataGiud);
            dataCommand.CommandInfo.AddOrSetParameter("@FileGUID", fileguid);
            List<DataResult> res = dataCommand.ExecuteList<DataResult>();
            if (res != null)
            {
                foreach (var item in res)
                {
                    SensorData data = JsonSerializer.Deserialize<SensorData>(item.Data);
                    datas.Add(data);
                }
            }
            return datas;
        }
        public static string GetSensorSJDataListByGUID(string fileguid,string guid)
        {
            List<SensorData> datas = new List<SensorData>();
            DataCommand dataCommand = DataCommandManager.CreateCustomeCommand("SensorSJData_ByGUID", dataGiud);
            dataCommand.CommandInfo.AddOrSetParameter("@FileGUID", fileguid);
            dataCommand.CommandInfo.AddOrSetParameter("@GUID", guid);
            DataResult res = dataCommand.ExecuteEntity<DataResult>();
            return res.Data;
        }
        public static string GetSensorCSSJDataListByGUID(string fileguid, string guid)
        {
            List<SensorData> datas = new List<SensorData>();
            DataCommand dataCommand = DataCommandManager.CreateCustomeCommand("SensorYSSJData_ByGUID", dataGiud);
            dataCommand.CommandInfo.AddOrSetParameter("@FileGUID", fileguid);
            dataCommand.CommandInfo.AddOrSetParameter("@GUID", guid);
            DataResult res = dataCommand.ExecuteEntity<DataResult>();
            return res.Data;
        }

        public static void AddCSSensorData(SensorData data)
        {
            
        }
        public static FileInfo GetFileInfoByGUID(string guid)
        {
            DataCommand dataCommand = DataCommandManager.CreateCustomeCommand("FileInfo_Select", dataGiud);
            dataCommand.CommandInfo.AddOrSetParameter("@GUID", guid);
            DataResult res = dataCommand.ExecuteEntity<DataResult>();
            FileInfo file = JsonSerializer.Deserialize<FileInfo>(res.Data);
            return file;
        }

        public static List<FileInfo> GetFileInfoList()
        {
            DataCommand dataCommand = DataCommandManager.CreateCustomeCommand("FileInfo_List", dataGiud);
            List<FileInfo> info = dataCommand.ExecuteList<FileInfo>();
            return info;
        }

        public static List<FileInfo> GetFileInfoDataList()
        {
            DataCommand dataCommand = DataCommandManager.CreateCustomeCommand("FileInfo_DataList", dataGiud);
            List<DataResult> info = dataCommand.ExecuteList<DataResult>();
            List<FileInfo> files = new List<FileInfo>();
            foreach(var item in info)
            {
                FileInfo file = JsonSerializer.Deserialize<FileInfo>(item.Data);
                files.Add(file);
            }
            return files;
        }

        public static void EditFileInfo(FileInfo data)
        {
            string json = Common.JsonSerializer(data);
            DataCommand dataCommand = DataCommandManager.CreateCustomeCommand("FileInfo_Update", dataGiud);
            dataCommand.CommandInfo.AddOrSetParameter("@Velocity", data.Velocity);
            dataCommand.CommandInfo.AddOrSetParameter("@Data", json);
            dataCommand.CommandInfo.AddOrSetParameter("@GUID", data.GUID);
            dataCommand.ExecuteNonQuery(); ;
        }
        public static void DelFileInfo(string guid)
        {
            DataCommand dataCommand = DataCommandManager.CreateCustomeCommand("FileInfo_Del", dataGiud);
            dataCommand.CommandInfo.AddOrSetParameter("@GUID", guid);
            dataCommand.ExecuteNonQuery(); ;
        }

        public static void DelSensorData(string guid)
        {
            DataCommand dataCommand = DataCommandManager.CreateCustomeCommand("SensorData_Del", dataGiud);
            dataCommand.CommandInfo.AddOrSetParameter("@GUID", guid);
            dataCommand.ExecuteNonQuery(); ;
        }

        public static void HYFileInfo(string guid)
        {
            DataCommand dataCommand = DataCommandManager.CreateCustomeCommand("FileInfo_HY", dataGiud);
            dataCommand.CommandInfo.AddOrSetParameter("@FileGUID", guid);
            dataCommand.ExecuteNonQuery(); ;
        }

        public static void EditSensorData(SensorData data)
        {
            SensorData nodata = data.DeepCopyNoData();
            string json = Common.JsonSerializer(nodata);
            DataCommand dataCommand = DataCommandManager.CreateCustomeCommand("SensorData_Update", dataGiud);
            dataCommand.CommandInfo.AddOrSetParameter("@Data", json);
            dataCommand.CommandInfo.AddOrSetParameter("@GUID", data.GUID);
            dataCommand.ExecuteNonQuery(); ;
        }

        public static void EditSensorDataAndData(SensorData data)
        {
            SensorData nodata = data.DeepCopyNoData();
            string json = Common.JsonSerializer(nodata);
            DataCommand dataCommand = DataCommandManager.CreateCustomeCommand("SensorData_Update", dataGiud);
            dataCommand.CommandInfo.AddOrSetParameter("@Data", json);
            dataCommand.CommandInfo.AddOrSetParameter("@GUID", data.GUID);
            dataCommand.ExecuteNonQuery(); ;

            string d = Common.JsonSerializer(data.Data);
            DataCommand dataCommand1 = DataCommandManager.CreateCustomeCommand("SensorSJData_Update", dataGiud);
            dataCommand1.CommandInfo.AddOrSetParameter("@Data", d);
            dataCommand1.CommandInfo.AddOrSetParameter("@GUID", data.GUID);
            dataCommand1.ExecuteNonQuery(); ;
        }

        public static void EditSensorDataXYFX(string fileguid)
        {
            DataCommand dataCommand = DataCommandManager.CreateCustomeCommand("FileInfo_Update_XYFX", dataGiud);
            dataCommand.CommandInfo.AddOrSetParameter("@FileGUID", fileguid);
            dataCommand.ExecuteNonQuery(); ;
        }

        public static void EditSensorDataJQ(string fileguid)
        {
            DataCommand dataCommand = DataCommandManager.CreateCustomeCommand("FileInfo_Update_JQ", dataGiud);
            dataCommand.CommandInfo.AddOrSetParameter("@FileGUID", fileguid);
            dataCommand.ExecuteNonQuery(); ;
        }


        public static List<SensorData> GetSensorDataAllList()
        {
            DataCommand dataCommand = DataCommandManager.CreateCustomeCommand("SensorData_AllList", dataGiud);
            List<SensorData> info = dataCommand.ExecuteList<SensorData>();
            return info;
        }

        public static List<SensorData> GetSensorDataAllDataList()
        {
            DataCommand dataCommand = DataCommandManager.CreateCustomeCommand("SensorData_AllDataList", dataGiud);
            List<SensorData> info = dataCommand.ExecuteList<SensorData>();
            List<SensorData> ninfo = new List<SensorData>();
            foreach (var item in info)
            {
                SensorData data = JsonSerializer.Deserialize<SensorData>(item.DataStr);
                data.FileName = item.FileName;
                data.FileNO = item.FileNO;
                ninfo.Add(data);
            }
            return ninfo;
        }

        public static SensorData GetSensorDataByGUID(string guid)
        {
            DataCommand dataCommand = DataCommandManager.CreateCustomeCommand("SensorData_ByGUID", dataGiud);
            dataCommand.CommandInfo.AddOrSetParameter("@GUID", guid);
            DataResult res = dataCommand.ExecuteEntity<DataResult>();
            SensorData data = JsonSerializer.Deserialize<SensorData>(res.Data);
            string d = GetSensorSJDataListByGUID(data.FileGuid, data.GUID);
            data.Data = JsonSerializer.Deserialize<MatrixXd>(d);
            return data;
        }

        public static SensorData GetSensorCSDataByGUID(string guid)
        {
            DataCommand dataCommand = DataCommandManager.CreateCustomeCommand("SensorData_ByGUID", dataGiud);
            dataCommand.CommandInfo.AddOrSetParameter("@GUID", guid);
            DataResult res = dataCommand.ExecuteEntity<DataResult>();
            SensorData data = JsonSerializer.Deserialize<SensorData>(res.Data);
            string d = GetSensorCSSJDataListByGUID(data.FileGuid, data.GUID);
            data.Data = JsonSerializer.Deserialize<MatrixXd>(d);
            return data;
        }

        public static SensorData GetSensorDataNoDataByGUID(string guid)
        {
            DataCommand dataCommand = DataCommandManager.CreateCustomeCommand("SensorData_ByGUID", dataGiud);
            dataCommand.CommandInfo.AddOrSetParameter("@GUID", guid);
            DataResult res = dataCommand.ExecuteEntity<DataResult>();
            if (res == null)
            {
                return null;
            }
            SensorData data = JsonSerializer.Deserialize<SensorData>(res.Data);
            return data;
        }

        public static void UpdateSeeting(string code,string value)
        {
            DataCommand dataCommand = DataCommandManager.CreateCommand("Seeting_Update");
            dataCommand.CommandInfo.AddOrSetParameter("@Value", value);
            dataCommand.CommandInfo.AddOrSetParameter("@Code", code);
            dataCommand.ExecuteNonQuery();
        }
        public static Seeting GetSeetingByCode(string code)
        {
            DataCommand dataCommand = DataCommandManager.CreateCommand("Seeting_Select");
            dataCommand.CommandInfo.AddOrSetParameter("@Code", code);
            Seeting res = dataCommand.ExecuteEntity<Seeting>();
            return res;
        }
        public static List<Seeting> GetSeetingAll()
        {
            DataCommand dataCommand = DataCommandManager.CreateCommand("Seeting_SelectAll");
            List<Seeting> res = dataCommand.ExecuteList<Seeting>();
            return res;
        }
    }
}
