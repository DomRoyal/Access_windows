
using MathNet.Numerics;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using OxyPlot;
using OxyPlot.Axes;
using OxyPlot.Series;
using OxyPlot.Wpf;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Ink;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Media.Media3D;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Windows.Threading;
using System.Xml.Linq;
using win_app.Model;


namespace win_app.Windows
{
    /// <summary>
    /// CreateStep2.xaml 的交互逻辑
    /// </summary>
    public partial class CreateStep1 : Page, INotifyPropertyChanged, IDisposable
    {
        private bool disposed = false;

        // 公共的Dispose方法
        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        // 受保护的Dispose方法，包含实际的资源释放逻辑
        protected virtual void Dispose(bool disposing)
        {
            if (!disposed)
            {
                if (disposing)
                {
                    // 释放托管资源
                }

                // 释放非托管资源
                disposed = true;
            }
        }
        // 析构函数
        ~CreateStep1()
        {
            Dispose(false);
        }

        public ObservableCollection<LineCharts> _chartslist { get; set; }
        public ObservableCollection<LineCharts> ChartsList
        {
            get { return _chartslist; }
            set { _chartslist = value; OnPropertyChanged(nameof(ChartsList)); }
        }

        public ObservableCollection<LineCharts> _PYchartslist { get; set; }
        public ObservableCollection<LineCharts> PYChartsList
        {
            get { return _PYchartslist; }
            set { _PYchartslist = value; OnPropertyChanged(nameof(PYChartsList)); }
        }

        public class FileModel
        {
            public int? NO { get; set; }

            public int Type { get; set; }

            public string Name { get; set; }

            public string SD { get; set; }

            public string FileGUID { get; set; }

            public string GUID { get; set; }

            public string XYFX { get; set; }
        }
        public CreateStep1()
        {
            InitializeComponent();
            this.DataContext = this;
            ChartsList = new ObservableCollection<LineCharts>();
            PYChartsList = new ObservableCollection<LineCharts>();
            if (!string.IsNullOrEmpty(ProjectInfo.Project.GUID))
            {
                LoadFileInfo();
            }
            this.KeyDown += CreateStep1_KeyDown;
            this.KeyUp += CreateStep1_KeyUp;
        }

        private void CreateStep1_KeyUp(object sender, KeyEventArgs e)
        {

            List<Border> b = Common.FindChildList<Border>(this.ChartsBox, "yborder");
            foreach (var item in b)
            {
                item.IsHitTestVisible = true;
            }
            List<Border> b2 = Common.FindChildList<Border>(this.ChartsBox1, "yborder");
            foreach (var item in b2)
            {
                item.IsHitTestVisible = true;
            }
        }

