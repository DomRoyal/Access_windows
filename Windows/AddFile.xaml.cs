using Microsoft.Win32;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using SX.Data;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using static win_app.Windows.AddFile;
using System.Text;
using static System.Windows.Forms.LinkLabel;
using System.Windows.Forms.DataVisualization.Charting;
using System.Data;
using static System.Net.Mime.MediaTypeNames;
using System.Threading;

namespace win_app.Windows
{
    /// <summary>
    /// AddFile.xaml 的交互逻辑
    /// </summary>
    public partial class AddFile : Window
    {

        public List<SplitFileModel> SplitList { get; set; }
        public bool IsSure { get; set; }
        public FileInfo info { get; set; }

        public List<FileData> Files { get; set; }

        public bool IsEdit { get; set; }


        public class DataList
        {
            public List<FileData> Data { get; set; }

            public string Name { get; set; }

            public string path { get; set; }

            public string TimeType { get; set; }
        }
        public class ProgressInfo
        {
            public int Current { get; set; }
            public int Maximum { get; set; }
        }
        public List<DataList> DataLists { get; set; }
        public AddFile(string guid = null)
        {
            InitializeComponent();
            InitUnit();
            if (!string.IsNullOrEmpty(guid))
            {
                IsEdit = true;
                info = DataCommon.GetFileInfoByGUID(guid);
                this.txtPath.Text = info.Name;
                this.open_btn.IsEnabled = false;
            }
            else
            {
                IsEdit = false;
                info = new FileInfo();
                InitPageData();
            }
            Files = new List<FileData>();
            SplitList = new List<SplitFileModel>();
            DataLists = new List<DataList>();
            IsSure = false;
            InitPageData();
            this.DataContext = this.info;

            this.vdsfd.Visibility = Visibility.Collapsed;
            this.vgsfd.Visibility = Visibility.Collapsed;
            this.vfxsy.Visibility = Visibility.Collapsed;
            if (ProjectInfo.Project.SYLX == "高速风洞试验")
            {
                this.vgsfd.Visibility = Visibility.Visible;
                this.vzks.Visibility = Visibility.Collapsed;
            }
            else if (ProjectInfo.Project.SYLX == "低速风洞试验")
            {
                this.vdsfd.Visibility = Visibility.Visible;
            }
            else if (ProjectInfo.Project.SYLX == "飞行试验")
            {
                this.vfxsy.Visibility = Visibility.Visible;
            }
        }
        private async Task<double[]> GetCYL(string filePath)
        {
            try
            {
                double sbcyl = 0;
                string type = null;
                Common.ShowLoading();
                await Task.Run(() =>
                {
                    using (StreamReader reader = new StreamReader(filePath, Encoding.Default))
                    {
                        string line;
                        int i = 0;
                        double? time1 = null;
                        double? time2 = null;


                        string t2T = null;
                        int t2Tn = 0;
                        while ((line = reader.ReadLine()) != null)
                        {
                            string newline = Regex.Replace(line.Trim(), @"\s+", " ");
                            string[] row = newline.Split(' ');
                            if (row.Length == 0)
                            {
                                throw new Exception("文件格式错误");
                            }

                            if (!Common.IsDouble(row[0]) && row[0].IndexOf(":") < 0 && i == 0)
                            {
                                i++;
                                continue;
                            }
                            else
                            {
                                if (Common.IsDouble(row[0]))
                                {
                                    type = "1";
                                }
                                else if (row[0].IndexOf(":") > 0)
                                {
                                    type = "2";
                                }

                            }
                            if (string.IsNullOrEmpty(type))
                            {
                                throw new Exception("文件格式错误");
                            }
                            if (type == "1")
                            {
                                if (time1 == null)
                                {
                                    time1 = double.Parse(row[0]);
                                }
                                else if (time2 == null)
                                {
                                    time2 = double.Parse(row[0]);
                                }
                                if (time1 == time2)
                                {
                                    type = "2";
                                }
                                if (time1 != null && time2 != null && time1 != time2)
                                {
                                    double cyl = (1 / (time2 - time1)).GetValueOrDefault();
                                    sbcyl = cyl;
                                    break;
                                }
                            }
                            if (type == "2")
                            {
                                if (string.IsNullOrEmpty(t2T))
                                {
                                    t2T = row[0].Split('.')[0];
                                    t2Tn++;
                                }
                                else if (row[0].Split('.')[0] == t2T)
                                {
                                    t2Tn++;
                                }
                                else
                                {
                                    double cyl = t2Tn;
                                    if (cyl > sbcyl)
                                    {
                                        sbcyl = cyl;
                                        t2T = row[0].Split('.')[0];
                                        t2Tn = 1;
                                    }
                                    else
                                    {
                                        break;
                                    }

                                }
                            }
                            i++;
                        }
                    }
                });
                Common.CloseLoading();
                sbcyl = Math.Round(sbcyl, 0);
                return [sbcyl, double.Parse(type)];
            }
            catch (Exception ex)
            {
                Common.CloseLoading();
                throw new Exception(ex.Message);
            }

        }

