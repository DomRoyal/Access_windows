using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media;
using System.Windows;
using System.IO;
using System.Xml.Xsl;
using System.Text.RegularExpressions;
using System.Windows.Controls;
using System.Reflection;
using Newtonsoft.Json;
using SX.Data;
using System.Security.Cryptography;
using System.Collections.ObjectModel;
using Microsoft.Win32;
using System.Configuration;
using win_app.Windows;
using System.Threading;
using System.Timers;
using System.Windows.Threading;
using Newtonsoft.Json.Linq;
using System.Security.Policy;
using MathNet.Numerics.IntegralTransforms;
using System.Numerics;
using MathNet.Numerics;
using MathNet.Numerics.LinearAlgebra;
using System.Windows.Media.Media3D;
using System.Windows.Markup;
using System.Xml.Linq;
using win_app.Model;
using static win_app.DataCommon;
using System.Data;
using LiveCharts.Wpf;
using MathNet.Numerics.LinearAlgebra.Double;
using MathNet.Numerics.LinearAlgebra.Factorization;
using OxyPlot;
using static win_app.Windows.CreateStep1;
using System.Data.Common;

namespace win_app
{
    public static class Common
    {
        public static T FindChild<T>(DependencyObject obj, string name) where T : FrameworkElement
        {
            for (int i = 0; i < VisualTreeHelper.GetChildrenCount(obj); i++)
            {
                DependencyObject child = VisualTreeHelper.GetChild(obj, i);
                if (child != null && child is T && (child as T).Name.Equals(name))
                    return (T)child;
                else
                {
                    T childOfChild = FindChild<T>(child, name);
                    if (childOfChild != null)
                        return childOfChild;
                }
            }
            return null;
        }
        public static List<T> FindChildList<T>(DependencyObject obj, string name) where T : FrameworkElement
        {
            List<T> list = new List<T>();
            for (int i = 0; i < VisualTreeHelper.GetChildrenCount(obj); i++)
            {
                DependencyObject child = VisualTreeHelper.GetChild(obj, i);
                if (child != null && child is T && (child as T).Name.Equals(name))
                {
                    list.Add((T)child);
                }
                else
                {
                    List<T> childOfChild = FindChildList<T>(child, name);
                    if (childOfChild != null && childOfChild.Count > 0)
                    {
                        list.AddRange(childOfChild);
                    }
                }
            }
            return list;
        }

        //public static void ReleaseChartsMemory(DependencyObject obj, string tag) 
        //{
        //    for (int i = 0; i < VisualTreeHelper.GetChildrenCount(obj); i++)
        //    {
        //        DependencyObject child = VisualTreeHelper.GetChild(obj, i);
        //        if (child != null && child is CartesianChart && (child as CartesianChart).Tag.Equals(tag))
        //        {
        //            (CartesianChart)child.Series.Clear();
        //        }
        //        else
        //        {
        //            T childOfChild = FindChildByTag<T>(child, tag);
        //            if (childOfChild != null)
        //                return childOfChild;
        //        }
        //    }
        //}


        public static T FindChildByTag<T>(DependencyObject obj, string tag) where T : FrameworkElement
        {
            for (int i = 0; i < VisualTreeHelper.GetChildrenCount(obj); i++)
            {
                DependencyObject child = VisualTreeHelper.GetChild(obj, i);
                if (child != null && child is T && (child as T).Tag.Equals(tag))
                    return (T)child;
                else
                {
                    T childOfChild = FindChildByTag<T>(child, tag);
                    if (childOfChild != null)
                        return childOfChild;
                }
            }
            return null;
        }

        public static bool IsNumber(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
            {
                return false;
            }
            return Regex.IsMatch(text, @"^[-+]?[0-9]*\.?[0-9]*$");
        }

        public static bool IsDouble(string str)
        {
            try
            {
                bool isdouble = double.TryParse(str, out double d);
                return isdouble;
            }
            catch (Exception e)
            {
                return false;
            }
        }


        /// <summary> 
        /// 给定文件的路径，读取文件的二进制数据，判断文件的编码类型 
        /// </summary> 
        /// <param name=“FILE_NAME“>文件路径</param> 
        /// <returns>文件的编码类型</returns> 
        public static System.Text.Encoding GetType(string FILE_NAME)
        {
            FileStream fs = new FileStream(FILE_NAME, FileMode.Open, FileAccess.Read);
            Encoding r = GetType(fs);
            fs.Close();
            return r;
        }

        /// <summary> 
        /// 通过给定的文件流，判断文件的编码类型 
        /// </summary> 
        /// <param name=“fs“>文件流</param> 
        /// <returns>文件的编码类型</returns> 
        public static System.Text.Encoding GetType(FileStream fs)
        {
            byte[] Unicode = new byte[] { 0xFF, 0xFE, 0x41 };
            byte[] UnicodeBIG = new byte[] { 0xFE, 0xFF, 0x00 };
            byte[] UTF8 = new byte[] { 0xEF, 0xBB, 0xBF }; //带BOM 
            Encoding reVal = Encoding.Default;

            BinaryReader r = new BinaryReader(fs, System.Text.Encoding.Default);
            int i;
            int.TryParse(fs.Length.ToString(), out i);
            byte[] ss = r.ReadBytes(i);
            if (IsUTF8Bytes(ss) || (ss[0] == 0xEF && ss[1] == 0xBB && ss[2] == 0xBF))
            {
                reVal = Encoding.UTF8;
            }
            else if (ss[0] == 0xFE && ss[1] == 0xFF && ss[2] == 0x00)
            {
                reVal = Encoding.BigEndianUnicode;
            }
            else if (ss[0] == 0xFF && ss[1] == 0xFE && ss[2] == 0x41)
            {
                reVal = Encoding.Unicode;
            }
            r.Close();
            return reVal;

        }

