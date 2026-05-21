using OxyPlot;
using OxyPlot.Series;
using OxyPlot.Axes;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using OxyPlot.Annotations;
using OxyPlot.Wpf;
using System.Drawing.Drawing2D;
using System.Security.Cryptography;
using System.Windows.Media.Animation;
using System.Xml.Linq;
using Newtonsoft.Json.Linq;


namespace win_app.Windows
{
    /// <summary>
    /// FreChartsFullScreen.xaml 的交互逻辑
    /// </summary>
    public partial class FreChartsFullScreen : Window, INotifyPropertyChanged
    {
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

        private List<SensorData> _SDatas { get; set; }


        public List<SensorData> SDatas
        {
            get { return _SDatas; }
            set { _SDatas = value; OnPropertyChanged(nameof(SDatas)); }
        }


        private double _SYHeight { get; set; }


        public double SYHeight
        {
            get { return _SYHeight; }
            set { _SYHeight = value; OnPropertyChanged(nameof(SYHeight)); }
        }

        public bool IsCommit { get; set; }

        public FileInfo FileData { get; set; }

        public bool IsCtrl { get; set; }

        public FreChartsFullScreen(List<SensorData> d, FileInfo fileData)
        {
            SYHeight = 400;
            InitializeComponent();
            ChartsList = new ObservableCollection<LineCharts>();
            PYChartsList = new ObservableCollection<LineCharts>();
            foreach (var item in d)
            {
                item.IsChecked = true;
            }
            SDatas = d;
            DataContext = this;
            IsCommit = false;
            AddCharts();
            FileData = fileData;
            this.KeyDown += FreChartsFullScreen_KeyDown1;
            this.KeyUp += FreChartsFullScreen_KeyUp1;


        }

        private void FreChartsFullScreen_KeyUp1(object sender, KeyEventArgs e)
        {
            IsCtrl = false;
            foreach (var item in ChartsList)
            {
                item.SeriesModel.DefaultXAxis.IsZoomEnabled = false;

                item.SeriesModel.InvalidatePlot(false);
                item.SeriesModel.DefaultXAxis.IsPanEnabled = false;
            }
            foreach (var item in PYChartsList)
            {
                if (item.SeriesModel.DefaultXAxis != null)
                {
                    item.SeriesModel.DefaultXAxis.IsZoomEnabled = false;
                    item.SeriesModel.InvalidatePlot(false);
                    item.SeriesModel.DefaultXAxis.IsPanEnabled = false;
                }
            }
        }

        private void FreChartsFullScreen_KeyDown1(object sender, KeyEventArgs e)
        {
            if (e.KeyboardDevice.IsKeyDown(Key.LeftCtrl) || e.KeyboardDevice.IsKeyDown(Key.RightCtrl))
            {
                IsCtrl = true;
                foreach (var item in ChartsList)
                {
                    item.SeriesModel.DefaultXAxis.IsZoomEnabled = true;
                    item.SeriesModel.DefaultXAxis.IsPanEnabled = true;
                    item.SeriesModel.InvalidatePlot(false);
                }
                foreach (var item in PYChartsList)
                {
                    if (item.SeriesModel.DefaultXAxis != null)
                    {
                        item.SeriesModel.DefaultXAxis.IsZoomEnabled = true;
                        item.SeriesModel.DefaultXAxis.IsPanEnabled = true;
                        item.SeriesModel.InvalidatePlot(false);
                    }
                }
            }
        }