        private async void SelectFile(object sender, MouseButtonEventArgs e)
        {
            if (e.LeftButton == MouseButtonState.Pressed)
            {
                OpenFileDialog openFileDialog = new OpenFileDialog();

                // openFileDialog.InitialDirectory = "c:\\";  // 初始目录
                openFileDialog.Filter = "所有文件|*.*|dat文件(*.dat)|*.dat|文本文件(*.txt)|*.txt";  // 文件过滤器

                openFileDialog.FilterIndex = 1;  // 默认过滤器索引
                openFileDialog.RestoreDirectory = true;  // 记住上次打开的目录

                openFileDialog.Multiselect = true;
                if (openFileDialog.ShowDialog() == true)
                {
                    info.SampleRate = 0;
                    DataLists = new List<DataList>();
                    this.txtPath.Text = "";

                    List<FileData> files = new List<FileData>();
                    List<string> fileName = new List<string>();
                    for (int i = 0; i < openFileDialog.FileNames.Length; i++)
                    {
                        //files.Add(new FileData()
                        //{
                        //    FilePath = openFileDialog.FileNames[i],
                        //    FileName = openFileDialog.SafeFileNames[i]
                        //});
                        double[] res = await GetCYL(openFileDialog.FileNames[i]);
                        info.SampleRate = res[0];



                        DataLists.Add(new DataList()
                        {
                            path = openFileDialog.FileNames[i],
                            Name = openFileDialog.SafeFileNames[i].Replace(".txt", "").Replace(".dat", ""),
                            TimeType = res[1].ToString()
                        });
                        fileName.Add(openFileDialog.SafeFileNames[i].Replace(".txt", "").Replace(".dat", ""));
                        this.txtPath.Text = string.Join(",", fileName);
                    }
                }
            }
        }