        /// <summary> 
        /// 判断是否是不带 BOM 的 UTF8 格式 
        /// </summary> 
        /// <param name=“data“></param> 
        /// <returns></returns> 
        private static bool IsUTF8Bytes(byte[] data)
        {
            int charByteCounter = 1; //计算当前正分析的字符应还有的字节数 
            byte curByte; //当前分析的字节. 
            for (int i = 0; i < data.Length; i++)
            {
                curByte = data[i];
                if (charByteCounter == 1)
                {
                    if (curByte >= 0x80)
                    {
                        //判断当前 
                        while (((curByte <<= 1) & 0x80) != 0)
                        {
                            charByteCounter++;
                        }
                        //标记位首位若为非0 则至少以2个1开始 如:110XXXXX...........1111110X 
                        if (charByteCounter == 1 || charByteCounter > 6)
                        {
                            return false;
                        }
                    }
                }
                else
                {
                    //若是UTF-8 此时第一位必须为1 
                    if ((curByte & 0xC0) != 0x80)
                    {
                        return false;
                    }
                    charByteCounter--;
                }
            }
            if (charByteCounter > 1)
            {
                throw new Exception("非预期的byte格式");
            }
            return true;
        }


        public static async Task<List<DDYCFile>> LoadDDYCFileInfo(string filePath)
        {
            MatrixXd xd = new MatrixXd();
            try
            {
                Common.ShowLoading();
                List<DDYCFile> res = new List<DDYCFile>();
                await Task.Run(() =>
                {
                    string data = null;
                    Encoding txttype = Common.GetType(filePath);

                    using (StreamReader reader = new StreamReader(filePath, txttype))
                    {
                        data = reader.ReadToEnd();


                        string[] rows = data.Split(new string[] { Environment.NewLine }, StringSplitOptions.None);
                        List<string> nrows = rows.ToList();
                        xd.data = new List<List<double>>();
                        List<DDYCFileString> fileStr = new List<DDYCFileString>();

                        string lName = null;
                        List<string> lRows = new List<string>();
                        foreach (string item in nrows)
                        {
                            if (string.IsNullOrWhiteSpace(item))
                            {
                                continue;
                            }
                            string row = Regex.Replace(item.Trim(), @"\s+", " ");
                            string L1 = row.Split(' ')[0];
                            if (!Common.IsDouble(L1))
                            {
                                if (!string.IsNullOrEmpty(lName))
                                {
                                    fileStr.Add(new DDYCFileString()
                                    {
                                        Name = lName,
                                        RowString = lRows
                                    });
                                    lRows = new List<string>();
                                }
                                lName = L1;
                            }
                            else
                            {
                                lRows.Add(row);

                            }
                        }
                        if (!string.IsNullOrEmpty(lName))
                        {
                            fileStr.Add(new DDYCFileString()
                            {
                                Name = lName,
                                RowString = lRows
                            });
                        }
                        List<DDYCFile> datas = new List<DDYCFile>();
                        foreach (var item in fileStr)
                        {
                            MatrixXd xd = new MatrixXd();
                            xd.data = new List<List<double>>();
                            foreach (var rowstr in item.RowString)
                            {
                                string[] row = rowstr.Split(' ');
                                double[] numrow = Array.ConvertAll(row, double.Parse);
                                List<double> nrow = numrow.ToList();
                                xd.data.Add(nrow);
                            }
                            datas.Add(new DDYCFile()
                            {
                                Name = item.Name,
                                Data = xd
                            });
                        }
                        res = datas;
                    }
                });
                Common.CloseLoading();
                return res;
            }
            catch (IOException e)
            {
                Common.CloseLoading();
                throw new Exception("文件打开失败：" + e.Message + ",文件路径:" + filePath + "," + e.Message);
            }
            catch (Exception ex)
            {
                Common.CloseLoading();
                throw new Exception("文件解析失败：" + ex.Message + ",文件路径:" + filePath + "," + ex.Message);
            }
        }