        private async void AddCharts()
        {

            await Task.Run(() =>
            {
                ObservableCollection<LineCharts> datalist = new ObservableCollection<LineCharts>();
                foreach (var item in SDatas)
                {
                    if (!item.IsChecked)
                    {
                        continue;
                    }
                    LineCharts charts = new LineCharts("时间/s");
                    charts.XValues = new List<double>();
                    charts.YValues = new List<double>();
                    charts.GUID = item.GUID;
                    charts.Name = item.Name;
                    charts.FileGUID = item.FileGuid;
                    for (int j = 0; j < item.Data.rows; j++)
                    {
                        charts.XValues.Add(Convert.ToDouble(item.Data.data[j][0]));
                        charts.YValues.Add(Convert.ToDouble(item.Data.data[j][1]));
                    }


                    PlotModel model = new PlotModel() { Title = charts.Name };
                    model.TitlePadding = -10;
                 
                    model.PlotMargins = new OxyThickness(0);    // 外边距
                    model.Padding = new OxyThickness(0);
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
                        if (p1.Count < 10000)
                        {
                            p1 = p;
                        }
                        series.ItemsSource = p1;
                    }
                    var xAxis = new LinearAxis
                    {
                        EdgeRenderingMode = EdgeRenderingMode.PreferSpeed,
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
                        AbsoluteMinimum = charts.XValues[0],
                        AbsoluteMaximum = charts.XValues[charts.XValues.Count - 1]
                    };

                    double max = charts.YValues.Max(n => Math.Abs(n));
                    double min = -charts.YValues.Max(n => Math.Abs(n));
                    if (max == min)
                    {
                        max = max + 5;
                        min = min - 5;
                    }

                    double step = (Math.Abs( max) * 2) / 5;

                    var yAxis = new LinearAxis
                    {
                        EdgeRenderingMode = EdgeRenderingMode.PreferSpeed,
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

                    RectangleAnnotation rect = new RectangleAnnotation
                    {
                        MinimumX = charts.XValues[0],
                        MaximumX = charts.XValues[charts.XValues.Count / 4],
                        MinimumY = -charts.YValues.Max(n => Math.Abs(n)),
                        MaximumY = charts.YValues.Max(n => Math.Abs(n)),
                        Fill = OxyColor.FromArgb(100, 51, 102, 153) // 半透明红色
                    };

                    charts.rect = rect;
                    model.Axes.Add(xAxis);
                    model.Axes.Add(yAxis);
                    model.Series.Add(series);
                    model.Annotations.Add(rect);

                   
                    charts.SeriesModel = model;
                    charts.PlotHeight = 200;


                    datalist.Add(charts);
                }

                ChartsList = datalist;
            });
            LoadPLCharts();
        }
        private async void LoadPLCharts()
        {
            if (ChartsList == null)
            {
                return;
            }
            if (ChartsList.Count > 0)
            {
                PYChartsList = new ObservableCollection<LineCharts>();
                string fileguid = ChartsList[0].FileGUID;
                SJJQResult data = TimeIntercept(); ;
                if (data != null)
                {
                    ObservableCollection<LineCharts> datalist = new ObservableCollection<LineCharts>();
                    FFTResult res = await Common.FFT(data.Y, FileData.SampleRate);
                    string ff = Common.GetRadioButtonValue(Options_FF, "Options_FF");
                    await Task.Run(() =>
                    {
                        if (res != null)
                        {
                            for (int i = 0; i < res.Y.cols; i++)
                            {
                                LineCharts charts = new LineCharts("频率/Hz");
                                charts.XValues = res.X.data;
                                charts.YValues = MatrixXd.GetColList(res.Y, i);
                                charts.BoxWidth = 300;
                                Guid guid = Guid.NewGuid();
                                charts.GUID = guid.ToString();
                                charts.FileGUID = fileguid;
                                charts.XTime = data.X.data;
                                charts.Name = ChartsList[i].Name;

                                PlotModel model = new PlotModel() { Title = charts.Name };
                                model.TitlePadding = -10;
                                model.PlotMargins = new OxyThickness(0);    // 外边距
                                model.Padding = new OxyThickness(0);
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
                                    AbsoluteMinimum = charts.XValues[0],
                                    AbsoluteMaximum = charts.XValues[charts.XValues.Count - 1]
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

                                RectangleAnnotation rect = new RectangleAnnotation
                                {
                                    MinimumX = 0,
                                    MaximumX = charts.XValues[charts.XValues.Count / 4],
                                    MinimumY = -charts.YValues.Max(n => Math.Abs(n)),
                                    MaximumY = charts.YValues.Max(n => Math.Abs(n)),
                                    Fill = OxyColor.FromArgb(100, 51, 102, 153) // 半透明红色
                                };


                                if (ff == "FLYBH")
                                {
                                    rect.Fill = OxyColor.FromArgb(100, 51, 102, 153);
                                }
                                else
                                {
                                    rect.Fill = OxyColor.FromArgb(0, 51, 102, 153);
                                }


                                charts.rect = rect;

                                model.Axes.Add(xAxis);
                                model.Axes.Add(yAxis);
                                model.Series.Add(series);
                                model.Annotations.Add(rect);
                                charts.SeriesModel = model;
                                charts.PlotHeight = 200;

                                datalist.Add(charts);
                            }
                            PYChartsList = datalist;
                        }
                    });

                }
            }

        }