        private List<SensorData> LoadFileToDataTable(string filePath, double cyl, string timetype, ref int m, ref int v, ref string msg)
        {

            // DataTable dt = new DataTable();
            List<SensorData> sdata = new List<SensorData>();
            int n = 0;
            try
            {

                int lineCount = File.ReadLines(filePath).Count();
                // string[] lines = File.ReadAllLines(filePath);

                if (lineCount > 0)
                {
                    m = lineCount;
                    // 使用第一行创建 DataTable 的列
                    Encoding txttype = Common.GetType(filePath);
                    using (var reader = new StreamReader(filePath, txttype))
                    {
                        string line;
                      
                        while ((line = reader.ReadLine()) != null)
                        {
                            v = n;
                            string[] headers = [];
                            if (n == 0)
                            {
                                string title = line;
                                string ntitle = Regex.Replace(title.Trim(), @"\s+", " ");
                                //titleName = ntitle.Split(' ').ToList();
                                headers = ntitle.Split(' ');
                                for (int i = 1; i < headers.Count(); i++)
                                {
                                    MatrixXd d = new MatrixXd();
                                    d.data = new List<List<double>>();
                                    sdata.Add(new SensorData()
                                    {
                                        Name = headers[i],
                                        Data = d
                                    });
                                }
                            }
                            if (n > 0)
                            {
                                if (!string.IsNullOrWhiteSpace(line))
                                {
                                    string a = line;
                                    string b = Regex.Replace(a.Trim(), @"\s+", " ");
                                    string[] data = b.Split(' ');
                                    for (int j = 0; j < sdata.Count; j++)
                                    {
                                        if (timetype == "1")
                                        {
                                            List<double> r = new List<double>();
                                            r.Add(double.Parse(data[0]));
                                            r.Add(double.Parse(data[j + 1]));
                                            sdata[j].Data.data.Add(r);
                                            sdata[j].SumY = sdata[j].SumY + double.Parse(data[j + 1]);
                                        }
                                        else
                                        {
                                            List<double> r = new List<double>();
                                            r.Add((n - 1) / cyl);
                                            r.Add(double.Parse(data[j + 1]));
                                            sdata[j].Data.data.Add(r);
                                            sdata[j].SumY = sdata[j].SumY + double.Parse(data[j + 1]);
                                        }
                                    }
                                }
                            }
                            n++;
                        }
                    }
                }
                //for (int i = sdata.Count - 1; i >= 0; i--)
                //{
                //    if (sdata[i].Name == "马赫")
                //    {
                //        sdata.Remove(sdata[i]);
                //    }
                //}
            }
            catch (Exception ex)
            {
                msg ="第"+(n+1)+"行数据读取错误，"+ ex.Message;
            }

            return sdata;
        }

        private void RefreshBar(int m, int v, string name)
        {
            // 更新进度条的值和最大值
            Dispatcher.Invoke(() =>
            {
                if (m > 0)
                {
                    barG.Visibility = Visibility.Visible;
                    progressBar.Value = v;
                    progressBar.Maximum = m;
                    double a = double.Parse(v.ToString()) / double.Parse(m.ToString());
                    double b = Math.Round(a, 3) * 100;
                    barTxt.Content = "正在导入文件" + name + "       (" + b + "%)";
                }
            });
        }


        private async void Button_Sure(object sender, RoutedEventArgs e)
        {

            if (info.SampleRate <= 0)
            {
                MessageBox.Show("请输入识别采样率", "提示");
                return;
            }
            if (info.Velocity == null || info.Velocity <= 0)
            {
                MessageBox.Show("请输入速度", "提示");
                return;
            }
            if (IsEdit)
            {
                ProjectInfo.Project.Step = 1;
                DataCommon.EditProject();
                DataCommon.EditFileInfo(info);
            }
            else
            {
                if (DataLists.Count == 0)
                {
                    MessageBox.Show("请选择文件地址", "提示");
                    return;
                }
                Common.ShowLoading();

                progressBar.Value = 0;

                int m = 0;
                int v = 0;
                bool wc = false;
                string filename = "";
                ThreadStart runing = delegate
                {
                    while (!wc)
                    {
                        RefreshBar(m, v, filename);
                    }
                    Thread.Sleep(1000);
                };
                Thread th_2 = new Thread(runing);
                th_2.Start();
                foreach (var item in DataLists)
                {
                    filename = item.Name;
                    Common.ShowLoading();
                    List<SensorData> sdata = new List<SensorData>();
                    await Task.Run(() =>
                    {
                        try
                        {
                            string msg = null;
                            ThreadStart runing2 = delegate
                            {
                                sdata = LoadFileToDataTable(item.path, info.SampleRate, item.TimeType, ref m, ref v, ref msg);
                                wc = true;
                            };
                            Thread th_1 = new Thread(runing2);
                            th_1.Start();
                            while (!wc)
                            {
                                Thread.Sleep(500);
                                if (!string.IsNullOrEmpty(msg))
                                {
                                    throw new Exception(msg);
                                }
                            }
                            for (int i = 0; i < sdata.Count; i++)
                            {
                                double jz = sdata[i].SumY / sdata[i].Data.rows;
                                for (int j = 0; j < sdata[i].Data.rows; j++)
                                {

                                    sdata[i].Data.data[j][1] = sdata[i].Data.data[j][1] - jz;
                                }
                            }
                        }
                        catch (Exception ex)
                        {
                            throw new Exception(ex.Message);
                        }
                    });
                    FileInfo file = info.DeepCopy();
                    file.Name = item.Name;
                    file.Path = item.path;
                    file.GUID = Guid.NewGuid().ToString();

                    FreChartsFullScreen a = new FreChartsFullScreen(sdata, file);
                    Common.CloseLoading();
                    a.ShowDialog();
                    if (a.IsCommit)
                    {
                        Common.ShowLoading();
                        await Task.Run(() =>
                        {
                            DataCommon.AddFileInfo(file);
                            ProjectInfo.Project.Step = 1;
                            DataCommon.EditProject();
                            foreach (var line in sdata)
                            {
                                line.FileGuid = file.GUID;
                                line.GUID = Guid.NewGuid().ToString();
                                DataCommon.AddSensorData(line);
                            }
                        });
                        Common.CloseLoading();
                    }
                    else
                    {
                        return;
                    }
                }

                Common.CloseLoading();

            }

            IsSure = true;
            this.Close();
        }
        private void Button_Close(object sender, RoutedEventArgs e)
        {
            info = null;
            this.Close();
        }
        private void TextBox_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            e.Handled = !Common.IsDouble(e.Text);
        }