        public static async Task<List<FileData>> LoadLineFileData(string filePath)
        {
            try
            {
                Common.ShowLoading();
                DataTable dataTable = new DataTable();

                try
                {
                    // 读取文件中的所有行
                    string[] lines = File.ReadAllLines(filePath);

                    if (lines.Length > 0)
                    {
                        // 使用第一行创建 DataTable 的列

                        string title = lines[0];
                        string ntitle = Regex.Replace(title.Trim(), @"\s+", " ");
                        //titleName = ntitle.Split(' ').ToList();
                        string[] headers = ntitle.Split(' ');
                        foreach (string header in headers)
                        {

                            dataTable.Columns.Add(header);
                        }

                        // 从第二行开始读取数据
                        for (int i = 1; i < lines.Length; i++)
                        {
                            string a = lines[i];
                            string b = Regex.Replace(a.Trim(), @"\s+", " ");
                            string[] data = b.Split(' ');

                            // 创建一行并填充数据
                            DataRow row = dataTable.NewRow();
                            for (int j = 0; j < headers.Length; j++)
                            {
                                row[j] = double.Parse(data[j]);
                            }

                            dataTable.Rows.Add(row);
                        }
                    }

                    // 输出 DataTable 的内容
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"发生错误: {ex.Message}");
                }





                List<FileData> lines1 = new List<FileData>();
                await Task.Run(() =>
                {
                    // StringBuilder data = new StringBuilder(); ;
                    using (StreamReader reader = new StreamReader(filePath, Encoding.Default))
                    {

                        string line;
                        while ((line = reader.ReadLine()) != null)
                        {
                            Console.WriteLine(line); // 处理每行数据
                        }
                        string data = reader.ReadToEnd();
                        //var clen = 1024 * 10;
                        // var read = new Char[clen];
                        // var count = reader.Read(read, 0, clen);
                        // while (count > 0)
                        // {
                        //     var str = new string(read, 0, count);
                        //     data.Append(str);
                        //     count = reader.Read(read, 0, clen);
                        // }


                        // string data = File.ReadAllText(filePath, Encoding.UTF8);
                        string a = data.ToString();
                        string[] rows = data.ToString().Split(new string[] { Environment.NewLine }, StringSplitOptions.None);
                        List<string> nrows = rows.ToList();
                        List<string> titleName = new List<string>();
                        if (nrows.Count > 0)
                        {
                            string title = nrows[0];
                            string ntitle = Regex.Replace(title.Trim(), @"\s+", " ");
                            titleName = ntitle.Split(' ').ToList();
                        }
                        for (int i = 1; i < titleName.Count; i++)
                        {
                            FileData fileData = new FileData();
                            fileData.GUID = Guid.NewGuid().ToString();
                            fileData.Name = titleName[i];
                            fileData.Time = new List<string>();
                            fileData.Data = new List<double>();
                            foreach (string item in nrows)
                            {
                                if (!string.IsNullOrWhiteSpace(item))
                                {
                                    string nitem = Regex.Replace(item.Trim(), @"\s+", " ");
                                    string[] row = nitem.Split(' ');
                                    if (row.Length > 0)
                                    {
                                        string L1 = row[0];
                                        if (!Common.IsDouble(L1) && L1.IndexOf(":") < 0)
                                        {
                                            continue;
                                        }
                                        if (L1.IndexOf(":") < 0)
                                        {
                                            fileData.Time.Add(row[0]);
                                        }
                                        else
                                        {
                                            fileData.Time.Add(row[0].Split('.')[0]);
                                        }

                                        fileData.Data.Add(double.Parse(row[i]));
                                    }
                                }
                            }

                            string time1 = fileData.Time[0];
                            if (Common.IsDouble(time1))
                            {
                                string time2 = fileData.Time[1];
                                fileData.CYL = Math.Round(1 / (double.Parse(time2) - double.Parse(time1)), 0);
                                fileData.TimeType = 1;
                            }
                            else
                            {
                                int cyl = 0;
                                foreach (var item in fileData.Time)
                                {
                                    if (item == time1)
                                    {
                                        cyl++;
                                    }
                                }
                                fileData.CYL = cyl;
                                fileData.TimeType = 2;

                            }

                            // lines.Add(fileData);
                        }
                        reader.Close();
                        reader.Dispose();
                    }
                });
                Common.CloseLoading();
                // 读取文件中的所有文本
                //return lines;
                return null;
            }
            catch (IOException e)
            {
                Common.CloseLoading();
                throw new Exception("文件打开失败：" + e.Message + ",文件路径:" + filePath + "," + e.Message);
            }
            catch (Exception ex)
            {
                Common.CloseLoading();
                throw new Exception("文件解析失败：" + ex.Message + ",文件路径:" + filePath + "," + ex.Message);
            }
        }