        private void CreateStep1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyboardDevice.IsKeyDown(Key.LeftCtrl) || e.KeyboardDevice.IsKeyDown(Key.RightCtrl))
            {
                List<Border> b = Common.FindChildList<Border>(this.ChartsBox, "yborder");
                foreach (var item in b)
                {
                    item.IsHitTestVisible = false;
                }
                List<Border> b2 = Common.FindChildList<Border>(this.ChartsBox1, "yborder");
                foreach (var item in b2)
                {
                    item.IsHitTestVisible = false;
                }
            }
        }

        public async void LoadFileInfo()
        {
            Common.ShowLoading();
            await Task.Run(() =>
            {
                this.ChartsList = new ObservableCollection<LineCharts>();
                this.PYChartsList = new ObservableCollection<LineCharts>();
                List<FileInfo> files = DataCommon.GetFileInfoList();
                List<FileModel> model = new List<FileModel>();
                foreach (var item in files)
                {
                    string sdstr = "";
                    if(ProjectInfo.Project.SYLX== "高速风洞试验")
                    {
                        sdstr = item.Velocity.ToString() + "pa";
                    }
                    else
                    {
                        sdstr = item.Velocity.ToString() + "m/s";
                    }
                    model.Add(new FileModel()
                    {
                        NO = item.NO,
                        SD = sdstr,
                        FileGUID = item.GUID,
                        Name = item.Name,
                        Type = 0
                    }); ;

                    List<SensorData> d = DataCommon.GetSensorDataNoDataList(item.GUID);
                    foreach (var line in d)
                    {
                        model.Add(new FileModel()
                        {
                            FileGUID = item.GUID,
                            Name = line.Name,
                            Type = 1,
                            XYFX = line.ProcessingMethodStr,
                            GUID = line.GUID,
                        });
                    }
                }
               
                Application.Current.Dispatcher.Invoke(() =>
                {
                    if (files != null && files.Count > 0)
                    {
                        this.btn_bj.Visibility = Visibility.Visible;
                        this.btn_sc.Visibility = Visibility.Visible;
                        this.bgcz2.Visibility = Visibility.Visible;
                    }
                    else
                    {
                        this.btn_bj.Visibility = Visibility.Collapsed;
                        this.btn_sc.Visibility = Visibility.Collapsed;
                        this.bgcz2.Visibility = Visibility.Collapsed;
                    }

                    this.gridFile.ItemsSource = model;
                    this.gridFile.Items.Refresh();
                });
            });
            Common.CloseLoading();
        }
        private async void AddCharts(string fileguid, string lineguid)
        {
            Common.ShowLoading();
            await Task.Run(() =>
            {
                ObservableCollection<LineCharts> datalist = new ObservableCollection<LineCharts>();
                List<SensorData> datas = new List<SensorData>();
                if (string.IsNullOrEmpty(lineguid))
                {
                    datas = DataCommon.GetSensorDataDataList(fileguid);
                }
                else
                {
                    SensorData d = DataCommon.GetSensorDataByGUID(lineguid);
                    datas.Add(d);
                }
                foreach (var item in datas)
                {
                    LineCharts charts = new LineCharts("时间/s");
                    charts.XValues = new List<double>();
                    charts.YValues = new List<double>();
                    charts.BoxWidth = 300;
                    Guid guid = Guid.NewGuid();
                    charts.GUID = item.GUID;
                    charts.Name = item.Name;
                    charts.FileGUID = fileguid;
                    for (int j = 0; j < item.Data.rows; j++)
                    {
                        charts.XValues.Add(Convert.ToDouble(item.Data.data[j][0]));
                        charts.YValues.Add(Convert.ToDouble(item.Data.data[j][1]));
                    }
                    PlotModel model = new PlotModel() { Title = charts.Name };
                    model.TitlePadding = -2;
                    LineSeries series = new LineSeries() { Title = charts.Name };
                    series.Color = OxyColors.Red;
                    series.StrokeThickness = 1;
                    List<DataPoint> p = new List<DataPoint>();
                    if (charts.XValues.Count == charts.YValues.Count)
                    {
                        for (int i = 0; i < charts.XValues.Count; i++)
                        {
                            p.Add(new DataPoint(charts.XValues[i], charts.YValues[i]));
                        }
                        List<DataPoint> p1 = Common.DouglasPeucker(p);
                        if (p1.Count < 1000)
                        {
                            p1 = p;
                        }
                        series.ItemsSource = p1;
                    }
                    var xAxis = new LinearAxis
                    {
                        Position = AxisPosition.Bottom,
                        Key = "X",
                        Title = "时间/s",
                        MajorGridlineStyle = LineStyle.Solid,
                        MajorGridlineColor = OxyColors.LightGray,
                        MinorGridlineStyle = LineStyle.None,
                        MinorGridlineColor = OxyColors.LightGray,
                        IsZoomEnabled = false,
                        IsPanEnabled = false,
                        Minimum = charts.XValues[0],
                        Maximum = charts.XValues[charts.XValues.Count - 1],
                        TicklineColor = OxyColors.Blue,
                        TextColor = OxyColors.Blue,
                        AxisDistance = -7,
                        AxisTickToLabelDistance = -20,
                    };
                    double max = charts.YValues.Max(n => Math.Abs(n));
                    double min = -charts.YValues.Max(n => Math.Abs(n));
                    if (max == min)
                    {
                        max = max + 5;
                        min = min - 5;
                    }

                    double step = (Math.Abs(max) * 2) / 5;
                    var yAxis = new LinearAxis
                    {
                        Position = AxisPosition.Left,
                        //  Title = "Y Axis",
                        Key = "Y",
                        MajorGridlineStyle = LineStyle.Solid,
                        MajorGridlineColor = OxyColors.LightGray,
                        MinorGridlineStyle = LineStyle.None,
                        MinorGridlineColor = OxyColors.LightGray,
                        IsZoomEnabled = false,
                        IsPanEnabled = false,
                        Maximum = max,
                        Minimum = min,
                        AxisDistance = -7,
                        AxisTickToLabelDistance = -70,
                        Layer = AxisLayer.BelowSeries,
                        MajorStep = step,
                        TicklineColor = OxyColors.Blue,
                        TextColor = OxyColors.Blue,
                    };

                    model.Axes.Add(xAxis);
                    model.Axes.Add(yAxis);
                    model.Series.Add(series);
                    charts.SeriesModel = model;
                    datalist.Add(charts);
                }

                ChartsList = datalist;
            });
            int i =  await LoadPLCharts();
            Common.CloseLoading();
        }

        private SJJQResult TimeIntercept()
        {
            List<List<double>> data = new List<List<double>>();
            if (ChartsList.Count == 0)
            {
                return null; ;
            }
            VectorXd time = new VectorXd();
            time.data = new List<double>();
            MatrixXd xd = new MatrixXd();
            xd.data = new List<List<double>>();
            for (int j = 0; j < ChartsList.Count; j++)
            {
                var item = ChartsList[j];
                List<double> drow = new List<double>();
                for (int i = 0; i < item.XValues.Count; i++)
                {

                    if (j == 0)
                    {
                        time.data.Add(item.XValues[i]);
                    }
                    drow.Add(item.YValues[i]);

                }
                xd.data.Add(drow);
            }
            MatrixXd nxd = MatrixXd.RowsColsSwap(xd);

            if (time.size % 2 != 0)
            {
                time.data.Remove(time.data[time.size - 1]);
                nxd.data.Remove(nxd.data[nxd.rows - 1]);
            }

            SJJQResult r = new SJJQResult();
            r.X = time;
            r.Y = nxd;
            return r;
        }

        private async Task<int> LoadPLCharts()
        {
            if (ChartsList == null)
            {
                return 0 ;
            }
           
            if (ChartsList.Count > 0)
            {
                string fileguid = ChartsList[0].FileGUID;

                ObservableCollection<LineCharts> datalist = new ObservableCollection<LineCharts>();
                FileInfo info = DataCommon.GetFileInfoByGUID(fileguid);
                await Task.Run(async () =>
                {

                    for (int i = 0; i < ChartsList.Count; i++)
                    {
                        MatrixXd xd = new MatrixXd();
                        xd.data = new List<List<double>>();

                        foreach (var item in ChartsList[i].YValues)
                        {
                            List<double> doubles = new List<double>();
                            doubles.Add(item);
                            xd.data.Add(doubles);
                        }
                        FFTResult res = await Common.FFT(xd, info.SampleRate);
                        LineCharts charts = new LineCharts("频率/Hz");
                        charts.XValues = res.X.data;
                        charts.YValues = MatrixXd.GetColList(res.Y, 0);
                        charts.BoxWidth = 300;
                        Guid guid = Guid.NewGuid();
                        charts.GUID = guid.ToString();
                        charts.FileGUID = fileguid;

                        charts.Name = ChartsList[i].Name;


                        PlotModel model = new PlotModel() { Title = charts.Name };
                        model.TitlePadding = -2;
                        LineSeries series = new LineSeries() { Title = charts.Name };
                        series.Color = OxyColors.Red;
                        series.StrokeThickness = 1;
                        List<DataPoint> p = new List<DataPoint>();
                        if (charts.XValues.Count == charts.YValues.Count)
                        {
                            for (int j = 0; j < charts.XValues.Count; j++)
                            {
                                p.Add(new DataPoint(charts.XValues[j], charts.YValues[j]));
                            }
                            p = Common.DouglasPeucker(p);
                            series.ItemsSource = p;
                        }
                        var xAxis = new LinearAxis
                        {
                            Position = AxisPosition.Bottom,
                            Key = "X",
                            Title = "频率/Hz",
                            MajorGridlineStyle = LineStyle.Solid,
                            MajorGridlineColor = OxyColors.LightGray,
                            MinorGridlineStyle = LineStyle.None,
                            MinorGridlineColor = OxyColors.LightGray,
                            IsZoomEnabled = false,
                            IsPanEnabled = false,
                            Minimum = charts.XValues[0],
                            Maximum = charts.XValues[charts.XValues.Count - 1],
                            TicklineColor = OxyColors.Blue,
                            TextColor = OxyColors.Blue,
                            AxisDistance = -7,
                            AxisTickToLabelDistance = -20,
                        };

                        var yAxis = new LinearAxis
                        {
                            Position = AxisPosition.Left,
                            //  Title = "Y Axis",
                            Key = "Y",
                            MajorGridlineStyle = LineStyle.Solid,
                            MajorGridlineColor = OxyColors.LightGray,
                            MinorGridlineStyle = LineStyle.None,
                            MinorGridlineColor = OxyColors.LightGray,
                            IsZoomEnabled = false,
                            IsPanEnabled = false,
                            Maximum = charts.YValues.Max(n => Math.Abs(n)),
                            Minimum = -(charts.YValues.Max(n => Math.Abs(n)) / 5),
                            AxisDistance = -7,
                            AxisTickToLabelDistance = -70,
                            Layer = AxisLayer.BelowSeries,
                            // MajorStep = charts.YValues.Max(n => Math.Abs(n)) * 2 / 5,
                            TicklineColor = OxyColors.Blue,
                            TextColor = OxyColors.Blue,
                        };


                        model.Axes.Add(xAxis);
                        model.Axes.Add(yAxis);
                        model.Series.Add(series);
                        charts.SeriesModel = model;


                        datalist.Add(charts);
                    }
                    PYChartsList = datalist;
                });
            }
            return 0;
        }
        private MatrixXcd FreeJQ(MatrixXcd PyData)
        {
            LineCharts citem = PYChartsList[0];

            PlotView chart = Common.FindChildByTag<PlotView>(ChartsBox1, citem.FileGUID);
            var xAxis = chart.Model.GetAxis("X");
            double boxwidth = chart.ActualWidth;
            double ywidth = citem.BoxWidth + 5;
            double boxleft = citem.BoxLeft;
            // var canvas = chart.Content as Canvas;
            // var plotCanvas = canvas.Children.OfType<Canvas>().FirstOrDefault();
            var xwidth = xAxis.ScreenMax.X;
            double nleft = boxleft - ((boxwidth - xwidth) / 2);

            if (nleft < 0)
            {
                nleft = 0;
            }
            int leftnum = (int)(citem.XValues.Count * (nleft / xwidth));
            int boxnum = (int)(citem.XValues.Count * (ywidth / xwidth));

            int x = leftnum;
            if (boxnum < 0)
            {
                boxnum = 0;
            }
            int y = leftnum + boxnum - 1;
            if (x < 0)
            {
                x = 0;
            }

            MatrixXcd xcd = new MatrixXcd();
            // xcd.data = PyData.data.GetRange(x, boxnum);
            List<Plural> nullp = new List<Plural>();
            for (int i = 0; i < PyData.cols; i++)
            {
                nullp.Add(new Plural() { real = 0, imag = 0 });
            }

            List<List<Plural>> alldata = new List<List<Plural>>();

            List<List<Plural>> jqdata = PyData.data.Select((item, index) =>
            {
                if (index >= x && index <= y)
                {
                    return item;
                }
                else
                {
                    return nullp;
                }
            }).ToList(); ;
            alldata.AddRange(jqdata);
            jqdata.Reverse();
            alldata.AddRange(jqdata);
            xcd.data = alldata;
            return xcd;
        }


        private async void Button_Click_Sure(object sender, RoutedEventArgs e)
        {
            string value = Common.GetRadioButtonValue(this.Options_FF, "Options_FF");
            if (string.IsNullOrEmpty(value))
            {
                return;
            }
            if (ChartsList.Count > 0)
            {
                string fileguid = ChartsList[0].FileGUID;

                SJJQResult data = TimeIntercept();
                if (value == "FLYBH")
                {
                    if (data != null && PYChartsList.Count > 0)
                    {
                        FileInfo info = DataCommon.GetFileInfoByGUID(fileguid);
                        FFTResult res = await Common.FFT(data.Y, info.SampleRate);
                        MatrixXcd xcd = FreeJQ(res.PYData);
                        for (int i = 0; i < xcd.cols; i++)
                        {
                            List<Plural> pdata = MatrixXcd.GetColList(xcd, i);
                            List<double> ydata = Common.IFFT(pdata);

                            MatrixXd xd = new MatrixXd();
                            xd.data = new List<List<double>>();
                            xd.data.Add(data.X.data);
                            xd.data.Add(ydata);

                            SensorData olid = DataCommon.GetSensorDataByGUID(ChartsList[i].GUID);

                            SensorData ndata = new SensorData();
                            ndata.FileGuid = fileguid;
                            ndata.GUID = ChartsList[i].GUID;
                            ndata.Name = olid.Name;
                            ndata.Data = MatrixXd.RowsColsSwap(xd);
                            DataCommon.EditSensorData(ndata);
                            ProjectInfo.Project.Step = 1;
                            DataCommon.EditProject();

                        }
                        DataCommon.EditSensorDataJQ(fileguid);
                        LoadFileInfo();
                    }
                    else
                    {
                        throw new Exception("没有获取到截取数据");
                    }
                }
                else
                {
                    if (data != null)
                    {
                        VMDParm a = new VMDParm();
                        a.ShowDialog();
                        if (!a.IsSure)
                        {
                            return;
                        }
                        for (int i = 0; i < data.Y.cols; i++)
                        {
                            VectorXd v1 = new VectorXd();
                            v1.data = MatrixXd.GetColList(data.Y, i);
                            VectorXd res = await IFlutter.VMD(v1, a.XHDK, a.ZSCC, a.XHMTS, 1, a.SFCS, a.TolCC, a.EpsCC);
                            if (res != null && res.size > 0)
                            {
                                MatrixXd xd = new MatrixXd();
                                xd.data = new List<List<double>>();
                                xd.data.Add(data.X.data);
                                xd.data.Add(res.data);
                                SensorData olid = DataCommon.GetSensorDataByGUID(ChartsList[i].GUID);
                                SensorData ndata = new SensorData();
                                ndata.FileGuid = fileguid;
                                ndata.GUID = ChartsList[i].GUID; ;
                                ndata.Name = olid.Name;
                                ndata.Data = MatrixXd.RowsColsSwap(xd);
                                DataCommon.EditSensorData(ndata);
                                ProjectInfo.Project.Step = 1;
                                DataCommon.EditProject();

                            }
                        }
                        DataCommon.EditSensorDataJQ(fileguid);
                        LoadFileInfo();
                    }
                }

            }
        }


        #region 表格操作

        private void MyDataGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            int sindex = this.gridFile.SelectedIndex;
            if (sindex == -1)
            {
                return;
            }
            ChartsList = new ObservableCollection<LineCharts>();
            PYChartsList = new ObservableCollection<LineCharts>();
            FileModel selectedRow = (FileModel)this.gridFile.SelectedItem;
            if (selectedRow != null)
            {
                AddCharts(selectedRow.FileGUID, selectedRow.GUID);
            }
        }

        private void Button_Click_Add(object sender, RoutedEventArgs e)
        {
            AddFile a = new AddFile();
            a.ShowDialog();
            if (a.IsSure)
            {
                LoadFileInfo();
            }
            a = null;
        }
        private void Button_Click_Edit(object sender, RoutedEventArgs e)
        {
            FileModel selectedRow = (FileModel)this.gridFile.SelectedItem;
            if (selectedRow != null)
            {
                string guid = selectedRow.FileGUID;
                AddFile a = new AddFile(guid);
                a.ShowDialog();
                if (a.IsSure)
                {
                    LoadFileInfo();
                }
                a = null;

            }
        }
        private void Button_Click_Del(object sender, RoutedEventArgs e)
        {
            FileModel selectedRow = (FileModel)this.gridFile.SelectedItem;
            if (selectedRow != null)
            {
                MessageBoxResult result = MessageBox.Show("你确定要删除文件" + selectedRow.Name + "吗？", "确认", MessageBoxButton.OKCancel);
                if (result == MessageBoxResult.OK)
                {
                    DataCommon.DelFileInfo(selectedRow.FileGUID);
                    ProjectInfo.Project.Step = 1;
                    DataCommon.EditProject();
                    LoadFileInfo();
                    ChartsList = new ObservableCollection<LineCharts>();
                    PYChartsList = new ObservableCollection<LineCharts>();
                }

            }

        }
        private void Button_Click_DelLine(object sender, RoutedEventArgs e)
        {
            FileModel selectedRow = (FileModel)this.gridFile.SelectedItem;
            if (selectedRow != null)
            {
                if (string.IsNullOrEmpty(selectedRow.GUID))
                {
                    throw new Exception("请选中要删除的传感器数据");
                }
                MessageBoxResult result = MessageBox.Show("你确定要删除数据" + selectedRow.Name + "吗？", "确认", MessageBoxButton.OKCancel);
                if (result == MessageBoxResult.OK)
                {
                    DataCommon.DelSensorData(selectedRow.GUID);
                    ProjectInfo.Project.Step = 1;
                    DataCommon.EditProject();
                    LoadFileInfo();
                    ChartsList = new ObservableCollection<LineCharts>();
                    PYChartsList = new ObservableCollection<LineCharts>();
                }

            }

        }

        private void Button_Click_HY(object sender, RoutedEventArgs e)
        {
            FileInfo selectedRow = (FileInfo)this.gridFile.SelectedItem;
            if (selectedRow != null)
            {
                MessageBoxResult result = MessageBox.Show("你还原文件" + selectedRow.FileName + "吗？", "确认", MessageBoxButton.OKCancel);
                if (result == MessageBoxResult.OK)
                {
                    DataCommon.HYFileInfo(selectedRow.GUID);
                    ProjectInfo.Project.Step = 1;
                    DataCommon.EditProject();
                    LoadFileInfo();
                    ChartsList = new ObservableCollection<LineCharts>();
                    PYChartsList = new ObservableCollection<LineCharts>();
                }

            }

        }


        private void Button_Click_Next(object sender, RoutedEventArgs e)
        {
            //if (MainW.ManWindow.frame2.Content == null)
            //{
            //    CreateStep2 a = new CreateStep2();
            //    MainW.ManWindow.frame2.Content = a;
            //}

            MainW.ManWindow.setBtnSelect("step2btn");
            this.ChartsList.Clear();
            this.PYChartsList.Clear();
            this.Dispose();
            MainW.ManWindow.frame1.Navigate(null);

        }


        #endregion

        #region 黄框移动
        private double MoveX { get; set; } = 0;
        private void Rectangle_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            Rectangle element = (Rectangle)sender;
            var guid = element.Tag?.ToString();
            foreach (LineCharts item in ChartsList)
            {
                if (item.FileGUID == guid)
                {
                    item.ClickPosition = e.GetPosition(this);
                    item.IsDragging = true;
                    MoveX = 0;
                    //element.CaptureMouse();
                }

            }
        }



        private void Rectangle_MouseMove(object sender, MouseEventArgs e)
        {

            Rectangle element = (Rectangle)sender;
            var guid = element.Tag?.ToString();
            foreach (LineCharts item in ChartsList)
            {
                if (item.FileGUID == guid)
                {
                    if (item.IsDragging)
                    {
                        Point currentPosition = e.GetPosition(this);
                        double diff = currentPosition.X - item.ClickPosition.X;
                        MoveX = MoveX + diff;
                        item.BoxLeft += diff;
                        if (item.BoxLeft < 0)
                        {
                            item.BoxLeft = 0;
                        }

                        double yborderW = item.BoxWidth;
                        double cwidth = this.ChartsBox.ActualWidth;
                        if (item.BoxLeft > cwidth - yborderW - 5)
                        {
                            item.BoxLeft = cwidth - yborderW - 5;
                        }
                        item.ClickPosition = currentPosition;
                        element.CaptureMouse();
                    }
                }
            }
        }
        private DateTime lastClickTime = DateTime.Now;
        private void Rectangle_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            Rectangle element = (Rectangle)sender;
            var guid = element.Tag?.ToString();

            TimeSpan timeSinceLastClick = DateTime.Now - lastClickTime;
            if (timeSinceLastClick.TotalMilliseconds < 300)
            {
                TimeCutout a = new TimeCutout();
                a.ShowDialog();
                if (a.IsSure)
                {
                    double KSSJ = a.KSSJ;
                    double JSSJ = a.JSSJ;

                    PlotView chart = Common.FindChildByTag<PlotView>(ChartsBox, guid);
                    var xAxis = chart.Model.GetAxis("X");
                    List<double> xvalue = ChartsList[0].XValues;
                    double allnum = (double)xvalue.Count;
                    int leftnum = 0;
                    int boxnum = 0;
                    for (int i = 0; i < xvalue.Count; i++)
                    {
                        if (xvalue[i] < KSSJ)
                        {
                            leftnum++;
                        }
                        if (xvalue[i] >= KSSJ && xvalue[i] <= JSSJ)
                        {
                            boxnum++;
                        }
                    }

                    double boxwidth = chart.ActualWidth;
                    // var canvas = chart.Content as Canvas;
                    //var plotCanvas = canvas.Children.OfType<Canvas>().FirstOrDefault();
                    var xwidth = xAxis.ScreenMax.X;

                    double boxleft = ((leftnum / allnum) * xwidth) + ((boxwidth - xwidth) / 2);
                    double ywidth = (boxnum / allnum) * xwidth;

                    for (int i = 0; i < ChartsList.Count; i++)
                    {
                        ChartsList[i].BoxLeft = boxleft;
                        ChartsList[i].BoxWidth = ywidth - 5;
                    }

                   // LoadPLCharts();

                }

            }
            else
            {
                lastClickTime = DateTime.Now; // record the time of this click
                if (MoveX != 0)
                {
                   // LoadPLCharts();
                }
            }

            foreach (LineCharts item in ChartsList)
            {
                if (item.FileGUID == guid)
                {

                    if (item.IsDragging)
                    {
                        Point currentPosition = e.GetPosition(this);
                        double diff = currentPosition.X - item.ClickPosition.X;
                        MoveX = MoveX + diff;
                        item.BoxLeft += diff;
                        if (item.BoxLeft < 0)
                        {
                            item.BoxLeft = 0;
                        }

                        double yborderW = item.BoxWidth;
                        double cwidth = this.ChartsBox.ActualWidth;
                        if (item.BoxLeft > cwidth - yborderW - 5)
                        {
                            item.BoxLeft = cwidth - yborderW - 5;
                        }
                        item.ClickPosition = currentPosition;
                    }
                    item.IsDragging = false;
                }

            }
            element.ReleaseMouseCapture();

        }
        private void Rectangle_MouseLeave(object sender, MouseEventArgs e)
        {

            Rectangle element = (Rectangle)sender;
            var guid = element.Tag?.ToString();
            foreach (LineCharts item in ChartsList)
            {
                if (item.FileGUID == guid)
                {
                    item.IsDragging = false;
                    //element.CaptureMouse();
                }

            }
        }
        #endregion

        #region 黄框修改大小

        public Point _clickpoint;
        public bool _isResizing = false;
        private void resizeBorder_MouseDown(object sender, MouseButtonEventArgs e)
        {
            Border element = (Border)sender;
            _clickpoint = e.GetPosition(this);
            _isResizing = true;
            element.CaptureMouse();

        }
        private void resizeBorder_MouseUp(object sender, MouseButtonEventArgs e)
        {
            Border element = (Border)sender;
            _isResizing = false;
            element.ReleaseMouseCapture();
        }
        private void resizeBorder_MouseMove(object sender, MouseEventArgs e)
        {
            if (_isResizing)
            {
                Border element = (Border)sender;
                var cpoint = e.GetPosition(this);
                var dff = cpoint.X - _clickpoint.X;
                this.DataGridView.Width = this.DataGridView.ActualWidth + dff;
                this.ChartsView.Width = this.ChartsView.ActualWidth - dff;
                _clickpoint = cpoint;
            }
        }

        #endregion

        #region 黄框移动1
        private void Rectangle_MouseLeftButtonDown1(object sender, MouseButtonEventArgs e)
        {
            Rectangle element = (Rectangle)sender;
            var guid = element.Tag?.ToString();
            foreach (LineCharts item in PYChartsList)
            {
                if (item.FileGUID == guid)
                {

                    item.ClickPosition = e.GetPosition(this);
                    item.IsDragging = true;
                    //element.CaptureMouse();
                }

            }
        }

        private void Rectangle_MouseMove1(object sender, MouseEventArgs e)
        {

            Rectangle element = (Rectangle)sender;
            var guid = element.Tag?.ToString();
            foreach (LineCharts item in PYChartsList)
            {
                if (item.FileGUID == guid)
                {
                    if (item.IsDragging)
                    {
                        Point currentPosition = e.GetPosition(this);
                        double diff = currentPosition.X - item.ClickPosition.X;
                        item.BoxLeft += diff;
                        if (item.BoxLeft < 0)
                        {
                            item.BoxLeft = 0;
                        }
                        double yborderW = item.BoxWidth;
                        double cwidth = this.ChartsBox1.ActualWidth;
                        if (item.BoxLeft > cwidth - yborderW - 5)
                        {
                            item.BoxLeft = cwidth - yborderW - 5;
                        }
                        item.ClickPosition = currentPosition;
                        //element.CaptureMouse();
                    }
                }
            }
        }

        private void Rectangle_MouseLeftButtonUp1(object sender, MouseButtonEventArgs e)
        {

            Rectangle element = (Rectangle)sender;
            var fileguid = element.Tag?.ToString();
            foreach (LineCharts item in PYChartsList)
            {
                if (item.FileGUID == fileguid)
                {
                    item.IsDragging = false;
                    //element.CaptureMouse();
                }

            }
        }
        private void Rectangle_MouseLeave1(object sender, MouseEventArgs e)
        {

            Rectangle element = (Rectangle)sender;
            var guid = element.Tag?.ToString();
            foreach (LineCharts item in PYChartsList)
            {
                if (item.FileGUID == guid)
                {
                    item.IsDragging = false;
                    //element.CaptureMouse();
                }

            }
        }
        #endregion

        #region 黄框修改大小1
        private void resizeBorder_MouseDown1(object sender, MouseButtonEventArgs e)
        {
            Border element = (Border)sender;
            var guid = element.Tag?.ToString();
            foreach (LineCharts item in PYChartsList)
            {
                if (item.FileGUID == guid)
                {

                    item.ClickPosition = e.GetPosition(null);
                    item.IsResizing = true;
                }

            }
        }
        private void resizeBorder_MouseUp1(object sender, MouseButtonEventArgs e)
        {
            Border element = (Border)sender;
            var guid = element.Tag?.ToString();
            foreach (LineCharts item in PYChartsList)
            {
                if (item.FileGUID == guid)
                {
                    item.ClickPosition = e.GetPosition(null);
                    item.IsResizing = false;
                    element.ReleaseMouseCapture();
                }
            }
        }
        private void resizeBorder_MouseMove1(object sender, MouseEventArgs e)
        {
            Border element = (Border)sender;
            var guid = element.Tag?.ToString();
            foreach (LineCharts item in PYChartsList)
            {
                if (item.FileGUID == guid && item.IsResizing)
                {
                    Point newPoint = e.GetPosition(null);
                    double deltaX = newPoint.X - item.ClickPosition.X;
                    item.BoxWidth += deltaX;


                    double left = item.BoxLeft;
                    double cwidth = this.ChartsBox1.ActualWidth;
                    if (item.BoxWidth + 5 + left > cwidth)
                    {
                        item.BoxWidth = cwidth - left - 5;
                    }

                    item.ClickPosition = newPoint;
                    element.CaptureMouse();
                }

            }
        }
        #endregion
        public event PropertyChangedEventHandler PropertyChanged;
        protected virtual void OnPropertyChanged(string propertyName)
        {
            if (PropertyChanged != null)
            {
                PropertyChanged.Invoke(this, new PropertyChangedEventArgs(propertyName));

            }
        }
        private void Button_Click_Save(object sender, RoutedEventArgs e)
        {
            DataCommon.EditProject();
            MessageBox.Show("保存成功");
        }

        private void Button_Click_TimeFS(object sender, RoutedEventArgs e)
        {
            if (ChartsList == null || ChartsList.Count == 0)
            {
                return;
            }
            // var citem = ChartsList[0];
            //  CartesianChart chart = Common.FindChildByTag<CartesianChart>(ChartsBox, citem.FileGUID);
            double boxwidth = ChartsBox.ActualWidth;
            TimeChartsFullScreen a = new TimeChartsFullScreen(ChartsList, boxwidth);
            a.ShowDialog();
            ChartsList = a.ChartsList;
           // LoadPLCharts();
        }
        private void Button_Click_FreFS(object sender, RoutedEventArgs e)
        {
            if (PYChartsList == null || PYChartsList.Count == 0)
            {
                return;
            }
            var citem = PYChartsList[0];
            double boxwidth = ChartsBox1.ActualWidth;
            //FreChartsFullScreen a = new FreChartsFullScreen(PYChartsList, boxwidth);
            //a.ShowDialog();
            // PYChartsList = a.PYChartsList;
        }

        private void Button_Click_FD(object sender, RoutedEventArgs e)
        {
            if (ChartsList.Count == 0)
            {
                return;
            }
            double cwidth = this.ChartsBox.ActualWidth;
            this.ChartsBox.Width = cwidth * 1.5;
           // LoadPLCharts();
        }
        private void Button_Click_SX(object sender, RoutedEventArgs e)
        {
            if (ChartsList.Count == 0)
            {
                return;
            }
            double swidth = this.scrollview.ActualWidth;
            double cwidth = this.ChartsBox.ActualWidth;
            double nwidth = cwidth / 1.5;
            if (nwidth < swidth)
            {
                nwidth = swidth;
            }
            this.ChartsBox.Width = nwidth;

            foreach (var item in ChartsList)
            {
                if (item.BoxLeft + item.BoxWidth > nwidth)
                {
                    if (item.BoxWidth <= nwidth)
                    {
                        item.BoxLeft = item.BoxLeft - (item.BoxLeft + item.BoxWidth - nwidth);
                    }
                    else
                    {
                        item.BoxWidth = nwidth;
                        item.BoxLeft = 0;

                    }
                }
            }
          //  LoadPLCharts();
        }

        private void Button_Click_FD1(object sender, RoutedEventArgs e)
        {
            if (PYChartsList.Count > 0)
            {
                double cwidth = this.ChartsBox1.ActualWidth;
                this.ChartsBox1.Width = cwidth * 1.5;
            }

        }
        private void Button_Click_SX1(object sender, RoutedEventArgs e)
        {
            if (PYChartsList.Count == 0)
            {
                return;
            }
            double swidth = this.scrollview1.ActualWidth;
            double cwidth = this.ChartsBox1.ActualWidth;
            double nwidth = cwidth / 1.5;
            if (nwidth < swidth)
            {
                nwidth = swidth;
            }
            this.ChartsBox1.Width = nwidth;

            foreach (var item in PYChartsList)
            {
                if (item.BoxLeft + item.BoxWidth > nwidth)
                {
                    if (item.BoxWidth <= nwidth)
                    {
                        item.BoxLeft = item.BoxLeft - (item.BoxLeft + item.BoxWidth - nwidth);
                    }
                    else
                    {
                        item.BoxWidth = nwidth;
                        item.BoxLeft = 0;

                    }
                }
            }
        }

        private void Button_Click_ZRJL(object sender, RoutedEventArgs e)
        {
            FileModel selectedRow = (FileModel)this.gridFile.SelectedItem;
            if (selectedRow != null)
            {
                if (!string.IsNullOrEmpty(selectedRow.GUID) && !string.IsNullOrEmpty(selectedRow.XYFX))
                {
                    throw new Exception("该数据已进行过响应分析");
                }
                DataProcessing a = new DataProcessing(selectedRow.FileGUID, selectedRow.GUID, "1");
                a.ShowDialog();
                if (a.IsSure)
                {
                    LoadFileInfo();
                }
                a = null;
            }
        }
        private void Button_Click_SJJL(object sender, RoutedEventArgs e)
        {
            FileModel selectedRow = (FileModel)this.gridFile.SelectedItem;
            if (selectedRow != null)
            {
                if (!string.IsNullOrEmpty(selectedRow.GUID) && !string.IsNullOrEmpty(selectedRow.XYFX))
                {
                    throw new Exception("该数据已进行过响应分析");
                }
                DataProcessing a = new DataProcessing(selectedRow.FileGUID, selectedRow.GUID, "2");
                a.ShowDialog();
                if (a.IsSure)
                {
                    LoadFileInfo();
                }
                a = null;
            }
        }

    }
}