        private void InitUnit()
        {



            this.cobDSFDSD.ItemsSource = CommonUnit.Velocity;
            this.cobGSFDDY.ItemsSource = CommonUnit.Pressure;

            this.cobSDLX.ItemsSource = CommonUnit.VelocityType;
           

            this.cobFXSYSD.ItemsSource = CommonUnit.Velocity;
            this.cobGD.ItemsSource = CommonUnit.Height;
            this.cobMD.ItemsSource = CommonUnit.Density;
            this.cobDY.ItemsSource = CommonUnit.Pressure;
            this.cobMH.ItemsSource = CommonUnit.Mach;

            
        }

        private void InitPageData()
        {

            //info.MachUnit = CommonUnit.Mach[0];

            //this.cobDSFDSD.ItemsSource = CommonUnit.Velocity;
            //this.cobGSFDDY.ItemsSource = CommonUnit.Pressure;
            //this.cobSDLX.ItemsSource = CommonUnit.VelocityType;
            //this.cobFXSYSD.ItemsSource = CommonUnit.Velocity;
            info.FXSYSDLX = CommonUnit.VelocityType[0];
            List<Seeting> seets = DataCommon.GetSeetingAll();
            foreach (Seeting seeting in seets)
            {
                if (seeting.Code == "HeightUnit")
                {
                    info.HeightUnit =  seeting.Value;
                }
                if (seeting.Code == "VelocityUnit")
                {
                    info.VelocityUnit = seeting.Value;
                    info.DSFDSDDW = seeting.Value;
                    info.FXSYSDDW = seeting.Value;
                }
                if (seeting.Code == "PressureUnit")
                {
                    info.PressureUnit =  seeting.Value;
                    info.GSFDDYDW = seeting.Value;
                }
                if (seeting.Code == "DensityUnit")
                {
                    info.DensityUnit = seeting.Value;
                }

            }
        }

        private void Button_Click_CFWJ(object sender, RoutedEventArgs e)
        {
            if (Files == null || Files.Count == 0)
            {
                return;
            }
            if (Files.Count > 1)
            {
                MessageBox.Show("多个文件不支持拆分");
                return;
            }
            if (IsEdit)
            {
                MessageBox.Show("修改文件不支持拆分");
                return;
            }
            SplitFile a = new SplitFile(SplitList);
            a.ShowDialog();
            if (a.IsSure)
            {
                SplitList = a.DataList;
            }
        }