        private SJJQResult TimeIntercept()
        {
            List<List<double>> data = new List<List<double>>();
            if (ChartsList.Count == 0)
            {
                return null; ;
            }
            var citem = ChartsList[0];
            double minx = citem.rect.MinimumX;
            double maxx = citem.rect.MaximumX;
            if (citem.rect.MaximumX < citem.rect.MinimumX)
            {
                minx = citem.rect.MaximumX;
                maxx = citem.rect.MinimumX;
            }


            if (minx == maxx)
            {
              
                minx = citem.XValues[0];
                maxx = citem.XValues[citem.XValues.Count - 1];
                foreach (var item in ChartsList)
                {
                    item.rect.MinimumX = minx;
                    item.rect.MaximumX = maxx;
                    item.SeriesModel.InvalidatePlot(false);
                }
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
                    if (item.XValues[i] >= minx && item.XValues[i] <= maxx)
                    {
                        if (j == 0)
                        {
                            time.data.Add(item.XValues[i]);
                        }
                        drow.Add(item.YValues[i]);
                    }
                    else if (item.XValues[i] > maxx)
                    {
                        break;
                    }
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

        private void FreChartsFullScreen_KeyUp(object sender, KeyEventArgs e)
        {
            List<Border> b2 = Common.FindChildList<Border>(this.ChartsBox1, "yborder");
            foreach (var item in b2)
            {
                item.IsHitTestVisible = true;
            }
        }

        private void FreChartsFullScreen_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyboardDevice.IsKeyDown(Key.LeftCtrl) || e.KeyboardDevice.IsKeyDown(Key.RightCtrl))
            {
                List<Border> b2 = Common.FindChildList<Border>(this.ChartsBox1, "yborder");
                foreach (var item in b2)
                {
                    item.IsHitTestVisible = false;
                }
            }
        }


        public event PropertyChangedEventHandler PropertyChanged;
        protected virtual void OnPropertyChanged(string propertyName)
        {
            if (PropertyChanged != null)
            {
                PropertyChanged.Invoke(this, new PropertyChangedEventArgs(propertyName));

            }
        }


        private bool _isDragging = false;
        private double _clickX;
        private bool _isYDDragging = false;
        private bool _isLeft = false;
        private bool _isRight = false;


        private Point _mPoint;
        private bool _mClick = false;

        private DateTime _mTime;
        private void PlotView_PreviewMouseUp(object sender, MouseButtonEventArgs e)
        {
            if (e.ChangedButton == MouseButton.Middle)
            {
                // 中键被按下的处理逻辑
                _mClick = false;
            }
        }

        private void PlotView_PreviewMouseDown(object sender, MouseButtonEventArgs e)
        {
            if (e.ChangedButton == MouseButton.Middle && IsCtrl)
            {
                // 中键被按下的处理逻辑
                var mousePosition = e.GetPosition((IInputElement)sender);
                _mPoint = mousePosition;
                _mClick = true;
                _mTime = DateTime.Now;
            }
        }
        private void mainChart_MouseRightButtonDown(object sender, MouseButtonEventArgs e)
        {
            e.Handled = true;
            _mTime = DateTime.Now;
            if (IsCtrl)
            {
                _isYDDragging = true;
                var mousePosition = e.GetPosition((IInputElement)sender);
                var plotView = (PlotView)sender;

                // 将屏幕坐标转换为图表坐标
                var axisX = plotView.Model.Axes[0]; // 获取 X 轴
                var xValue = axisX.InverseTransform(mousePosition.X);
                _clickX = xValue;
            }
            else
            {
                var mousePosition = e.GetPosition((IInputElement)sender);
                var plotView = (PlotView)sender;

                // 将屏幕坐标转换为图表坐标
                var axisX = plotView.Model.Axes[0]; // 获取 X 轴
                var xValue = axisX.InverseTransform(mousePosition.X);
                _clickX = xValue;
                double minx = ChartsList[0].rect.MinimumX;
                double maxx = ChartsList[0].rect.MaximumX;

                if (minx != maxx)
                {

                    var minpoint = axisX.Transform(minx);
                    var maxpoint = axisX.Transform(maxx);
                    if (Math.Abs(minpoint - mousePosition.X) < 5)
                    {
                        _isLeft = true;

                    }
                    else if (Math.Abs(maxpoint - mousePosition.X) < 5)
                    {
                        _isRight = true;
                    }
                    else
                    {
                        _isDragging = true;
                    }
                }
                else
                {
                    _isDragging = true;
                }
            }
        }

