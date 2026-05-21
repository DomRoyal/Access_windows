
using OxyPlot;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Media.TextFormatting;
using System.Windows.Navigation;
using System.Windows.Shapes;
using win_app.Model;
using OxyPlot.Series;
using OxyPlot.Axes;
using System.IO;
using MathNet.Numerics.LinearAlgebra;
using MathNet.Numerics.LinearAlgebra.Double;
using MathNet.Numerics.LinearAlgebra.Factorization;
using System.ComponentModel;
using OxyPlot.Wpf;
using OxyPlot.Annotations;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TaskbarClock;
using Newtonsoft.Json.Linq;
using SX.Data;
using System.Reflection;
using static System.Windows.Forms.LinkLabel;
using static System.Net.WebRequestMethods;
namespace win_app.Windows
{


    /// <summary>
    /// CreateStep3.xaml 的交互逻辑
    /// </summary>
    public partial class CreateStep2 : Page, INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;
        protected virtual void OnPropertyChanged(string propertyName)
        {
            if (PropertyChanged != null)
            {
                PropertyChanged.Invoke(this, new PropertyChangedEventArgs(propertyName));

            }
        }

        public List<XYResult> _ResultList { get; set; }

        public List<XYResult> ResultList
        {
            get { return _ResultList; }
            set
            {
                _ResultList = value; OnPropertyChanged(nameof(ResultList));
            }
        }
        private bool IsCtrl { get; set; }

        public RectangleAnnotation rect { get; set; }


        public CreateStep2()
        {
            InitializeComponent();
            this.DataContext = this;
            ResultList = new List<XYResult>();


            if (!string.IsNullOrEmpty(ProjectInfo.Project.GUID))
            {
                LoadPageInfo();
            }
            this.KeyDown += CreateStep2_KeyDown;
            this.KeyUp += CreateStep2_KeyUp;
        }

        private void CreateStep2_KeyUp(object sender, KeyEventArgs e)
        {
            IsCtrl = false;

            if (this.datachart.Model != null && this.datachart.Model.DefaultXAxis != null)
            {
                this.datachart.Model.DefaultXAxis.IsZoomEnabled = false;
                this.datachart.Model.DefaultXAxis.IsPanEnabled = false;
            }
        }