        private async void txt_LostFocus(object sender, RoutedEventArgs e)
        {
            if (info.Height.HasValue)
            {
                info.Density = await IFlutter.IhighttoTandrRho(info.Height.GetValueOrDefault());
            }
            //if (info.Pressure.HasValue && info.Density.HasValue)
            //{
            //    info.Velocity = Math.Sqrt((2 * info.Pressure.Value) / info.Density.Value);
            //}
            //if (info.Mach.HasValue)
            //{
            //    info.Velocity = info.Mach.Value * 340;
            //}
            if (!info.Mach.HasValue && info.Velocity.HasValue)
            {
                info.Mach = info.Velocity.Value / 340;
            }

            //if (info.Density.HasValue && info.Velocity.HasValue && !info.Pressure.HasValue)
            //{
            //    info.Pressure = 0.5 * info.Density.Value * info.Velocity.Value * info.Velocity.Value;
            //}
            //if (info.Pressure.HasValue && info.Velocity.HasValue && !info.Density.HasValue)
            //{
            //    info.Density = (info.Pressure * 2) / (info.Velocity.Value * info.Velocity.Value);
            //}
            //if (info.Pressure.HasValue && info.Density.HasValue && !info.Velocity.HasValue)
            //{
            //    info.Velocity = Math.Sqrt((2 * info.Pressure.Value) / info.Density.Value);
            //}
            //double? c = null;

            //if (info.Height.HasValue)
            //{
            //    c = Math.Sqrt(20.05 * (288 - info.Height.Value * 0.65 / 100));
            //}
            //if (c.HasValue && info.Velocity.HasValue && !info.Mach.HasValue)
            //{
            //    info.Mach = info.Velocity / c.Value;
            //}
            //if (info.Mach.HasValue && c.HasValue && !info.Velocity.HasValue)
            //{
            //    info.Velocity = info.Mach * c.Value;
            //}
            //if (info.Mach.HasValue && info.Velocity.HasValue && !c.HasValue)
            //{
            //    c = info.Velocity.Value / info.Mach.Value;
            //}
            //if (c.HasValue && !info.Height.HasValue)
            //{
            //    info.Height = (288 - (c * c / 20.05)) * 100 / 0.65;
            //}

            //if (info.Density.HasValue && info.Velocity.HasValue && !info.Pressure.HasValue)
            //{
            //    info.Pressure = 0.5 * info.Density.Value * info.Velocity.Value * info.Velocity.Value;
            //}
            //if (info.Pressure.HasValue && info.Velocity.HasValue && !info.Density.HasValue)
            //{
            //    info.Density = (info.Pressure * 2) / (info.Velocity.Value * info.Velocity.Value);
            //}
            //if (info.Pressure.HasValue && info.Density.HasValue && !info.Velocity.HasValue)
            //{
            //    info.Velocity = Math.Sqrt((2 * info.Pressure.Value) / info.Density.Value);
            //}
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            txt_LostFocus(null, null);
        }


        private void txt_TextChanged(object sender, TextChangedEventArgs e)
        {
            TextBox ext = (TextBox)sender;
            string a = ext.Text;
            if (string.IsNullOrEmpty(a))
            {
                ext.Text = null;
            }
        }

        private async void Button_Click_ZX(object sender, RoutedEventArgs e)
        {
            FileDownload a = new FileDownload();
            a.ShowDialog();
            if (!string.IsNullOrEmpty(a.Path))
            {
                List<FileData> datas = await Common.LoadLineFileData(a.Path);
                if (datas.Count == 0)
                {
                    throw new Exception("打开失败：文件数据格式有误");
                }

                DataLists.Add(new DataList()
                {
                    path = a.Path,
                    Name = a.FileName,
                    Data = datas
                });
                List<string> fileName = new List<string>();
                fileName.Add(a.FileName);
                this.txtPath.Text = string.Join(",", fileName);
                info.SampleRate = datas[0].CYL;
            }



        }

        private void Textbox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                // 将焦点移动到下一个可聚焦的控件
                TraversalRequest tRequest = new TraversalRequest(FocusNavigationDirection.Next);
                if (sender is UIElement uie)
                {
                    uie.MoveFocus(tRequest);
                }

                // 如果需要，可以取消默认的 Enter 键行为
                e.Handled = true;
            }
        }
    }

}