        private void mainChart_MouseMove(object sender, MouseEventArgs e)
        {
            e.Handled = true;
            var mousePosition1 = e.GetPosition((IInputElement)sender);
            var plotView1 = (PlotView)sender;
            // 将屏幕坐标转换为图表坐标
            var axisX1 = plotView1.Model.Axes[0]; // 获取 X 轴
            var xValue1 = axisX1.InverseTransform(mousePosition1.X);
            double minx1 = ChartsList[0].rect.MinimumX;
            double maxx1 = ChartsList[0].rect.MaximumX;

            if (minx1 != maxx1)
            {
                var minpoint1 = axisX1.Transform(minx1);
                var maxpoint1 = axisX1.Transform(maxx1);
                if (Math.Abs(minpoint1 - mousePosition1.X) < 5 && !IsCtrl)
                {
                    System.Windows.Input.Cursor newCursor = System.Windows.Input.Cursors.SizeWE;
                    // 设置新的鼠标光标
                    System.Windows.Input.Mouse.SetCursor(newCursor);
                }
                else if (Math.Abs(maxpoint1 - mousePosition1.X) < 5&&!IsCtrl)
                {
                    System.Windows.Input.Cursor newCursor = System.Windows.Input.Cursors.SizeWE;
                    // 设置新的鼠标光标
                    System.Windows.Input.Mouse.SetCursor(newCursor);
                }
            }
            if (_mTime == null)
            {
                _mTime = DateTime.Now;
            }
            TimeSpan timeDifference = DateTime.Now - _mTime;
            double millisecondsDifference = timeDifference.TotalMilliseconds;
            if (millisecondsDifference < 50)
            {
                return;
            }
            if (_isDragging || _isLeft || _isRight)
            {

                var mousePosition = e.GetPosition((IInputElement)sender);
                var plotView = (PlotView)sender;
                // 将屏幕坐标转换为图表坐标
                var axisX = plotView.Model.Axes[0]; // 获取 X 轴
                var xValue = axisX.InverseTransform(mousePosition.X);
                if (_isDragging)
                {
                    foreach (var item in ChartsList)
                    {
                        item.rect.MinimumX = _clickX;
                        item.rect.MaximumX = xValue;
                        plotView.InvalidatePlot(false);
                    }
                }
                else if (_isLeft)
                {
                    foreach (var item in ChartsList)
                    {
                        item.rect.MinimumX = xValue;
                        item.rect.MaximumX = item.rect.MaximumX;
                        plotView.InvalidatePlot(false);
                    }
                }
                else if (_isRight)
                {
                    foreach (var item in ChartsList)
                    {

                        item.rect.MinimumX = item.rect.MinimumX;
                        item.rect.MaximumX = xValue;
                        plotView.InvalidatePlot(false);
                    }
                }
                _mTime = DateTime.Now;

            }
            if (_isYDDragging)
            {
                var mousePosition = e.GetPosition((IInputElement)sender);
                var plotView = (PlotView)sender;

                // 将屏幕坐标转换为图表坐标
                var axisX = plotView.Model.Axes[0]; // 获取 X 轴

                var xValue = axisX.InverseTransform(mousePosition.X);

                var xf = xValue - _clickX;

                foreach (var item in ChartsList)
                {
                    item.rect.MinimumX = item.rect.MinimumX + xf;
                    item.rect.MaximumX = item.rect.MaximumX + xf;
                    plotView.InvalidatePlot(false);
                }
                _clickX = xValue;
                _mTime = DateTime.Now;
            }

            if (_mClick && IsCtrl)
            {
                Point mousePosition = e.GetPosition((IInputElement)sender);

                foreach (var item in ChartsList)
                {
                    item.SeriesModel.DefaultXAxis.Pan(mousePosition.X - _mPoint.X);
                    item.SeriesModel.InvalidatePlot(false);
                }
                _mPoint = mousePosition;
                _mTime = DateTime.Now;


            }
        }

        private void mainChart_PreviewMouseRightButtonUp(object sender, MouseButtonEventArgs e)
        {
            e.Handled = true;
            if (_isDragging || _isLeft || _isRight)
            {
                var mousePosition = e.GetPosition((IInputElement)sender);
                var plotView = (PlotView)sender;

                // 将屏幕坐标转换为图表坐标
                var axisX = plotView.Model.Axes[0]; // 获取 X 轴
                var xValue = axisX.InverseTransform(mousePosition.X);
                if (_isDragging)
                {
                    foreach (var item in ChartsList)
                    {

                        item.rect.MinimumX = _clickX;
                        item.rect.MaximumX = xValue;
                        item.SeriesModel.InvalidatePlot(false);
                    }
                }
                else if (_isLeft)
                {
                    foreach (var item in ChartsList)
                    {

                        item.rect.MinimumX = xValue;
                        item.rect.MaximumX = item.rect.MaximumX;
                        item.SeriesModel.InvalidatePlot(false);
                    }
                }
                else if (_isRight)
                {
                    foreach (var item in ChartsList)
                    {

                        item.rect.MinimumX = item.rect.MinimumX;
                        item.rect.MaximumX = xValue;
                        item.SeriesModel.InvalidatePlot(false);
                    }
                }
                LoadPLCharts();

            }
            if (_isYDDragging)
            {
                var mousePosition = e.GetPosition((IInputElement)sender);
                var plotView = (PlotView)sender;

                // 将屏幕坐标转换为图表坐标
                var axisX = plotView.Model.Axes[0]; // 获取 X 轴

                var xValue = axisX.InverseTransform(mousePosition.X);

                var xf = xValue - _clickX;


                foreach (var item in ChartsList)
                {
                    item.rect.MinimumX = item.rect.MinimumX + xf;
                    item.rect.MaximumX = item.rect.MaximumX + xf;
                    item.SeriesModel.InvalidatePlot(false);
                }
                LoadPLCharts();
            }
            _isYDDragging = false;
            _isDragging = false;
            _isLeft = false;
            _isRight = false;
        }