        public static async Task<MatrixXd> LoadFileInfo(string filePath, double? cyl = null)
        {
            MatrixXd xd = new MatrixXd();
            try
            {
                Common.ShowLoading();
                await Task.Run(() =>
                {

                    string data = null;
                    using (StreamReader reader = new StreamReader(filePath, Encoding.Default))
                    {
                        data = reader.ReadToEnd();

                        string[] rows = data.Split(new string[] { Environment.NewLine }, StringSplitOptions.None);
                        List<string> nrows = rows.ToList();
                        xd.data = new List<List<double>>();
                        int x = 0;
                        foreach (string item in nrows)
                        {
                            if (!string.IsNullOrWhiteSpace(item))
                            {
                                string nitem = Regex.Replace(item.Trim(), @"\s+", " ");
                                string[] row = nitem.Split(' ');
                                if (row.Length > 0)
                                {
                                    string L1 = row[0];
                                    if (!Common.IsDouble(L1) && L1.IndexOf(":") < 0)
                                    {
                                        continue;
                                    }
                                    if (L1.IndexOf(":") >= 0)
                                    {
                                        List<double> nrow = new List<double>();
                                        if (cyl == null)
                                        {
                                            throw new Exception("请输入采样率");
                                        }
                                        if (cyl == 0)
                                        {
                                            throw new Exception("采样率不能为0");
                                        }
                                        nrow.Add((double)(x / cyl));
                                        x++;
                                        for (int i = 0; i < row.Length; i++)
                                        {
                                            if (i > 1)
                                            {
                                                nrow.Add(double.Parse(row[i]));
                                            }

                                        }
                                        //row = row.Where((x, i) => i>1).ToArray();

                                        // double[] numrow = Array.ConvertAll(row, double.Parse);
                                        //   List<double> nrow = numrow.ToList();
                                        xd.data.Add(nrow);
                                    }
                                    else
                                    {
                                        double[] numrow = Array.ConvertAll(row, double.Parse);
                                        List<double> nrow = numrow.ToList();
                                        xd.data.Add(nrow);
                                    }

                                }
                            }
                        }
                    }
                });
                // 读取文件中的所有文本
            }
            catch (IOException e)
            {
                Common.CloseLoading();
                throw new Exception("文件打开失败：" + e.Message + ",文件路径:" + filePath + "," + e.Message);
            }
            catch (Exception ex)
            {
                Common.CloseLoading();
                throw new Exception("文件解析失败：" + ex.Message + ",文件路径:" + filePath + "," + ex.Message);
            }
            Common.CloseLoading();
            return xd;
        }

        public static VectorXd LoadFileInfoToVectorXd(string filePath)
        {
            VectorXd xd = new VectorXd();
            try
            {
                // 读取文件中的所有文本
                string data = null;
                using (StreamReader reader = new StreamReader(filePath, Encoding.Default))
                {
                    data = reader.ReadToEnd();

                    string[] rows = data.Split(new string[] { Environment.NewLine }, StringSplitOptions.None);
                    List<string> nrows = rows.ToList();
                    xd.data = new List<double>();
                    foreach (string item in nrows)
                    {
                        if (!string.IsNullOrWhiteSpace(item))
                        {
                            string nitem = Regex.Replace(item.Trim(), @"\s+", " ");
                            string[] row = nitem.Split(' ');
                            double[] numrow = Array.ConvertAll(row, double.Parse);
                            List<double> nrow = numrow.ToList();
                            for (int i = 0; i < nrow.Count; i++)
                            {
                                xd.data.Add(nrow[i]);
                            }
                        }
                    }
                }
            }
            catch (IOException e)
            {
                throw new Exception("文件打开失败：" + e.Message + ",文件路径:" + filePath);
            }
            catch (Exception ex)
            {
                throw new Exception("文件解析失败：" + ex.Message + ",文件路径:" + filePath);
            }
            return xd;
        }


        public static string GetRadioButtonValue(DependencyObject parent, string groupName)
        {
            for (int i = 0; i < VisualTreeHelper.GetChildrenCount(parent); i++)
            {
                var child = VisualTreeHelper.GetChild(parent, i);
                if (child is RadioButton radioButton && radioButton.GroupName == groupName && radioButton.IsChecked == true)
                {
                    return radioButton.Tag?.ToString();
                }

            }
            return null;
        }

        public static void SetRadioButtonValue(DependencyObject parent, string groupName, string value)
        {
            if (!string.IsNullOrEmpty(value))
            {
                for (int i = 0; i < VisualTreeHelper.GetChildrenCount(parent); i++)
                {
                    var child = VisualTreeHelper.GetChild(parent, i);
                    if (child is RadioButton radioButton && radioButton.GroupName == groupName && radioButton.Tag?.ToString() == value)
                    {
                        radioButton.IsChecked = true;
                    }

                }
            }
            else
            {
                for (int i = 0; i < VisualTreeHelper.GetChildrenCount(parent); i++)
                {
                    var child = VisualTreeHelper.GetChild(parent, i);
                    if (child is RadioButton radioButton && radioButton.GroupName == groupName)
                    {
                        radioButton.IsChecked = false;
                    }

                }
            }
           

        }

        public static T DeepCopy<T>(T obj)
        {
            var settings = new JsonSerializerSettings
            {
                ReferenceLoopHandling = ReferenceLoopHandling.Ignore
            };
            string serialized = JsonConvert.SerializeObject(obj, settings);

            // 将字符串反序列化为新对象
            T newObj = JsonConvert.DeserializeObject<T>(serialized);

            return newObj;
        }


        public static string CalculateMD5Hash(string input)
        {
            using (MD5 md5 = MD5.Create())
            {
                byte[] inputBytes = Encoding.UTF8.GetBytes(input);
                byte[] hashBytes = md5.ComputeHash(inputBytes);

                StringBuilder sb = new StringBuilder();
                for (int i = 0; i < hashBytes.Length; i++)
                {
                    sb.Append(hashBytes[i].ToString("x2"));
                }

                return sb.ToString();
            }
        }


