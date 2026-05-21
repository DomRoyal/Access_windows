//using LiveCharts;
//using LiveCharts.Wpf;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using static win_app.Windows.CreateStep1;
using System.Windows.Markup;
using System.Windows.Media;
using LiveCharts.Geared;
using OxyPlot;
using OxyPlot.Series;
using OxyPlot.Axes;
using System.Reflection;
using OxyPlot.Annotations;

namespace win_app
{
    [Serializable]
    public class LineCharts(string XTitle = null) : INotifyPropertyChanged
    {

        public List<double> XTime { get; set; }

        private List<double> _XValues { get; set; }

        private List<double> _YValues { get; set; }
        private List<double> _DomainData { get; set; }

        private bool _IsDragging { get; set; }

        private Point _ClickPosition { get; set; }

        private double _BoxLeft { get; set; }

        private double _BoxWidth { get; set; }

        private string _Name { get; set; }



        private bool _IsResizing { get; set; }

        public RectangleAnnotation rect { get; set; }

        public double MinimumX { get; set; }
        public double MaximumX { get; set; }

        public string Name { get { return _Name; } set { _Name = value; OnPropertyChanged(nameof(IsResizing)); } }
        public bool IsResizing { get { return _IsResizing; } set { _IsResizing = value; OnPropertyChanged(nameof(IsResizing)); } }

        private double _PlotHeight { get; set; }
        public double PlotHeight { get { return _PlotHeight; } set { _PlotHeight = value; OnPropertyChanged(nameof(PlotHeight)); } }
        public PlotModel SeriesModel { get; set; }
        //{
        //    get
        //    {
        //        PlotModel model = new PlotModel() { Title = Name };
        //        LineSeries series = new LineSeries() { Title = Name };
        //        series.Color = OxyColors.Red;
        //        series.StrokeThickness = 1;
        //        List<DataPoint> p = new List<DataPoint>();
        //        if (_XValues.Count == _YValues.Count)
        //        {
        //            for (int i = 0; i < _XValues.Count; i++)
        //            {
        //                p.Add(new DataPoint(_XValues[i], _YValues[i]));
        //            }
        //            series.ItemsSource = p;
        //        }
        //        var xAxis = new LinearAxis
        //        {
        //            Position = AxisPosition.Bottom,
        //            Key = "X",
        //            Title = XTitle,
        //            MajorGridlineStyle = LineStyle.Solid,
        //            MajorGridlineColor = OxyColors.LightGray,
        //            MinorGridlineStyle = LineStyle.None,
        //            MinorGridlineColor = OxyColors.LightGray,
        //            IsZoomEnabled = false,
        //            IsPanEnabled = false,
        //            Minimum = _XValues[0],
        //            Maximum = _XValues[_XValues.Count - 1],
        //            TicklineColor = OxyColors.Blue,
        //            TextColor = OxyColors.Blue,
        //        };

        //        var yAxis = new LinearAxis
        //        {
        //            Position = AxisPosition.Left,
        //            //  Title = "Y Axis",
        //            Key = "Y",
        //            MajorGridlineStyle = LineStyle.Solid,
        //            MajorGridlineColor = OxyColors.LightGray,
        //            MinorGridlineStyle = LineStyle.None,
        //            MinorGridlineColor = OxyColors.LightGray,
        //            IsZoomEnabled = false,
        //            IsPanEnabled = false,
        //            Maximum = _YValues.Max(n => Math.Abs(n)),
        //            Minimum = -_YValues.Max(n => Math.Abs(n)),
        //            AxisDistance = -7,
        //            AxisTickToLabelDistance = -70,
        //            Layer = AxisLayer.BelowSeries,
        //            MajorStep = _YValues.Max(n => Math.Abs(n)) * 2 / 5,
        //            TicklineColor = OxyColors.Blue,
        //            TextColor = OxyColors.Blue,
        //        };