        private bool _isDragging1 = false;
        private double _clickX1;
        private void mainChart_MouseRightButtonDown1(object sender, MouseButtonEventArgs e)
        {
            e.Handled = true;
            if (IsCtrl)
            {
                _isYDDragging1 = true;
                var mousePosition = e.GetPosition((IInputElement)sender);
                var plotView = (PlotView)sender;

                // 将屏幕坐标转换为图表坐标
                var axisX = plotView.Model.Axes[0]; // 获取 X 轴
                var xValue = axisX.InverseTransform(mousePosition.X);
                _clickX1 = xValue;
            }
            else
            {
                var mousePosition = e.GetPosition((IInputElement)sender);
                var plotView = (PlotView)sender;

                // 将屏幕坐标转换为图表坐标
                var axisX = plotView.Model.Axes[0]; // 获取 X 轴
                var xValue = axisX.InverseTransform(mousePosition.X);
                _clickX1 = xValue;
                double minx = PYChartsList[0].rect.MinimumX;
                double maxx = PYChartsList[0].rect.MaximumX;

                if (minx != maxx)
                {

                    var minpoint = axisX.Transform(minx);
                    var maxpoint = axisX.Transform(maxx);
                    if (Math.Abs(minpoint - mousePosition.X) < 5)
                    {
                        _isLeft1 = true;

                    }
                    else if (Math.Abs(maxpoint - mousePosition.X) < 5)
                    {
                        _isRight1 = true;
                    }
                    else
                    {
                        _isDragging1 = true;
                    }
                }
                else
                {
                    _isDragging1 = true;
                }
            }
        }

        private void mainChart_MouseMove1(object sender, MouseEventArgs e)
        {
            e.Handled = true;
            if (_mTime == null)
            {
                _mTime = DateTime.Now;
            }
            TimeSpan timeDifference = DateTime.Now - _mTime;
            double millisecondsDifference = timeDifference.TotalMilliseconds;
            if (millisecondsDifference < 50)
            {
                return;
            }
            if (_isDragging1 || _isLeft1 || _isRight1)
            {
                var mousePosition = e.GetPosition((IInputElement)sender);
                var plotView = (PlotView)sender;

                // 将屏幕坐标转换为图表坐标
                var axisX = plotView.Model.Axes[0]; // 获取 X 轴
                var xValue = axisX.InverseTransform(mousePosition.X);
                if (_isDragging1)
                {
                    foreach (var item in PYChartsList)
                    {

                        item.rect.MinimumX = _clickX;
                        item.rect.MaximumX = xValue;
                        plotView.InvalidatePlot(false);
                    }
                }
                else if (_isLeft1)
                {
                    foreach (var item in PYChartsList)
                    {

                        item.rect.MinimumX = xValue;
                        item.rect.MaximumX = item.rect.MaximumX;
                        plotView.InvalidatePlot(false);
                    }
                }
                else if (_isRight1)
                {
                    foreach (var item in PYChartsList)
                    {

                        item.rect.MinimumX = item.rect.MinimumX;
                        item.rect.MaximumX = xValue;
                        plotView.InvalidatePlot(false);
                    }
                }

            }
            if (_isYDDragging1)
            {
                var mousePosition = e.GetPosition((IInputElement)sender);
                var plotView = (PlotView)sender;

                // 将屏幕坐标转换为图表坐标
                var axisX = plotView.Model.Axes[0]; // 获取 X 轴

                var xValue = axisX.InverseTransform(mousePosition.X);

                var xf = xValue - _clickX1;


                _clickX1 = xValue;
                foreach (var item in PYChartsList)
                {
                    item.rect.MinimumX = item.rect.MinimumX + xf;
                    item.rect.MaximumX = item.rect.MaximumX + xf;
                    plotView.InvalidatePlot(false);
                }
            }
            if (_mClick1 && IsCtrl)
            {
                Point mousePosition = e.GetPosition((IInputElement)sender);

                foreach (var item in PYChartsList)
                {
                    item.SeriesModel.DefaultXAxis.Pan(mousePosition.X - _mPoint1.X);
                    item.SeriesModel.InvalidatePlot(false);
                }
                _mPoint1 = mousePosition;
                _mTime = DateTime.Now;
            }
        }