        private void CreateStep2_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyboardDevice.IsKeyDown(Key.LeftCtrl) || e.KeyboardDevice.IsKeyDown(Key.RightCtrl))
            {
                IsCtrl = true;
                if (this.datachart.Model != null && this.datachart.Model.DefaultXAxis != null)
                {
                    this.datachart.Model.DefaultXAxis.IsZoomEnabled = true;
                    this.datachart.Model.DefaultXAxis.IsPanEnabled = true;
                }

            }
        }

        public void LoadPageInfo()
        {

            TreeViewItem selectedNode = (TreeViewItem)treeView.SelectedItem;
            string guid = selectedNode?.Tag?.ToString();
            List<TreeViewItem> tree = Common.LoadSensorDataTreeView(guid);
            treeView.ItemsSource = tree;
            if (selectedNode != null)
            {
                //treeView.Sele= selectedNode;
            }

        }
        private void Button_Click_Next(object sender, RoutedEventArgs e)
        {

            if (MainW.ManWindow.frame3.Content == null)
            {
                CreateStep3 a = new CreateStep3();
                MainW.ManWindow.frame3.Content = a;
            }
            MainW.ManWindow.setBtnSelect("step3btn");
        }

        private void Button_Click_DataHandle(object sender, RoutedEventArgs e)
        {
            string value = Common.GetRadioButtonValue(this.Options_FFXZ, "Options_FFXZ");
            if (value == null)
            {
                return;
            }
            if (value == "ZRJL")
            {

                //  List<VectorXd> res = IFlutter.INExT()
            }
            else
            {

            }

        }

        private MatrixXcd FreeJQ(MatrixXcd PyData, VectorXd XData)
        {


            double minX = rect.MinimumX;
            double maxX = rect.MaximumX;
            if (rect.MinimumX > rect.MaximumX)
            {
                minX = rect.MaximumX;
                maxX = rect.MinimumX;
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

        private void RadioButton_Checked_FFXZ(object sender, RoutedEventArgs e)
        {
            RadioButton radioButton = sender as RadioButton;
            if (radioButton.IsChecked == true && radioButton.Tag != null)
            {
            }

        }

        private async void Button_Click_FX(object sender, RoutedEventArgs e)
        {
            TreeViewItem selectedNode = (TreeViewItem)treeView.SelectedItem;
            string guid = selectedNode?.Tag?.ToString();
            if (string.IsNullOrEmpty(guid))
            {
                MessageBox.Show("请选择处理文件");
                return;
            }




            string fc = Common.GetRadioButtonValue(this.Options_FFXZ, "Options_FFXZ");
            if (fc == null)
            {
                MessageBox.Show("请选择分析方法");
                return;
            }
            SensorData file = DataCommon.GetSensorCSDataByGUID(guid);
            if (file == null)
            {
                MessageBox.Show("没有找到该文件数据");
                return;
            }
            FileInfo f = DataCommon.GetFileInfoByGUID(file.FileGuid);
            if (f == null)
            {
                MessageBox.Show("没有找到该文件数据");
                return;
            }
            string mtsstr = this.txtMTS.Text;
            if (string.IsNullOrEmpty(mtsstr))
            {
                MessageBox.Show("模态数不能为空");
                return;
            }


            string sjcl = Common.GetRadioButtonValue(this.Options_SJCL, "Options_SJCL");
            file.SJCLFF = sjcl;
            if (!string.IsNullOrEmpty(sjcl))
            {
                if (sjcl == "FLYBH")
                {
                    List<double> ds = MatrixXd.GetColList(file.Data, 1);
                    MatrixXd xd = new MatrixXd();
                    xd.data = new List<List<double>>();
                    xd.data.Add(ds);
                    MatrixXd data = MatrixXd.RowsColsSwap(xd);
                    FFTResult res = await Common.FFT(data, f.SampleRate);

                    MatrixXcd xcd = FreeJQ(res.PYData, res.X);
                    for (int i = 0; i < xcd.cols; i++)
                    {
                        List<Plural> pdata = MatrixXcd.GetColList(xcd, i);

                        List<double> ydata = Common.IFFT(pdata);

                        MatrixXd nxd = new MatrixXd();
                        xd.data = new List<List<double>>();
                        xd.data.Add(MatrixXd.GetColList(file.Data, 0));
                        xd.data.Add(ydata);
                        file.Data = MatrixXd.RowsColsSwap(xd);
                    }
                    //DataCommon.EditSensorDataAndData(file);
                }
                else if (sjcl == "BFMTFJ")
                {

                    VMDParm a = new VMDParm();
                    a.ShowDialog();
                    if (!a.IsSure)
                    {
                        return;
                    }

                    VectorXd v1 = new VectorXd();
                    v1.data = MatrixXd.GetColList(file.Data, 1);
                    VectorXd res = await IFlutter.VMD(v1, a.XHDK, a.ZSCC, a.XHMTS, 1, a.SFCS, a.TolCC, a.EpsCC);
                    if (res != null && res.size > 0)
                    {
                        MatrixXd xd = new MatrixXd();
                        xd.data = new List<List<double>>();
                        xd.data.Add(MatrixXd.GetColList(file.Data, 0));
                        xd.data.Add(res.data);
                        file.Data = MatrixXd.RowsColsSwap(xd);
                    }
                }
            }
            string xyfx = Common.GetRadioButtonValue(this.Options_XYFX, "Options_XYFX");
            file.XYFXFF = xyfx;
            file.ProcessingMethod = xyfx;
            if (!string.IsNullOrEmpty(xyfx))
            {
                string sccd = this.txtSCCD.Text;
                if (string.IsNullOrEmpty(sccd))
                {
                    MessageBox.Show("请填写输出数据长度");
                    return;
                }
                file.XYFXSCCD = sccd;
                int cd = int.Parse(sccd);
                if (cd > file.Data.rows - 2)
                {
                    MessageBox.Show("输出长度不能大于" + (file.Data.rows - 2).ToString());
                    return;
                }

                if (xyfx == "ZRJL")
                {
                    MatrixXd res = await IFlutter.NExT(file.Data, cd, f.SampleRate);
                    if (res != null)
                    {
                        file.Data = res;
                        file.IsProcess = true;
                        file.ProcessingMethod = "1";
                    }
                }
                else if (xyfx == "SJJL")
                {
                    MatrixXd res = await IFlutter.RDT(file.Data, cd, f.SampleRate);
                    if (res != null)
                    {
                        file.Data = res;
                        file.IsProcess = true;
                        file.ProcessingMethod = "2";
                    }
                }
            }
            int mts = Convert.ToInt32(mtsstr);
            List<VectorXd> resdata = new List<VectorXd>();
            if (fc == "ITD")
            {
                resdata = await IFlutter.IDT(file.Data, mts, f.SampleRate);
            }
            else if (fc == "JZS")
            {
                resdata = await IFlutter.MP(file.Data, mts, f.SampleRate);
            }
            if (resdata != null && resdata.Count > 0)
            {
                file.ZN = resdata[0];
                file.PL = resdata[1];
                file.MTSBFF = fc;
                file.MTSBMTS = mts;
                DataCommon.EditSensorDataAndData(file);
                if (!string.IsNullOrEmpty(xyfx))
                {
                    DataCommon.EditSensorDataXYFX(file.GUID);
                }
                ProjectInfo.Project.Step = 2;
                DataCommon.EditProject();
                LoadGridAndCharts(file);
            }
            LoadPageInfo();

        }

        private async void LoadGridAndCharts(SensorData sensorData, bool changecolor = false, bool cxfx = false)
        {
            if (sensorData == null)
            {
                return;
            }
            FileInfo fileInfo = DataCommon.GetFileInfoByGUID(sensorData.FileGuid);
            if (sensorData == null)
            {
                return;
            }


            PlotModel model = new PlotModel();

            LineSeries series = new LineSeries();
            series.Color = OxyColors.Red;
            series.StrokeThickness = 1;
            List<OxyPlot.DataPoint> cv = new List<DataPoint>();

            await Task.Run(async () =>
            {
                List<double> ds = MatrixXd.GetColList(sensorData.Data, 1);
                MatrixXd xd = new MatrixXd();
                xd.data = new List<List<double>>();
                xd.data.Add(ds);
                MatrixXd data = MatrixXd.RowsColsSwap(xd);
                FFTResult res = await Common.FFT(data, fileInfo.SampleRate);
                for (int i = 0; i < res.Y.rows; i++)
                {
                    cv.Add(new OxyPlot.DataPoint(res.X.data[i], res.Y.data[i][0]));
                }
            });
            series.ItemsSource = cv;

            var xAxis = new LinearAxis
            {
                Position = OxyPlot.Axes.AxisPosition.Bottom,
                Key = "X",
                Title = "频率/Hz",
                MajorGridlineStyle = LineStyle.Solid,
                MajorGridlineColor = OxyColors.LightGray,
                MinorGridlineStyle = LineStyle.None,
                MinorGridlineColor = OxyColors.LightGray,
                TicklineColor = OxyColors.Blue,
                TextColor = OxyColors.Blue,
                //AxisDistance = -7,
                //AxisTickToLabelDistance = -20,
                IsZoomEnabled = false,
                IsPanEnabled = false,
                AbsoluteMinimum = cv[0].X,
                AbsoluteMaximum = cv[cv.Count - 1].X
            };

            var yAxis = new LinearAxis
            {
                Position = OxyPlot.Axes.AxisPosition.Left,
                //  Title = "Y Axis",
                Key = "Y",
                MajorGridlineStyle = LineStyle.Solid,
                MajorGridlineColor = OxyColors.LightGray,
                MinorGridlineStyle = LineStyle.DashDot,
                MinorGridlineColor = OxyColors.LightGray,
                IsZoomEnabled = false,
                IsPanEnabled = false,
                // Maximum = cv.Max(n => Math.Abs(n.Y)),
                //  Minimum = -20,
                //AxisDistance = -7,
                //AxisTickToLabelDistance = -50,
                Layer = AxisLayer.BelowSeries,
                //MajorStep = Math.Round(_YValues.Max(n => Math.Abs(n)) * 2 / 5, 0),
                TicklineColor = OxyColors.Blue,
                TextColor = OxyColors.Blue,
            };

            rect = new RectangleAnnotation
            {
                MinimumX = 0,
                MaximumX = cv[cv.Count / 4].X,
                MinimumY = -99999999999,
                MaximumY = 99999999999,
                Fill = OxyColor.FromArgb(0, 51, 102, 153) // 半透明红色
            };
            string sjcl = Common.GetRadioButtonValue(this.Options_SJCL, "Options_SJCL");
            if (sjcl == "FLYBH")
            {
                rect.Fill = OxyColor.FromArgb(100, 51, 102, 153);
            }
            if (sensorData.ZN != null && cxfx == false)
            {
                rect.Fill = OxyColor.FromArgb(0, 51, 102, 153);
                this.csview.IsEnabled = false;
                this.btnfx.Visibility = Visibility.Collapsed;
                this.btncxfx.Visibility = Visibility.Visible;
            }
            else
            {
                this.csview.IsEnabled = true; ;
                this.btnfx.Visibility = Visibility.Visible;
                this.btncxfx.Visibility = Visibility.Collapsed;
            }
            model.Annotations.Add(rect);
            model.Axes.Add(xAxis);
            model.Axes.Add(yAxis);
            model.Series.Add(series);
            if (!changecolor)
            {
                ResultList = new List<XYResult>();
            }
            this.allcheck.IsChecked = false;

            if (sensorData.ZN != null && !changecolor && !cxfx)
            {

                for (int i = 0; i < sensorData.ZN.data.Count; i++)
                {
                    XYResult row = new XYResult();
                    row.Title = (i + 1).ToString() + "阶";

                    Seeting plr = DataCommon.GetSeetingByCode("PLRund");
                    Seeting znr = DataCommon.GetSeetingByCode("ZNRund");


                    row.ZN = Math.Round(sensorData.ZN.data[i], int.Parse(znr.Value));
                    row.PL = Math.Round(sensorData.PL.data[i], int.Parse(plr.Value));
                    row.ZNZ = sensorData.ZN.data[i];
                    row.PLZ = sensorData.PL.data[i];
                    row.IsSelect = true;
                    ResultList.Add(row);
                }
                this.allcheck.IsChecked = true;

            }
            this.resultView.Items.Refresh();
            if (sensorData.PL != null && !cxfx)
            {
                for (int i = 0; i < sensorData.PL.data.Count; i++)
                {
                    LineSeries seriesPL = new LineSeries();
                    seriesPL.Title = sensorData.PL.data[i].ToString();
                    seriesPL.Color = OxyColors.Yellow;
                    foreach (var item in ResultList)
                    {
                        if (item.PLZ == sensorData.PL.data[i] && item.IsSelect)
                        {
                            seriesPL.Color = OxyColors.Green;
                        }
                    }
                    seriesPL.StrokeThickness = 3;
                    seriesPL.LineStyle = LineStyle.Dot;

                    List<OxyPlot.DataPoint> cvPL = new List<DataPoint>();
                    cvPL.Add(new DataPoint(sensorData.PL.data[i], 0));
                    cvPL.Add(new DataPoint(sensorData.PL.data[i], cv.Max(n => n.Y)));
                    seriesPL.ItemsSource = cvPL;
                    model.Series.Add(seriesPL);
                }
            }
            datachart.Model = model;

            if (sensorData != null && sensorData.Data != null && sensorData.Data.rows > 0)
            {
                this.labMTSTips.Content = "模态数<=" + (sensorData.Data.rows / 4).ToString("0");

                int n = sensorData.Data.rows;
                this.labCDTS.Content = "<=" + ((int)(((n /2)-2)/20)).ToString();
                this.txtSCCD.Text = ((int)(((n / 2) - 2) / 20)).ToString();
            }
            else
            {
                this.labMTSTips.Content = "";
            }
            if (sensorData != null && sensorData.ZN != null && sensorData.ZN.size > 0)
            {
                Common.SetRadioButtonValue(this.Options_FFXZ, "Options_FFXZ", sensorData.MTSBFF);
                this.txtMTS.Text = sensorData.MTSBMTS.GetValueOrDefault().ToString();
                Common.SetRadioButtonValue(this.Options_SJCL, "Options_SJCL", sensorData.SJCLFF);
                Common.SetRadioButtonValue(this.Options_XYFX, "Options_XYFX", sensorData.XYFXFF);
                this.txtSCCD.Text = sensorData.XYFXSCCD;

            }


        }

        private void Button_Click_Back(object sender, RoutedEventArgs e)
        {
            MainW.ManWindow.setBtnSelect("step1btn");
        }

        private void Button_Click_Save(object sender, RoutedEventArgs e)
        {
            DataCommon.EditProject();
            MessageBox.Show("保存成功");
        }

        private async void treeView_SelectedItemChanged(object sender, RoutedPropertyChangedEventArgs<object> e)
        {
            Common.ShowLoading();
            TreeViewItem selectedNode = (TreeViewItem)treeView.SelectedItem;
            string guid = selectedNode.Tag?.ToString();
            if (selectedNode != null && !string.IsNullOrEmpty(guid))
            {
                SensorData file = DataCommon.GetSensorDataByGUID(guid);

                LoadGridAndCharts(file);

            }
            else
            {
                datachart.Model = null;
            }
            Common.CloseLoading();

        }

        private void CheckBox_CheckedChange(object sender, RoutedEventArgs e)
        {
            //TreeViewItem selectedNode = (TreeViewItem)treeView.SelectedItem;
            //string guid = selectedNode?.Tag?.ToString();
            //if (string.IsNullOrEmpty(guid))
            //{
            //    return;
            //}
            //LoadGridAndCharts(guid, true);
            var line = this.datachart.Model.Series;
            if (line == null)
            {
                return;
            }
            foreach (LineSeries item in line)
            {

                foreach (var item2 in ResultList)
                {
                    if (item2.PLZ.ToString() == item.Title)
                    {
                        if (item2.IsSelect)
                        {
                            item.Color = OxyColors.Green;
                        }
                        else
                        {
                            item.Color = OxyColors.Yellow;

                        }

                    }
                }
            }
            datachart.InvalidatePlot();
        }

        private void blBtn_Click(object sender, RoutedEventArgs e)
        {
            if (ResultList.Count == 0)
            {
                return;
            }
            TreeViewItem selectedNode = (TreeViewItem)treeView.SelectedItem;
            string guid = selectedNode?.Tag?.ToString();
            if (string.IsNullOrEmpty(guid))
            {
                return;
            }
            int i = 0;
            foreach (var item in ResultList)
            {
                if (item.IsSelect)
                {
                    i++;
                }
            }
            MessageBoxResult bl = MessageBox.Show("是否保留" + i + "组数据?", "提示", MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (bl == MessageBoxResult.Yes)
            {
                SensorData sensorData = DataCommon.GetSensorDataByGUID(guid);

                List<double> znd = new List<double>();
                List<double> pld = new List<double>();
                foreach (var item in ResultList)
                {
                    if (item.IsSelect)
                    {
                        znd.Add(item.ZNZ);
                        pld.Add(item.PLZ);
                    }
                }
                sensorData.ZN = new VectorXd();
                sensorData.ZN.data = znd;
                sensorData.PL = new VectorXd();
                sensorData.PL.data = pld;
                DataCommon.EditSensorData(sensorData);
                LoadGridAndCharts(sensorData);
                LoadPageInfo();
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

        private void PlotView_PreviewMouseUp(object sender, MouseButtonEventArgs e)
        {
            if (e.ChangedButton == MouseButton.Middle)
            {
                // 中键被按下的处理逻辑
                _mClick = false;
            }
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

                if (e.Delta < 0)
                {
                    plotView.Model.DefaultXAxis.ZoomAt(0.9, xValue);
                }
                else
                {
                    plotView.Model.DefaultXAxis.ZoomAt(1.1, xValue);
                }
                plotView.Model.InvalidatePlot(false);
            }
            else
            {

            }
        }

        private void mainChart_MouseMove(object sender, MouseEventArgs e)
        {
            e.Handled = true;
            var mousePosition1 = e.GetPosition((IInputElement)sender);
            var plotView1 = (PlotView)sender;
            if (plotView1 == null || plotView1.ActualModel == null)
            {
                return;
            }
            // 将屏幕坐标转换为图表坐标
            var axisX1 = plotView1.ActualModel.Axes[0]; // 获取 X 轴
            var xValue1 = axisX1.InverseTransform(mousePosition1.X);
            double minx1 = rect.MinimumX;
            double maxx1 = rect.MaximumX;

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
                else if (Math.Abs(maxpoint1 - mousePosition1.X) < 5 && !IsCtrl)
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
            if (millisecondsDifference < 20)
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

                    rect.MinimumX = _clickX;
                    rect.MaximumX = xValue;
                    plotView.InvalidatePlot(false);
                }
                else if (_isLeft)
                {

                    rect.MinimumX = xValue;
                    rect.MaximumX = rect.MaximumX;
                    plotView.InvalidatePlot(false);
                }
                else if (_isRight)
                {


                    rect.MinimumX = rect.MinimumX;
                    rect.MaximumX = xValue;
                    plotView.InvalidatePlot(false);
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


                rect.MinimumX = rect.MinimumX + xf;
                rect.MaximumX = rect.MaximumX + xf;
                plotView.InvalidatePlot(false);
                _clickX = xValue;
                _mTime = DateTime.Now;
            }

            if (_mClick && IsCtrl)
            {
                var plotView = (PlotView)sender;
                Point mousePosition = e.GetPosition((IInputElement)sender);


                plotView.Model.DefaultXAxis.Pan(mousePosition.X - _mPoint.X);
                plotView.Model.InvalidatePlot(false);
                _mPoint = mousePosition;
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
                if (plotView == null || plotView.Model == null)
                {
                    return;
                }
                // 将屏幕坐标转换为图表坐标
                var axisX = plotView.Model.Axes[0]; // 获取 X 轴
                var xValue = axisX.InverseTransform(mousePosition.X);
                _clickX = xValue;
            }
            else
            {
                var mousePosition = e.GetPosition((IInputElement)sender);
                var plotView = (PlotView)sender;
                if (plotView == null || plotView.Model == null)
                {
                    return;
                }
                // 将屏幕坐标转换为图表坐标
                var axisX = plotView.Model.Axes[0]; // 获取 X 轴
                var xValue = axisX.InverseTransform(mousePosition.X);
                _clickX = xValue;
                double minx = rect.MinimumX;
                double maxx = rect.MaximumX;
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

        private void mainChart_PreviewMouseRightButtonUp(object sender, MouseButtonEventArgs e)
        {
            e.Handled = true;
            if (_isDragging || _isLeft || _isRight)
            {
                var mousePosition = e.GetPosition((IInputElement)sender);
                var plotView = (PlotView)sender;
                if (plotView == null || plotView.Model == null)
                {
                    return;
                }
                // 将屏幕坐标转换为图表坐标
                var axisX = plotView.Model.Axes[0]; // 获取 X 轴
                var xValue = axisX.InverseTransform(mousePosition.X);
                if (_isDragging)
                {


                    rect.MinimumX = _clickX;
                    rect.MaximumX = xValue;
                    plotView.InvalidatePlot(false);
                }
                else if (_isLeft)
                {


                    rect.MinimumX = xValue;
                    rect.MaximumX = rect.MaximumX;
                    plotView.InvalidatePlot(false);
                }
                else if (_isRight)
                {


                    rect.MinimumX = rect.MinimumX;
                    rect.MaximumX = xValue;
                    plotView.InvalidatePlot(false);
                }

            }
            if (_isYDDragging)
            {
                var mousePosition = e.GetPosition((IInputElement)sender);
                var plotView = (PlotView)sender;
                if (plotView == null || plotView.Model == null)
                {
                    return;
                }
                // 将屏幕坐标转换为图表坐标
                var axisX = plotView.Model.Axes[0]; // 获取 X 轴

                var xValue = axisX.InverseTransform(mousePosition.X);

                var xf = xValue - _clickX;



                rect.MinimumX = rect.MinimumX + xf;
                rect.MaximumX = rect.MaximumX + xf;
                plotView.InvalidatePlot(false);

            }
            _isYDDragging = false;
            _isDragging = false;
            _isLeft = false;
            _isRight = false;
        }

        private void mainChart_MouseLeave(object sender, MouseEventArgs e)
        {
            if (_isDragging)
            {
                var mousePosition = e.GetPosition((IInputElement)sender);
                var plotView = (PlotView)sender;
                if (plotView == null || plotView.Model == null)
                {
                    return;
                }
                // 将屏幕坐标转换为图表坐标
                var axisX = plotView.Model.Axes[0]; // 获取 X 轴
                var xValue = axisX.InverseTransform(mousePosition.X);


                rect.MinimumX = _clickX;
                rect.MaximumX = xValue;
                plotView.InvalidatePlot(false);

            }
            _isDragging = false;
            _isYDDragging = false;
        }

        private string _SJCLValue;

        private void RadioButton_Checked_SJCL(object sender, RoutedEventArgs e)
        {
            e.Handled = true;
            RadioButton radioButton = sender as RadioButton;
            if (radioButton != null && radioButton.IsChecked == true)
            {
                // 如果当前选中的 RadioButton 是同一个，那么取消选中
                if (radioButton.Tag.ToString() == _SJCLValue)
                {
                    radioButton.IsChecked = false;
                    _SJCLValue = null;
                }
                else
                {
                    _SJCLValue = radioButton.Tag.ToString();
                    if (_SJCLValue == "FLYBH")
                    {


                        rect.Fill = OxyColor.FromArgb(100, 51, 102, 153);
                        this.datachart.InvalidatePlot(false);

                    }
                    else
                    {

                        rect.Fill = OxyColor.FromArgb(0, 51, 102, 153);
                        this.datachart.InvalidatePlot(false);

                    }
                }
            }
        }
        private string _XYFXValue;

        private void RadioButton_Checked_XYFX(object sender, RoutedEventArgs e)
        {
            e.Handled = true;
            RadioButton radioButton = sender as RadioButton;
            if (radioButton != null && radioButton.IsChecked == true)
            {
                // 如果当前选中的 RadioButton 是同一个，那么取消选中
                if (radioButton.Tag.ToString() == _XYFXValue)
                {
                    radioButton.IsChecked = false;
                    _XYFXValue = null;
                    this.sccdview.Visibility = Visibility.Collapsed; ;
                }
                else
                {
                    _XYFXValue = radioButton.Tag.ToString();
                    this.sccdview.Visibility = Visibility.Visible;
                }
            }
        }

        private void Button_Click_CXFX(object sender, RoutedEventArgs e)
        {
            TreeViewItem selectedNode = (TreeViewItem)treeView.SelectedItem;
            string guid = selectedNode?.Tag?.ToString();
            if (string.IsNullOrEmpty(guid))
            {
                MessageBox.Show("请选择处理文件");
                return;
            }
            SensorData file = DataCommon.GetSensorCSDataByGUID(guid);
            LoadGridAndCharts(file, false, true);
        }

        private void AllCheck_CheckedChange(object sender, RoutedEventArgs e)
        {
            bool? isc = this.allcheck.IsChecked;

            foreach (var item2 in ResultList)
            {
                item2.IsSelect = isc.GetValueOrDefault();
            }

            var line = this.datachart?.Model?.Series;
            if (line == null)
            {
                return;
            }
            foreach (LineSeries item in line)
            {

                foreach (var item2 in ResultList)
                {
                    if (item2.PLZ.ToString() == item.Title)
                    {
                        if (item2.IsSelect)
                        {
                            item.Color = OxyColors.Green;
                        }
                        else
                        {
                            item.Color = OxyColors.Yellow;

                        }

                    }
                }
            }
            datachart.InvalidatePlot();

        }
    }
}