        //        RectangleAnnotation rect = new RectangleAnnotation
        //        {
        //            MinimumX = MinimumX,
        //            MaximumX = MaximumX,
        //            MinimumY = -1000,
        //            MaximumY = 1000,
        //            Fill = OxyColor.FromArgb(70, 51, 102, 153) // 半透明红色
        //        };

        //        model.Axes.Add(xAxis);
        //        model.Axes.Add(yAxis);
        //        model.Series.Add(series);
        //        model.Annotations.Add(rect);
        //        return model;
        //    }
        //}
        //public SeriesCollection SeriesCollection
        //{
        //    get {

        //        string thickness = Common.GetConfigValue("ChartsLineThickness");
        //        string xx = Common.GetConfigValue("ChartsLineThickness");

        //        SeriesCollection series = new SeriesCollection();
        //        GearedValues<ChartsModel> cv = new GearedValues<ChartsModel>();
        //        if (_XValues.Count == _YValues.Count)
        //        {
        //            for (int i = 0; i < _XValues.Count; i++)
        //            {
        //                cv.Add(new ChartsModel { X = _XValues[i], Y = _YValues[i] });
        //            }
        //            GLineSeries line = new GLineSeries
        //            {
        //                Values = cv,
        //                PointGeometry = null,
        //                LineSmoothness = 0,
        //                StrokeThickness = double.Parse(thickness),
        //                Stroke = System.Windows.Media.Brushes.Red,
        //               Fill = System.Windows.Media.Brushes.Transparent,
        //                Title = Name
        //            };
        //            if(xx== "虚线")
        //            {
        //                line.StrokeDashArray = new DoubleCollection(new double[] { 4, 4 });
        //            }

        //            series.Add(line);
        //            line = null;
        //            cv =null;
        //        }
        //      return series;

        //    }

        //}


        public List<double> XValues { get { return _XValues; } set { _XValues = value; OnPropertyChanged(nameof(XValues)); OnPropertyChanged(nameof(XValues)); } }

        public List<double> YValues { get { return _YValues; } set { _YValues = value; OnPropertyChanged(nameof(YValues)); OnPropertyChanged(nameof(YValues)); } }
        public List<double> DomainData { get { return _DomainData; } set { _DomainData = value; OnPropertyChanged(nameof(DomainData)); } }

        public bool IsDragging { get { return _IsDragging; } set { _IsDragging = value; OnPropertyChanged(nameof(IsDragging)); } }

        public Point ClickPosition { get { return _ClickPosition; } set { _ClickPosition = value; OnPropertyChanged(nameof(ClickPosition)); } }

        public double BoxLeft { get { return _BoxLeft; } set { _BoxLeft = value; OnPropertyChanged(nameof(BoxLeft)); } }

        public double BoxWidth { get { return _BoxWidth; } set { _BoxWidth = value; OnPropertyChanged(nameof(BoxWidth)); } }


        public string GUID { get; set; }

        // public int FileNO { get; set; }

        public string FileGUID { get; set; }

        public double Scale { get; set; }


        public event PropertyChangedEventHandler PropertyChanged;
        protected virtual void OnPropertyChanged(string propertyName)
        {
            if (PropertyChanged != null)
            {
                PropertyChanged.Invoke(this, new PropertyChangedEventArgs(propertyName));

            }
        }

        public LineCharts Clone()
        {
            return new LineCharts
            {
                XTime = this.XTime,
                Name=this.Name,
                IsResizing=this.IsResizing,
                XValues = this.XValues,
                YValues=this.YValues,
                DomainData = this.DomainData,
                IsDragging=this.IsDragging,
                ClickPosition=this.ClickPosition,
                BoxLeft=this.BoxLeft,
                BoxWidth=this.BoxWidth,
                GUID=this.GUID,
                FileGUID=this.FileGUID,
                Scale=this.Scale
            };
        }

    }

    public class XY
    {
        public double X { get; set; }
        public double Y { get; set; }
    }


}