        private void mainChart_PreviewMouseRightButtonUp1(object sender, MouseButtonEventArgs e)
        {
            e.Handled = true;
            if (_isDragging1 || _isLeft1 || _isRight1)
            {
                var mousePosition = e.GetPosition((IInputElement)sender);
                var plotView = (PlotView)sender;

                // 将屏幕坐标转换为图表坐标
                var axisX = plotView.Model.Axes[0]; // 获取 X 轴
                var xValue = axisX.InverseTransform(mousePosition.X);
                if (_isDragging1)
                {
                    foreach (var item in PYChartsList)
                    {

                        item.rect.MinimumX = _clickX;
                        item.rect.MaximumX = xValue;
                        item.SeriesModel.InvalidatePlot(false);
                    }
                }
                else if (_isLeft1)
                {
                    foreach (var item in PYChartsList)
                    {

                        item.rect.MinimumX = xValue;
                        item.rect.MaximumX = item.rect.MaximumX;
                        item.SeriesModel.InvalidatePlot(false);
                    }
                }
                else if (_isRight1)
                {
                    foreach (var item in PYChartsList)
                    {

                        item.rect.MinimumX = item.rect.MinimumX;
                        item.rect.MaximumX = xValue;
                        item.SeriesModel.InvalidatePlot(false);
                    }
                }

            }
            if (_isYDDragging1)
            {
                var mousePosition = e.GetPosition((IInputElement)sender);
                var plotView = (PlotView)sender;

                // 将屏幕坐标转换为图表坐标
                var axisX = plotView.Model.Axes[0]; // 获取 X 轴

                var xValue = axisX.InverseTransform(mousePosition.X);

                var xf = xValue - _clickX1;


                _clickX1 = xValue;
                foreach (var item in PYChartsList)
                {
                    item.rect.MinimumX = item.rect.MinimumX + xf;
                    item.rect.MaximumX = item.rect.MaximumX + xf;
                    item.SeriesModel.InvalidatePlot(false);
                }
            }
            _isDragging1 = false;
            _isYDDragging1 = false;
            _isLeft1 = false;
            _isRight1 = false;
        }

        private bool _isYDDragging1 = false;
        private bool _isLeft1 = false;
        private bool _isRight1 = false;


        private void mainChart_MouseLeave(object sender, MouseEventArgs e)
        {
            if (_isDragging)
            {
                var mousePosition = e.GetPosition((IInputElement)sender);
                var plotView = (PlotView)sender;

                // 将屏幕坐标转换为图表坐标
                var axisX = plotView.Model.Axes[0]; // 获取 X 轴
                var xValue = axisX.InverseTransform(mousePosition.X);

                foreach (var item in ChartsList)
                {
                    item.rect.MinimumX = _clickX;
                    item.rect.MaximumX = xValue;
                    item.SeriesModel.InvalidatePlot(false);
                }
                LoadPLCharts();
            }
            _isDragging = false;
            _isYDDragging = false;
        }
        private void mainChart_MouseLeave1(object sender, MouseEventArgs e)
        {
            if (_isDragging1)
            {
                var mousePosition = e.GetPosition((IInputElement)sender);
                var plotView = (PlotView)sender;

                // 将屏幕坐标转换为图表坐标
                var axisX = plotView.Model.Axes[0]; // 获取 X 轴
                var xValue = axisX.InverseTransform(mousePosition.X);

                foreach (var item in PYChartsList)
                {
                    item.rect.MinimumX = _clickX1;
                    item.rect.MaximumX = xValue;
                    item.SeriesModel.InvalidatePlot(false);
                }
            }
            _isDragging1 = false;
            _isYDDragging1 = false;
        }

        private async void RadioButton_Checked(object sender, RoutedEventArgs e)
        {
            string ff = Common.GetRadioButtonValue(Options_FF, "Options_FF");
            if (string.IsNullOrEmpty(ff))
            {
                return;
            }
            if (PYChartsList == null || PYChartsList.Count == 0)
            {
                return;
            }
            if (ff == "FLYBH")
            {
                foreach (var item in PYChartsList)
                {
                    item.rect.Fill = OxyColor.FromArgb(100, 51, 102, 153);
                    item.SeriesModel.InvalidatePlot(false);
                }
                this.commit_btn.Content = "时域+频域截取";
            }
            else if (ff == "BFMTFJ")
            {
                foreach (var item in PYChartsList)
                {
                    item.rect.Fill = OxyColor.FromArgb(0, 51, 102, 153);
                    item.SeriesModel.InvalidatePlot(false);
                }
                this.commit_btn.Content = "时域+变分截取";
            }
            else
            {
                foreach (var item in PYChartsList)
                {
                    item.rect.Fill = OxyColor.FromArgb(0, 51, 102, 153);
                    item.SeriesModel.InvalidatePlot(false);
                }
                this.commit_btn.Content = "时域截取";
            }



        }


        private void Button_Click_FD(object sender, RoutedEventArgs e)
        {
            if (ChartsList.Count == 0)
            {
                return;
            }
            foreach (var item in ChartsList)
            {
                item.PlotHeight = item.PlotHeight + 50;
            }
            //double cwidth = this.ChartsBox.ActualWidth;
            //double vwidth = this.scrollview.ActualWidth;
            //if (cwidth / vwidth < 10)
            //{
            //    this.ChartsBox.Width = cwidth * 1.5;
            //}
        }
        private void Button_Click_SX(object sender, RoutedEventArgs e)
        {
            if (ChartsList.Count == 0)
            {
                return;
            }
            foreach (var item in ChartsList)
            {
                if (item.PlotHeight - 50 >= 200)
                {
                    item.PlotHeight = item.PlotHeight - 50;
                }
                else
                {
                    item.PlotHeight = 200;
                }


            }

            //double swidth = this.scrollview.ActualWidth;
            //double cwidth = this.ChartsBox.ActualWidth;
            //double nwidth = cwidth / 1.5;
            //if (nwidth < swidth)
            //{
            //    nwidth = swidth;
            //}
            //this.ChartsBox.Width = nwidth;

        }