        public static Project GetProjectByID(int id)
        {
            DataCommand dataCommand = DataCommandManager.CreateCommand("ProjectInfo_GetByID");
            dataCommand.CommandInfo.AddOrSetParameter("@ID", id);
            Project res = dataCommand.ExecuteEntity<Project>();
            return res;
        }

        public static void DelProjectByID(int id)
        {
            DataCommand dataCommand = DataCommandManager.CreateCommand("ProjectInfo_DelByID");
            dataCommand.CommandInfo.AddOrSetParameter("@ID", id);
            dataCommand.ExecuteNonQuery();
        }

        public static T CopyData<T>(T data)
        {
            return JsonConvert.DeserializeObject<T>(JsonConvert.SerializeObject(data));
        }

        public static OpenFileDialog SelectFile()
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();

            // openFileDialog.InitialDirectory = "c:\\";  // 初始目录
            openFileDialog.Filter = "All files (*.txt)|*.txt|All files (*.dat)|*.dat";  // 文件过滤器

            openFileDialog.FilterIndex = 1;  // 默认过滤器索引
            openFileDialog.RestoreDirectory = true;  // 记住上次打开的目录
            return openFileDialog;
        }

        public static MatrixXd ListToMatrixXd(List<double> data)
        {
            MatrixXd matrixXd = new MatrixXd();
            matrixXd.data = new List<List<double>>();
            for (int i = 0; i < data.Count; i++)
            {
                List<double> row = new List<double>();
                for (int j = 0; j < data.Count; j++)
                {
                    if (i == j)
                    {
                        row.Add(data[i]);
                    }
                    else
                    {
                        row.Add(0);
                    }

                }
                matrixXd.data.Add(row);
            }
            return matrixXd;
        }


        public static string GetConfigValue(string name)
        {
            return ConfigurationManager.AppSettings[name];
        }

        public static void SaveConfigValue(string name, string value)
        {
            Configuration config = ConfigurationManager.OpenExeConfiguration(ConfigurationUserLevel.None);
            config.AppSettings.Settings[name].Value = value;
            config.Save(ConfigurationSaveMode.Modified);
            ConfigurationManager.RefreshSection("appSettings");
        }

        public static class WindowHelper
        {
            public static List<System.Windows.Window> GetOpenWindows()
            {
                List<System.Windows.Window> openWindows = new List<System.Windows.Window>();

                // 获取应用程序的主窗口
                System.Windows.Window mainWindow = Application.Current.MainWindow;
                if (mainWindow != null)
                {
                    openWindows.Add(mainWindow);

                    // 遍历主窗口的子元素，查找所有的弹窗
                    GetChildWindows(mainWindow, openWindows);
                }

                return openWindows;
            }

            private static void GetChildWindows(DependencyObject parent, List<System.Windows.Window> openWindows)
            {
                int childCount = VisualTreeHelper.GetChildrenCount(parent);
                for (int i = 0; i < childCount; i++)
                {
                    DependencyObject child = VisualTreeHelper.GetChild(parent, i);

                    if (child is System.Windows.Window childWindow)
                    {
                        openWindows.Add(childWindow);
                    }

                    GetChildWindows(child, openWindows);
                }
            }
        }



        public static void ShowLoading(double timeout = 36000000)
        {
            List<System.Windows.Window> openWindows = Application.Current.Windows.OfType<System.Windows.Window>().ToList();

            bool isshow = false;
            System.Windows.Window win = null;
            foreach (System.Windows.Window window in openWindows)
            {
                if (window.Title == "Loading")
                {
                    isshow = true;
                }
                if (window.Title != "Loading" && window.Title != "main")
                {
                    win = window;
                }
            }
            if (!isshow)
            {
                Loading loading = new Loading();
                if (win != null)
                {
                    try
                    {
                        loading.Owner = win;
                    }
                    catch (Exception ex)
                    {
                        loading.Owner = MainW.ManWindow;
                    }
                }
                else
                {
                    loading.Owner = MainW.ManWindow;
                }

                loading.Show();
            }
            if (timeout > 0)
            {
                DispatcherTimer _timer = new DispatcherTimer();
                _timer.Tick += (s, e) =>
                {
                    CloseLoading();
                    _timer.Stop();
                };
                _timer.Interval = TimeSpan.FromMilliseconds(timeout);
                _timer.Start();
            }
        }

        public static void CloseLoading()
        {


            List<System.Windows.Window> openWindows = Application.Current.Windows.OfType<System.Windows.Window>().ToList();
            Loading loading = null;
            foreach (System.Windows.Window window in openWindows)
            {
                if (window.Title == "Loading")
                {
                    loading = (Loading)window;
                }
            }

            if (loading != null)
            {
                loading.Close();
            }


        }


        public static List<Project> LoadFileList()
        {
           
            List<Project> projects =DataCommon.GetFile();
            return projects;
        }

        public static List<Project> LoadProjectList(string path)
        {
            string directoryPath = path; // 替换为你的目录路径
            List<Project> projects = new List<Project>();
            if (Directory.Exists(directoryPath))
            {
                string[] files = Directory.GetFiles(directoryPath);

                foreach (string file in files)
                {
                    string name = Path.GetFileName(file);
                    if (name.Split('.').Length!=2||name.Split('.')[1] != "rafp")
                    {
                        continue;
                    }
                    Project project = new Project();
                    project.Name = Path.GetFileName(file);
                    project.DataPath = Path.GetFullPath(file);
                    project.GUID = Guid.NewGuid().ToString();
                    DateTime lastWriteTime = File.GetLastWriteTime(file);
                    DateTime creationTime = File.GetCreationTime(file);
                    project.CreateTime = creationTime.ToString("yyyy-MM-dd HH:mm:ss");
                    project.EditTime = lastWriteTime.ToString("yyyy-MM-dd HH:mm:ss");
                    projects.Add(project);
                }
            }
            else
            {
                //throw new Exception("创建文件失败，请检查地址是否正确");
            }
            return projects;
        }


        public  static List<TreeViewItem> LoadSensorDataTreeView(string guid=null)
        {
            List<TreeViewItem> tree = new List<TreeViewItem>();
            List<SensorData> filenames = new List<SensorData>();
            List<SensorData> datas = new List<SensorData>();

            List<FileInfo> files = DataCommon.GetFileInfoList();
            List<FileModel> model = new List<FileModel>();
            foreach (var item in files)
            {

                string head = "";
                if (ProjectInfo.Project.SYLX == "高速风洞试验")
                {
                    head = item.Velocity.ToString() + "pa";
                }
                else
                {
                    head = item.Velocity.ToString() + "m/s";
                }
                TreeViewItem hitem = new TreeViewItem { Header = "(" + head + ")"+item.Name + "_" + item.NO };
                hitem.IsExpanded = true;

                List<SensorData> d = DataCommon.GetSensorDataNoDataList(item.GUID);
                foreach (var line in d)
                {
                    TreeViewItem citem = new TreeViewItem();
                    citem.Header ="    "+line.Name +(string.IsNullOrEmpty(line.ProcessingMethodStr)?"":"("+line.ProcessingMethodStr+")") +  (line.ZN != null ? "（模态数" + line.ZN.size + "）" : "");
                    citem.Tag = line.GUID;
                    if (!string.IsNullOrEmpty(guid)&&line.GUID==guid)
                    {
                        citem.IsSelected = true;
                    }
                  
                    hitem.Items.Add(citem);
                }
                tree.Add(hitem);

            }

            return tree;
        }
        public static List<TreeViewItem> LoadSensorDataNoMTTreeView()
        {
            List<TreeViewItem> tree = new List<TreeViewItem>();
            List<SensorData> filenames = new List<SensorData>();
            List<SensorData> datas = new List<SensorData>();

            List<FileInfo> files = DataCommon.GetFileInfoList();
            List<FileModel> model = new List<FileModel>();
            foreach (var item in files)
            {
                string head = "";
                if (ProjectInfo.Project.SYLX == "高速风洞试验")
                {
                    head = item.Velocity.ToString() + "pa";
                }
                else
                {
                    head = item.Velocity.ToString() + "m/s";
                }

                TreeViewItem hitem = new TreeViewItem { Header = "(" + head + ")"+item.Name + "_" + item.NO };
                hitem.IsExpanded = true;

                List<SensorData> d = DataCommon.GetSensorDataNoDataList(item.GUID);
                foreach (var line in d)
                {
                    TreeViewItem citem = new TreeViewItem();
                    citem.Header = "    " + line.Name ;
                    citem.Tag = line.GUID;
                    hitem.Items.Add(citem);
                }
                tree.Add(hitem);

            }
            return tree;
        }

        public  static List<TreeViewItem> LoadSensorDataMTTreeView()
        {
            List<TreeViewItem> tree = new List<TreeViewItem>();
            List<SensorData> filenames = new List<SensorData>();
            List<SensorData> datas = new List<SensorData>();

            List<FileInfo> files = DataCommon.GetFileInfoList();
            List<FileModel> model = new List<FileModel>();
            foreach (var item in files)
            {
                string head = "";
                if (ProjectInfo.Project.SYLX == "高速风洞试验")
                {
                    head = item.Velocity.ToString() + "pa";
                }
                else
                {
                    head = item.Velocity.ToString() + "m/s";
                }

                TreeViewItem hitem = new TreeViewItem { Header = "(" + head + ")"+item.Name + "_" + item.NO ,Tag=item.GUID};
                hitem.IsExpanded = true;

                List<SensorData> d = DataCommon.GetSensorDataNoDataList(item.GUID);
                foreach (var line in d)
                {
                    if (line.ZN != null && line.ZN.size > 0)
                    {
                        TreeViewItem citem = new TreeViewItem();
                        citem.Header = "    " + line.Name + (line.ZN != null ? "（模态数" + line.ZN.size + "）" : "");
                        citem.Tag = line.GUID;
                        hitem.Items.Add(citem);
                    }
                }
                tree.Add(hitem);
            }

            return tree;
        }

        public static List<TreeViewItem> LoadSFileInfoTreeView()
        {
            List<TreeViewItem> tree = new List<TreeViewItem>();
            List<FileInfo> datas = DataCommon.GetFileInfoList();
            List<SensorData> filenames = new List<SensorData>();
            foreach (var item in datas)
            {
                TreeViewItem hitem = new TreeViewItem { Header = item.Name + "_" + item.NO + "(" + item.Velocity + ")", Tag = item.GUID };
                tree.Add(hitem);
            }
            return tree;
        }


        public static async Task<FFTResult> FFT(MatrixXd data, double cyl)
        {

            FFTResult res = new FFTResult();
            await Task.Run(() =>
             {
                 res.X = new VectorXd();
                 res.Y = new MatrixXd();
                 res.Y.data = new List<List<double>>();
                 res.PYData = new MatrixXcd();
                 res.PYData.data = new List<List<Plural>>();

                 int ycount = 0;

                 for (int i = 0; i < data.cols; i++)
                 {

                     double[] realData = MatrixXd.GetColList(data, i).ToArray();

                     // 转换为复数数组
                     Complex[] complexData = realData.Select(x => new Complex(x, 0)).ToArray();

                     // 执行傅里叶变换
                     //  Complex[] transformedComplexData = 
                     Fourier.Forward(complexData);
                     List<Complex> complexList = complexData.ToList();
                     List<Plural> pldata = complexList.Select(m1 => new Plural
                     {
                         real = m1.Real,
                         imag = m1.Imaginary
                     }).ToList();

                     // 将结果转换回实数序列
                     List<double> yvalue = complexData.Select(x => Math.Sqrt((x.Real * x.Real) + (x.Imaginary * x.Imaginary))).ToList();
                     ycount = yvalue.Count / 2;
                     List<double> ny = yvalue.GetRange(0, ycount);
                     res.Y.data.Add(ny);
                      res.PYData.data.Add(pldata.GetRange(0, ycount));
                 }
                 List<double> xdata = new List<double>();
                 for (int i = 0; i < ycount; i++)
                 {
                     double t = ((cyl / 2) / ycount) * i;
                     xdata.Add(t);
                 }
                 res.X.data = xdata;

                 res.Y = MatrixXd.RowsColsSwap(res.Y);
                 res.PYData = MatrixXcd.RowsColsSwap(res.PYData);

             });
            return res;
        }



        public static List<double> IFFT(List<Plural> data)
        {

            Complex[] spectrum = data.Select(m1 => new Complex(m1.real, m1.imag)).ToArray();

            //double[] timeDomainSignal = InverseFourierTransform(spectrum);
            //return timeDomainSignal.ToList();

            //进行傅里叶逆变换
            Fourier.Inverse(spectrum, FourierOptions.NoScaling);

            // 获取逆变换后的时域信号
            List<double> timeDomainSignal = new List<double>();
            for (int i = 0; i < spectrum.Length; i++)
            {
                timeDomainSignal.Add(spectrum[i].Real);
            }
            return timeDomainSignal;
        }
        private static double[] InverseFourierTransform(Complex[] fourierTransform)
        {
            int N = fourierTransform.Length;
            double[] inverseFourierTransform = new double[N];

            for (int n = 0; n < N; n++)
            {
                for (int k = 0; k < N; k++)
                {
                    double angle = 2 * Math.PI * k * n / N;
                    inverseFourierTransform[n] += fourierTransform[k].Real * Math.Cos(angle) - fourierTransform[k].Imaginary * Math.Sin(angle);
                }
            }

            return inverseFourierTransform;
        }


        public static MatrixXd MergeSensorData(List<SensorData> sdata)
        {
            MatrixXd data = new MatrixXd();
            data.data = new List<List<double>>();
            if (sdata != null && sdata.Count > 0)
            {
                data.data.Add(MatrixXd.GetColList(sdata[0].Data, 0));
                foreach (var item in sdata)
                {
                    data.data.Add(MatrixXd.GetColList(item.Data, 1));
                }
                MatrixXd ndata = MatrixXd.RowsColsSwap(data);
                return ndata;
            }
            else
            {
                return data;
            }
        }


        public static void OpenProjectFile(string filePath)
        {

            Project p = null;
            try
            {

                ConnectionStringInfo connectionStringInfo = new ConnectionStringInfo();
                string guid = Guid.NewGuid().ToString();
                string constr = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + filePath;
                connectionStringInfo.Name = guid;
                connectionStringInfo.ConnectionString = constr;
                connectionStringInfo.DBType = DBType.Ole;
                DataCommandManager.RegisterConnectionStringInfo(connectionStringInfo);

                string sql = " select Data from projectinfo; ";
                DataCommand dataCommand = DataCommandManager.CreateCustomeCommand(guid, sql, CommandType.Text);
                DataResult res = dataCommand.ExecuteEntity<DataResult>();
                p = JsonConvert.DeserializeObject<Project>(res.Data);
                p.DataPath = filePath;
            }
            catch (Exception ex)
            {
                throw new Exception("打开失败，文件不是正确的项目文件或已损坏");
            }
            if (!string.IsNullOrEmpty(p.Password))
            {
                PasswordVerification password = new PasswordVerification();
                password.ShowDialog();
                if (string.IsNullOrEmpty(password.Password))
                {
                    return;
                }
                if (password.Password != p.Password)
                {
                    throw new Exception("密码错误!");
                }
            }
            if (p == null)
            {
                throw new Exception("打开失败，没有找到文件中项目信息!");
            }
            ProjectInfo.Clear();

            DispatcherTimer _timer = new DispatcherTimer();
            _timer.Tick += (s, e) =>
            {
                bool conditionMet = false;
                while (!conditionMet)
                {
                    // 执行需要等待的操作

                    // 检查条件是否满足
                    if (MainW.ManWindow.frame1.Content == null && MainW.ManWindow.frame2.Content == null && MainW.ManWindow.frame3.Content == null && MainW.ManWindow.frame4.Content == null)
                    {
                        conditionMet = true;
                    }
                    else
                    {
                        System.Threading.Thread.Sleep(100);
                    }
                }

                ProjectInfo.Project = p;
                DataCommon.InitData();
                if (ProjectInfo.Project.Step == 1)
                {
                    MainW.ManWindow.setBtnSelect("step1btn");
                }
                if (ProjectInfo.Project.Step == 2)
                {
                    MainW.ManWindow.setBtnSelect("step2btn");
                }
                if (ProjectInfo.Project.Step == 3)
                {
                    MainW.ManWindow.setBtnSelect("step3btn");
                }
                if (ProjectInfo.Project.Step == 4)
                {
                    MainW.ManWindow.setBtnSelect("step4btn");
                }
                _timer.Stop();
            };
            _timer.Interval = TimeSpan.FromMilliseconds(100);
            _timer.Start();
        }

        public static Matrix<double> GetMatrixLeftCols(Matrix<double> data, int n)
        {
            var subMatrix = new DenseMatrix(data.RowCount, n);

            // 复制前n列到新矩阵
            for (int col = 0; col < n; col++)
            {
                for (int row = 0; row < data.RowCount; row++)
                {
                    subMatrix[row, col] = data[row, col];
                }
            }
            return subMatrix;
        }
        public static Matrix<double> GetMatrixTopRows(Matrix<double> data, int n)
        {
            var subMatrix = new DenseMatrix(n, data.ColumnCount);

            // 复制前n列到新矩阵
            for (int row = 0; row < n; row++)
            {
                for (int col = 0; col < data.ColumnCount; col++)
                {
                    subMatrix[row, col] = data[row, col];
                }
            }
            return subMatrix;
        }

        public static Matrix<double> GetMatrixBittomRows(Matrix<double> data, int n)
        {
            var subMatrix = new DenseMatrix(n, data.ColumnCount);

            // 复制前n列到新矩阵
            for (int row = data.RowCount - n; row < n; row++)
            {
                for (int col = 0; col < data.ColumnCount; col++)
                {
                    subMatrix[row, col] = data[row, col];
                }
            }
            return subMatrix;
        }

        public static double PerpendicularDistance(DataPoint point, DataPoint lineStart, DataPoint lineEnd)
        {
            double dx = lineEnd.X - lineStart.X;
            double dy = lineEnd.Y - lineStart.Y;

            double numerator = Math.Abs(dx * (lineStart.Y - point.Y) - dy * (lineStart.X - point.X));
            double denominator = Math.Sqrt(dx * dx + dy * dy);

            return numerator / denominator;
        }
        public static List<DataPoint> DouglasPeucker(List<DataPoint> points, double? tolerance = null)
        {
            if (tolerance == null)
            {
                if (points.Count > 100000)
                {
                    if(points.Count < 500000)
                    {
                        tolerance = 0.3;
                    }
                    else if (points.Count < 1000000)
                    {
                        tolerance = 0.5;
                    }else if (points.Count < 3000000)
                    {
                        tolerance = 1;
                    }
                    else if (points.Count < 5000000)
                    {
                        tolerance = 1.5;
                    }
                    else
                    {
                        tolerance =2;
                    }
                  
                }
                else
                {
                    tolerance = 0;
                }
            }

            if (points.Count < 3)
             return points;

            int first = 0;
            int last = points.Count - 1;

            double maxDistance = 0;
            int maxIndex = 0;

            for (int i = 1; i < last; i++)
            {
                double distance = PerpendicularDistance(points[i], points[first], points[last]);
                if (distance > maxDistance)
                {
                    maxDistance = distance;
                    maxIndex = i;
                }
            }

            if (maxDistance > tolerance)
            {
                var left = DouglasPeucker(points.GetRange(first, maxIndex - first + 1), tolerance);
                var right = DouglasPeucker(points.GetRange(maxIndex, last - maxIndex), tolerance);

                return left.Concat(right).ToList();
            }
            else
            {
                return new List<DataPoint> { points[first], points[last] };
            }
        }


        public static string JsonSerializer<T>(T obj)
        {
            var byt = Utf8Json.JsonSerializer.Serialize(obj);

            return System.Text.Encoding.UTF8.GetString(byt);

        }

        public static T DeserializeObject<T>(string json)
        {
            return Utf8Json.JsonSerializer.Deserialize<T>(json);
        }

    }
}
