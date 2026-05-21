
using OxyPlot.Wpf;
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

namespace win_app.Windows
{
    /// <summary>
    /// TimeChartsFullScreen.xaml 的交互逻辑
    /// </summary>
    public partial class TimeChartsFullScreen : Window, INotifyPropertyChanged
    {
        public ObservableCollection<LineCharts> _chartslist { get; set; }
        public ObservableCollection<LineCharts> ChartsList
        {
            get { return _chartslist; }
            set { _chartslist = value; OnPropertyChanged(nameof(ChartsList)); }
        }
        public double Scale { get; set; }
        public double YWidth { get; set; }
        public TimeChartsFullScreen(ObservableCollection<LineCharts> chartsList, double ywidth)
        {
            InitializeComponent();
            ChartsList = new ObservableCollection<LineCharts>();
            foreach(var item in chartsList)
            {
                ChartsList.Add(item.Clone());
            }
            this.DataContext = this;
            YWidth = ywidth;
            this.KeyDown += TimeChartsFullScreen_KeyDown;
            this.KeyUp += TimeChartsFullScreen_KeyUp;
        }

        private void TimeChartsFullScreen_KeyUp(object sender, KeyEventArgs e)
        {
            List<Border> b = Common.FindChildList<Border>(this.ChartsBox, "yborder");
            foreach (var item in b)
            {
                item.IsHitTestVisible = true;
            }
        }

        private void TimeChartsFullScreen_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyboardDevice.IsKeyDown(Key.LeftCtrl) || e.KeyboardDevice.IsKeyDown(Key.RightCtrl))
            {
                List<Border> b = Common.FindChildList<Border>(this.ChartsBox, "yborder");
                foreach (var item in b)
                {
                    item.IsHitTestVisible = false;
                }
            }
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            var citem = ChartsList[0];
            double boxwidth = ChartsBox.ActualWidth;
            Scale = YWidth / boxwidth;
            for (int i = 0; i < ChartsList.Count; i++)
            {
                ChartsList[i].BoxLeft = ChartsList[i].BoxLeft / Scale;
                ChartsList[i].BoxWidth = ChartsList[i].BoxWidth / Scale;
            }
        }

        private void Window_Closed(object sender, EventArgs e)
        {
            for (int i = 0; i < ChartsList.Count; i++)
            {
                ChartsList[i].BoxLeft = ChartsList[i].BoxLeft * Scale;
                ChartsList[i].BoxWidth = ChartsList[i].BoxWidth * Scale;
            }
        }

        #region 黄框移动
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
                        //element.CaptureMouse();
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

                }

            }
            else
            {
                lastClickTime = DateTime.Now; // record the time of this click
            }

            foreach (LineCharts item in ChartsList)
            {
                if (item.FileGUID == guid)
                {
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
        private void resizeBorder_MouseDown(object sender, MouseButtonEventArgs e)
        {
            Border element = (Border)sender;
            var guid = element.Tag?.ToString();
            foreach (LineCharts item in ChartsList)
            {
                if (item.FileGUID == guid)
                {
                    item.ClickPosition = e.GetPosition(null);
                    item.IsResizing = true;
                }

            }
        }
        private void resizeBorder_MouseUp(object sender, MouseButtonEventArgs e)
        {
            Border element = (Border)sender;
            var guid = element.Tag?.ToString();
            foreach (LineCharts item in ChartsList)
            {
                if (item.FileGUID == guid)
                {
                    item.ClickPosition = e.GetPosition(null);
                    item.IsResizing = false;
                    element.ReleaseMouseCapture();
                }

            }
        }
        private void resizeBorder_MouseMove(object sender, MouseEventArgs e)
        {

            Border element = (Border)sender;
            var guid = element.Tag?.ToString();
            foreach (LineCharts item in ChartsList)
            {
                if (item.FileGUID == guid && item.IsResizing)
                {
                    Point newPoint = e.GetPosition(null);
                    double deltaX = newPoint.X - item.ClickPosition.X;
                    item.BoxWidth += deltaX;

                    double left = item.BoxLeft;
                    double cwidth = this.ChartsBox.ActualWidth;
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


    }
}