        private void Button_Click_FD1(object sender, RoutedEventArgs e)
        {
            if (PYChartsList.Count > 0)
            {
                //double cwidth = this.ChartsBox1.ActualWidth;
                //double vwidth = this.scrollview.ActualWidth;
                //if (cwidth / vwidth < 10)
                //{
                //    this.ChartsBox1.Width = cwidth * 1.5;
                //}
                foreach (var item in PYChartsList)
                {
                    item.PlotHeight = item.PlotHeight + 50;
                }

            }

        }
        private void Button_Click_SX1(object sender, RoutedEventArgs e)
        {
            if (PYChartsList.Count == 0)
            {
                return;
            }
            //double swidth = this.scrollview1.ActualWidth;
            //double cwidth = this.ChartsBox1.ActualWidth;
            //double nwidth = cwidth / 1.5;
            //if (nwidth < swidth)
            //{
            //    nwidth = swidth;
            //}
            //this.ChartsBox1.Width = nwidth;
            foreach (var item in PYChartsList)
            {
                if (item.PlotHeight - 50 >= 200)
                {
                    item.PlotHeight = item.PlotHeight - 50;
                }
                else
                {
                    item.PlotHeight = 200;
                }


            }
        }


        private MatrixXcd FreeJQ(MatrixXcd PyData, VectorXd XData)
        {
            if (PYChartsList.Count == 0)
            {
                throw new Exception("没有找到频域数据");
            }
            LineCharts citem = PYChartsList[0];
            double minX = citem.rect.MinimumX;
            double maxX = citem.rect.MaximumX;
            if (citem.rect.MinimumX > citem.rect.MaximumX)
            {
                minX = citem.rect.MaximumX;
                maxX = citem.rect.MinimumX;
            }
            if (minX == maxX)
            {
                throw new Exception("未截取频域数据");
            }
            MatrixXcd xcd = new MatrixXcd();
            List<Plural> nullp = new List<Plural>();
            for (int i = 0; i < PyData.cols; i++)
            {
                nullp.Add(new Plural() { real = 0, imag = 0 });
            }
            List<List<Plural>> alldata = new List<List<Plural>>();

            List<List<Plural>> jqdata = new List<List<Plural>>();
            for (int i = 0; i < XData.size; i++)
            {
                if (XData.data[i] >= minX && XData.data[i] <= maxX)
                {
                    jqdata.Add(PyData.data[i]);
                }
                else
                {
                    jqdata.Add(nullp);
                }
            }
            alldata.AddRange(jqdata);
            jqdata.Reverse();
            alldata.AddRange(jqdata);
            xcd.data = alldata;


            return xcd;
        }

        private async void Button_Click_QX(object sender, RoutedEventArgs e)
        {
            this.Close();
        }


        private async void Button_Click_Sure(object sender, RoutedEventArgs e)
        {
            string value = Common.GetRadioButtonValue(this.Options_FF, "Options_FF");
            if (string.IsNullOrEmpty(value))
            {
                return;
            }
            Common.ShowLoading();
            if (ChartsList.Count > 0)
            {

                for (int i = SDatas.Count - 1; i >= 0; i--)
                {
                    if (!SDatas[i].IsChecked)
                    {
                        SDatas.Remove(SDatas[i]);
                    }
                }
                string fileguid = ChartsList[0].FileGUID;

                SJJQResult data = TimeIntercept();
                if (value == "FLYBH")
                {
                    if (data != null && PYChartsList.Count > 0)
                    {
                        FFTResult res = await Common.FFT(data.Y, FileData.SampleRate);
                        MatrixXcd xcd = FreeJQ(res.PYData, res.X);
                        for (int i = 0; i < xcd.cols; i++)
                        {
                            List<Plural> pdata = MatrixXcd.GetColList(xcd, i);

                            List<double> ydata = Common.IFFT(pdata);

                            MatrixXd xd = new MatrixXd();
                            xd.data = new List<List<double>>();
                            xd.data.Add(data.X.data);
                            xd.data.Add(ydata);
                            SDatas[i].Data = MatrixXd.RowsColsSwap(xd);
                        }
                        DataCommon.EditSensorDataJQ(fileguid);
                    }
                    else
                    {
                        throw new Exception("没有获取到截取数据");
                    }
                }
                else if (value == "BFMTFJ")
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
                                SDatas[i].Data = MatrixXd.RowsColsSwap(xd);
                            }
                        }
                    }
                }
                else
                {
                    for (int i = 0; i < data.Y.cols; i++)
                    {

                        MatrixXd xd = new MatrixXd();
                        xd.data = new List<List<double>>();
                        xd.data.Add(data.X.data);
                        xd.data.Add(MatrixXd.GetColList(data.Y, i));
                        SDatas[i].Data = MatrixXd.RowsColsSwap(xd);
                    }
                }
            }
            Common.CloseLoading();
            IsCommit = true;
            this.Close();
        }


        private void CheckBox_Click_XZCGQ(object sender, RoutedEventArgs e)
        {
            AddCharts();
        }
        public Point ydPosition { get; set; }
        public bool IsydBar = false;
        private void ydBar_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            Border element = (Border)sender;
            Point newPoint = e.GetPosition(null);
            ydPosition = newPoint;
            IsydBar = true;
            element.CaptureMouse();
        }

        private void ydBar_MouseMove(object sender, MouseEventArgs e)
        {
            Border element = (Border)sender;
            if (IsydBar)
            {
                double syh = syts.ActualHeight;
                double pyh = pyts.ActualHeight;
                double syTh = sytitleV.ActualHeight;
                double pyTh = ydBar.ActualHeight;
                double allH = allView.ActualHeight;
                double btnh = btnV.ActualHeight;
                Point newPoint = e.GetPosition(null);
                double effh = newPoint.Y - ydPosition.Y;
                ydPosition = newPoint;
                double nsyh = syh + effh;
                if (nsyh <= 20)
                {
                    nsyh = 20;
                }
                if (nsyh > allH - syTh - pyTh - btnh - 20)
                {
                    nsyh = allH - syTh - pyTh - btnh - 20;
                }
                syts.Height = new GridLength(nsyh);
                pyts.Height = new GridLength(allH - syTh - pyTh - nsyh - btnh); ;
            }
        }

        private void ydBar_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            Border element = (Border)sender;
            IsydBar = false;
            element.ReleaseMouseCapture();
        }

        private void PlotView_MouseWheel(object sender, MouseWheelEventArgs e)
        {

            if (IsCtrl)
            {
                e.Handled = true;
                var mousePosition = e.GetPosition((IInputElement)sender);
                var plotView = (PlotView)sender;

                // 将屏幕坐标转换为图表坐标
                var axisX = plotView.Model.Axes[0]; // 获取 X 轴
                var xValue = axisX.InverseTransform(mousePosition.X);
                foreach (var item in ChartsList)
                {
                    item.SeriesModel.DefaultXAxis.IsZoomEnabled = true;
                    if (e.Delta < 0)
                    {
                        item.SeriesModel.DefaultXAxis.ZoomAt(0.9, xValue);
                    }
                    else
                    {
                        item.SeriesModel.DefaultXAxis.ZoomAt(1.1, xValue);
                    }

                    item.SeriesModel.InvalidatePlot(false);
                }
            }
            else
            {

            }
        }

        private void scrollview_PreviewMouseWheel(object sender, MouseWheelEventArgs e)
        {
            if (IsCtrl)
            {
                e.Handled = true;
            }

        }

        private Point _mPoint1;
        private bool _mClick1 = false;

        private void PlotView_PreviewMouseUp1(object sender, MouseButtonEventArgs e)
        {
            if (e.ChangedButton == MouseButton.Middle)
            {
                // 中键被按下的处理逻辑
                _mClick1 = false;
            }
        }

        private void PlotView_PreviewMouseDown1(object sender, MouseButtonEventArgs e)
        {
            if (e.ChangedButton == MouseButton.Middle && IsCtrl)
            {
                // 中键被按下的处理逻辑
                var mousePosition = e.GetPosition((IInputElement)sender);
                _mPoint1 = mousePosition;
                _mClick1 = true;
                _mTime = DateTime.Now;
            }
        }

        private void PlotView_MouseWheel1(object sender, MouseWheelEventArgs e)
        {

            if (IsCtrl)
            {
                e.Handled = true;
                var mousePosition = e.GetPosition((IInputElement)sender);
                var plotView = (PlotView)sender;

                // 将屏幕坐标转换为图表坐标
                var axisX = plotView.Model.Axes[0]; // 获取 X 轴
                var xValue = axisX.InverseTransform(mousePosition.X);
                foreach (var item in PYChartsList)
                {
                    item.SeriesModel.DefaultXAxis.IsZoomEnabled = true;
                    if (e.Delta < 0)
                    {
                        item.SeriesModel.DefaultXAxis.ZoomAt(0.9, xValue);
                    }
                    else
                    {
                        item.SeriesModel.DefaultXAxis.ZoomAt(1.1, xValue);
                    }

                    item.SeriesModel.InvalidatePlot(false);
                }
            }
            else
            {

            }
        }
    }
}
