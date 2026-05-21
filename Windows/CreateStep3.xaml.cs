using LiveCharts.Wpf;
using LiveCharts;
using Microsoft.Win32;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using LiveCharts.Geared;
using win_app.Model;
using LiveCharts.Configurations;
using static win_app.Windows.CreateStep4;
using System.Collections.ObjectModel;
using System.Windows.Markup;
using System.Threading.Tasks;
using System.Windows.Documents;
using static win_app.Windows.CreateStep1;
using System.Reflection;

namespace win_app.Windows
{
    /// <summary>
    /// CreateStep3.xaml 的交互逻辑
    /// </summary>
    public partial class CreateStep3 : Page, INotifyPropertyChanged
    {
        /// <summary>
        ///CZYD
        /// </summary>
        public List<SensorData> SensorDataList { get; set; }
        //  public List<ModalData> SelectDataList { get; set; }

        private List<ModalData> _modalDataList { get; set; }
        public List<ModalData> ModalDataList
        {
            get { return _modalDataList; }
            set { _modalDataList = value; OnPropertyChanged(nameof(ModalDataList)); }
        }

        private class ChartsModel
        {
            public double X { get; set; }
            public double Y { get; set; }
        }

        public List<ModalData> ZNWTSelectDataList { get; set; }

        private List<ModalData> _znwtModalDataList { get; set; }
        public List<ModalData> ZNWTModalDataList
        {
            get { return _znwtModalDataList; }
            set { _znwtModalDataList = value; OnPropertyChanged(nameof(ZNWTModalDataList)); }
        }

        public int? ZNWTSelectIndex { get; set; }

        public CreateStep3()
        {
            InitializeComponent();

            var mapper = Mappers.Xy<ChartsModel>()
               .X(model => model.X)
               .Y(model => model.Y);
            Charting.For<ChartsModel>(mapper);
            InitPageData();
        }

        private async void InitPageData()
        {
            SensorDataList = new List<SensorData>();

            ModalDataList = new List<ModalData>();

            ZNWTSelectDataList = new List<ModalData>();
            ZNWTModalDataList = new List<ModalData>();

            this.DataContext = this;


            List<ComboBoxItem> itemsNHFF = new List<ComboBoxItem>();
            itemsNHFF.Add(new ComboBoxItem()
            {
                Content = "包线函数方法",
                Tag = 2
            });
            this.cobNHFF.ItemsSource = itemsNHFF;
            this.cobNHFF.SelectedIndex = 0;

            this.cobNHFF_CZYD.ItemsSource = itemsNHFF;
            this.cobNHFF_CZYD.SelectedIndex = 0;


            //单点预测
            List<ComboBoxItem> itemsWJ = new List<ComboBoxItem>();
            List<FileInfo> files = DataCommon.GetFileInfoList();
            foreach (var item in files)
            {
                itemsWJ.Add(new ComboBoxItem()
                {
                    Content = item.Name,
                    Tag = item.GUID
                });
            }
            this.cobDDYCSJWJ.ItemsSource = itemsWJ;
            QDLCharts.AxisX[0].LabelFormatter = value => value.ToString("N4");
            QDLCharts.AxisY[0].LabelFormatter = value => value.ToString("N4");
            DDYCZNCharts.AxisX[0].LabelFormatter = value => value.ToString("N4");
            DDYCZNCharts.AxisY[0].LabelFormatter = value => value.ToString("N4");
            DDYCPLCharts.AxisX[0].LabelFormatter = value => value.ToString("N4");
            DDYCPLCharts.AxisY[0].LabelFormatter = value => value.ToString("N4");
            this.cobMD.ItemsSource = CommonUnit.Density;

            Seeting md = DataCommon.GetSeetingByCode("DensityUnit");
            this.cobMD.Text = md.Value;

            this.cobWD.ItemsSource = CommonUnit.WDUnit;
            Seeting wd = DataCommon.GetSeetingByCode("WDUnit");
            this.cobWD.Text = wd.Value;

            if (ProjectInfo.Project.SYLX == "高速风洞试验")
            {
                this.ddycZNTitle.Title = "动压";
                this.ddycPLTitle.Title = "动压";
                this.czydTitle.Title = "动压";
                this.armaTitle.Title = "动压";
                this.znwtTitle.Title = "动压";
            }
            else
            {
                this.ddycZNTitle.Title = "速度";
                this.ddycPLTitle.Title = "速度";
                this.czydTitle.Title = "速度";
                this.armaTitle.Title = "速度";
                this.znwtTitle.Title = "速度";
            }
            LoadDDYCCharts();
            if (ProjectInfo.Project.SYLX == "高速风洞试验")
            {
                this.WDView.Visibility = Visibility.Visible;
            }
            else
            {
                this.WDView.Visibility = Visibility.Collapsed;
            }

        }

        private void Button_Click_Next(object sender, RoutedEventArgs e)
        {
            MainW.ManWindow.frame1.Navigate(null);
            GC.Collect();
            MainW.ManWindow.setBtnSelect("step4btn");

        }


        private async void RadioButton_Checked(object sender, RoutedEventArgs e)
        {
            string ff = Common.GetRadioButtonValue(Options_FFXZ, "Options_FFXZ");
            if (string.IsNullOrEmpty(ff))
            {
                return;
            }
            this.DDYCF_View.Visibility = Visibility.Collapsed;
            this.CZYD_View.Visibility = Visibility.Collapsed;
            this.ARMA_View.Visibility = Visibility.Collapsed;
            this.ZNWT_View.Visibility = Visibility.Collapsed;
            if (ff == "LBZCYDF" || ff == "ZCYDF")
            {
                //颤振余度
                List<TreeViewItem> tree1 = Common.LoadSensorDataMTTreeView();
                treeView_CZYD.ItemsSource = tree1;
                this.CZYD_View.Visibility = Visibility.Visible;
                ModalDataList = new List<ModalData>();
                this.gridModal.ItemsSource = null;
                LoadCZYDResult();
                LoadCZYDCharts();
                treeView_CZYD_SelectedItemChanged(null, null);
            }
            else if (ff == "ARMA")
            {
                //ARMA
                treeView_ARMA.ItemsSource = Common.LoadSensorDataNoMTTreeView();
                this.ARMA_View.Visibility = Visibility.Visible;
                await LoadARMAResult();
                LoadARMACharts();
            }
            else if (ff == "ZNWTF")
            {
                //阻尼外推
                List<TreeViewItem> tree = Common.LoadSensorDataMTTreeView();
                treeView_ZNWT.ItemsSource = tree;
                this.ZNWT_View.Visibility = Visibility.Visible;
                ZNWTModalDataList = new List<ModalData>();
                LoadZNWTCharts();
            }
            else
            {
                this.DDYCF_View.Visibility = Visibility.Visible;
                LoadDDYCCharts();
            }



        }
        private async void Button_Click_ZDXY(object sender, RoutedEventArgs e)
        {
            try
            {
                if (this.cobDDYCSJWJ.SelectedItem == null)
                {
                    MessageBox.Show("请选择文件序号");
                    return;
                }
                string fileguid = ((ComboBoxItem)cobDDYCSJWJ.SelectedItem)?.Tag.ToString();
                if (string.IsNullOrEmpty(fileguid))
                {
                    MessageBox.Show("请选择文件序号");
                    return;
                }
                string csfile = this.txtCSWJ_DDYC.Text;
                if (string.IsNullOrEmpty(fileguid))
                {
                    throw new Exception("请导入参数文件");
                }

                MatrixXd mtjz = new MatrixXd();
                MatrixXd zljz = new MatrixXd();
                MatrixXd mtpl = new MatrixXd();

                List<DDYCFile> csdatas = await Common.LoadDDYCFileInfo(csfile);
                foreach (var item in csdatas)
                {
                    if (item.Name == "模态矩阵")
                    {
                        mtjz = item.Data;
                    }
                    if (item.Name == "质量矩阵")
                    {
                        zljz = item.Data;
                    }
                    if (item.Name == "模态频率")
                    {
                        mtpl = item.Data;
                    }
                }
                if (mtjz == null || mtjz.rows == 0)
                {
                    throw new Exception("参数文件中未包含模态矩阵数据");
                }
                if (zljz == null || zljz.rows == 0)
                {
                    throw new Exception("参数文件中未包含质量矩阵数据");
                }
                if (mtpl == null || mtpl.rows == 0)
                {
                    throw new Exception("参数文件中未包含模态频率数据");
                }
                if (mtpl.rows > 1)
                {
                    throw new Exception("参数文件中模态频率数据错误");
                }
                if (zljz.rows != zljz.cols)
                {
                    throw new Exception("参数文件中质量矩阵数据错误");
                }
                if (mtjz.cols != zljz.cols)
                {
                    throw new Exception("参数文件中模态矩阵与质量矩阵模态数不对应");
                }
                if (mtjz.cols != mtpl.cols)
                {
                    throw new Exception("参数文件中模态矩阵与模态频率模态数不对应");
                }
                VectorXd pl = new VectorXd();
                pl.data = new List<double>();
                pl.data = mtpl.data[0];

                MatrixXd gdjz = new MatrixXd();
                gdjz.data = new List<List<double>>();
                for (int i = 0; i < zljz.rows; i++)
                {
                    List<double> row = new List<double>();
                    for (int j = 0; j < zljz.cols; j++)
                    {
                        row.Add(zljz.data[i][j] * pl.data[i] * pl.data[i]);
                    }
                    gdjz.data.Add(row);
                }

                int mtjs = mtjz.cols;


                string nazdjss = this.txtNAZDJS.Text;
                if (string.IsNullOrEmpty(nazdjss))
                {
                    MessageBox.Show("请输入na最大延迟阶数");
                    return;
                }
                int nazdjs = Convert.ToInt32(nazdjss);
                string nbzdjss = this.txtNBZDJS.Text;
                if (string.IsNullOrEmpty(nbzdjss))
                {
                    MessageBox.Show("请输入nb最大延迟阶数");
                    return;
                }
                int nbzdjs = Convert.ToInt32(nbzdjss);
                string wcyzs = this.txtWCYZ.Text;
                if (string.IsNullOrEmpty(wcyzs))
                {
                    MessageBox.Show("请输入ARX模型拟合误差阈值");
                    return;
                }
                double wcyz = Convert.ToDouble(wcyzs);


                MatrixXd data = new MatrixXd();

                FileInfo file = DataCommon.GetFileInfoByGUID(fileguid);

                string mdstr = this.txtMD.Text;
                string mddw = this.cobMD.Text;
                double? sd = file.Velocity;

                string mhs = this.txtMHS.Text;

                if (string.IsNullOrEmpty(mhs))
                {
                    MessageBox.Show("请输入马赫数");
                    return;
                }
               
                if (ProjectInfo.Project.SYLX == "高速风洞试验")
                {
                    string wd = this.txtWD.Text;
                    string wddw = this.cobWD.Text;
                    if (string.IsNullOrEmpty(wd))
                    {
                        MessageBox.Show("请输入温度");
                        return;
                    }
                    double wds = double.Parse(wd);
                    if (wddw == "K")
                    {
                        wds = wds - 273.15;
                    }
                    sd = IFlutter.Hswind_MatoV(double.Parse(mhs), wds);
                }
                double? cyl = file.SampleRate;

                List<SensorData> datas = DataCommon.GetSensorDataDataList(fileguid);
                data = Common.MergeSensorData(datas);

                double? md = null;
                if (string.IsNullOrEmpty(mdstr))
                {
                    MessageBox.Show("密度不能为空");
                    return;
                }
                else
                {
                    if (mddw == "g/cm^3")
                    {
                        md = double.Parse(mdstr) * 1000;
                    }
                    else
                    {
                        md = double.Parse(mdstr);
                    }
                }
                file.Density = md;
                file.DensityUnit = mddw;
                if (sd == null)
                {
                    MessageBox.Show("文件的速度不能为空");
                    return;
                }
                if (cyl == null)
                {
                    MessageBox.Show("文件的识别采样率不能为空");
                    return;
                }
                List<MatrixXd> res = await IFlutter.bsxy(data, mtjz, zljz, gdjz, mtjs, nazdjs, nbzdjs, wcyz, md.GetValueOrDefault(), sd.GetValueOrDefault(), cyl.GetValueOrDefault());
                if (res != null && res.Count == 3)
                {
                    if (res[0] == null || res[0].data == null || res[0].cols == 0)
                    {
                        MessageBox.Show("计算失败,无法得到气动力数据,请检查输入参数");
                        return;
                    }
                    if (res[1] == null || res[1].data == null || res[1].cols == 0)
                    {
                        MessageBox.Show("计算失败,拟合误差阈值过小");
                        return;
                    }
                    // QDLSJ = res[0];

                    List<XYJS> xyjs = new List<XYJS>();
                    for (int i = 0; i < res[1].rows; i++)
                    {
                        xyjs.Add(new XYJS { NAJS = res[1].data[i][0], NBJS = res[1].data[i][1], WC = res[2].data[i][0] });
                    }
                    xyjs = xyjs.OrderBy(p => p.WC).ToList(); ;

                    file.QDLSJ = res[0];
                    file.DDYCXYJS = xyjs;
                    DDYCParams p = new DDYCParams();
                    p.NAZDJS = this.txtNAZDJS.Text;
                    p.NBZDJS = this.txtNBZDJS.Text;
                    p.WCYZ = this.txtWCYZ.Text;
                    p.NAJS = this.txtNAYCJS.Text;
                    p.NBJS = this.txtNBYCJS.Text;
                    p.FXBS = this.txtFXBS.Text;
                    p.CSDY = this.txtDY.Text;
                    p.DYZL = this.txtDYZL.Text;
                    p.CSWJPath = this.txtCSWJ_DDYC.Text;
                    p.WD = this.txtWD.Text;
                    p.WDDW = this.cobWD.Text;
                    p.MHS = this.txtMHS.Text;
                    file.DDYCParams = p;
                    DataCommon.EditFileInfo(file);
                    ProjectInfo.Project.Step = 3;
                    DataCommon.EditProject();
                    if (xyjs != null && xyjs.Count > 0)
                    {
                        this.txtNAYCJS.Text = xyjs[0].NAJS.ToString();
                        this.txtNBYCJS.Text = xyjs[0].NBJS.ToString();
                    }
                    LoadDDYCCharts();
                    MessageBox.Show("自动寻优完成");
                }
                else
                {
                    MessageBox.Show("计算失败,请检查输入参数");
                    return;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }


        }
        private void Button_Click_DDYCF(object sender, RoutedEventArgs e)
        {
            //MatrixXd xd = IFlutter.ddyc()
        }

        private void treeView_ZNWT_SelectedItemChanged(object sender, RoutedPropertyChangedEventArgs<object> e)
        {

            TreeViewItem selectedNode = (TreeViewItem)treeView_ZNWT.SelectedItem;
            string guid = selectedNode?.Tag?.ToString();

            if (string.IsNullOrEmpty(guid))
            {
                return;
            }
            SensorData file = DataCommon.GetSensorDataNoDataByGUID(guid);
            if ((file == null))
            {
                return;
            }
            FileInfo fileinfo = DataCommon.GetFileInfoByGUID(file.FileGuid);
            double? sd = fileinfo.Velocity;
            string sddw = fileinfo.VelocityUnit;
            if (file != null && file.ZN != null && file.ZN.size > 0)
            {
                List<ModalData> modals = new List<ModalData>();

                Seeting plr = DataCommon.GetSeetingByCode("PLRund");
                Seeting znr = DataCommon.GetSeetingByCode("ZNRund");

                for (int i = 0; i < file.ZN.size; i++)
                {
                    ModalData mod = new ModalData()
                    {
                        JS = (i + 1),
                        SensorName = file.Name,
                        ZNName = (i + 1) + "阶：" + Math.Round(file.PL.data[i], int.Parse(plr.Value)) + "Hz ，" + Math.Round(file.ZN.data[i], int.Parse(znr.Value)),
                        ZNIsCheck = false,
                        ZNData = file.ZN.data[i],
                        PLData = file.PL.data[i],
                        Velocity = sd,
                        VelocityUnit = sddw,
                        GUID = guid,
                        FileGUID = fileinfo.GUID,
                        FileName = fileinfo.Name
                    };
                    bool bl = false;
                    foreach (var item in ZNWTSelectDataList)
                    {
                        if (item.GUID == file.GUID)
                        {
                            if (item.JS == (i + 1))
                            {
                                mod.ZNIsCheck = item.ZNIsCheck;
                                bl = true;
                            }
                        }
                    }
                    //if (!bl)
                    //{
                    //    if (i == ZNWTSelectIndex)
                    //    {
                    //        mod.ZNIsCheck = true;
                    //    }
                    //}
                    modals.Add(mod);
                }
                ZNWTModalDataList = modals;
            }
            else
            {
                ZNWTModalDataList = new List<ModalData>();
            }
        }
        private void treeView_CZYD_SelectedItemChanged(object sender, RoutedPropertyChangedEventArgs<object> e)
        {
            string ff = Common.GetRadioButtonValue(Options_FFXZ, "Options_FFXZ");
            if (string.IsNullOrEmpty(ff))
            {
                return;
            }
            if (ff != "LBZCYDF" && ff != "ZCYDF")
            {
                return;
            }

            TreeViewItem selectedNode = (TreeViewItem)treeView_CZYD.SelectedItem;
            string guid = selectedNode?.Tag?.ToString();
            if (string.IsNullOrEmpty(guid))
            {
                return;
            }
            SensorData sensor = DataCommon.GetSensorDataNoDataByGUID(guid);
            if (sensor == null)
            {
                return;
            }
            string fileguid = sensor.FileGuid;
            FileInfo file = DataCommon.GetFileInfoByGUID(fileguid);
            List<ModalData> SelectDataList = new List<ModalData>();

            if (ff == "LBZCYDF" && file.LBCZYDSelectDataList != null)
            {
                SelectDataList = file.LBCZYDSelectDataList;
            }
            if (ff == "ZCYDF" && file.CZYDSelectDataList != null)
            {
                SelectDataList = file.CZYDSelectDataList;
            }


            ModalDataList = new List<ModalData>();
            if (file != null && sensor.ZN != null && sensor.ZN.size > 0)
            {
                List<ModalData> modals = new List<ModalData>();
                Seeting plr = DataCommon.GetSeetingByCode("PLRund");
                Seeting znr = DataCommon.GetSeetingByCode("ZNRund");

                for (int i = 0; i < sensor.ZN.size; i++)
                {
                    ModalData mod = new ModalData()
                    {
                        JS = (i + 1),
                        SensorName = sensor.Name,
                        ZNName = (i + 1) + "阶：" + Math.Round( sensor.PL.data[i],int.Parse(plr.Value)) + "Hz ， " + Math.Round( sensor.ZN.data[i],int.Parse(znr.Value)),
                        ZNIsCheck = false,
                        ZNData = sensor.ZN.data[i],
                        PLName = (i + 1) + "阶频率",
                        PLIsCheck = false,
                        PLData = sensor.PL.data[i],
                        GUID = sensor.GUID,
                        FileName = file.Name
                    };
                    foreach (var item in SelectDataList)
                    {
                        if (item.GUID == sensor.GUID)
                        {
                            if (item.JS == (i + 1))
                            {
                                mod.ZNIsCheck = item.ZNIsCheck;
                            }
                        }
                    }
                    modals.Add(mod);

                }
                ModalDataList = modals;
            }
            if (ff == "LBZCYDF")
            {
                this.gridModal.ItemsSource = file.LBCZYDSelectDataList;
            }
            if (ff == "ZCYDF")
            {
                this.gridModal.ItemsSource = file.CZYDSelectDataList;
            }
            this.gridModal.Items.Refresh();


        }
        public event PropertyChangedEventHandler PropertyChanged;
        protected virtual void OnPropertyChanged(string propertyName)
        {
            if (PropertyChanged != null)
            {
                PropertyChanged.Invoke(this, new PropertyChangedEventArgs(propertyName));

            }
        }

        private void Button_Click_FH(object sender, RoutedEventArgs e)
        {
            // this.NavigationService.GoBack();
            // CreateStep2 a = new CreateStep2(FileList);
            //  this.NavigationService.Navigate(a);
            MainW.ManWindow.setBtnSelect("step2btn");
        }

        private void Button_Click_XZMT(object sender, RoutedEventArgs e)
        {
            string ff = Common.GetRadioButtonValue(Options_FFXZ, "Options_FFXZ");
            if (string.IsNullOrEmpty(ff))
            {
                return;
            }
            if (ff != "LBZCYDF" && ff != "ZCYDF")
            {
                return;
            }


            TreeViewItem selectedNode = (TreeViewItem)treeView_CZYD.SelectedItem;
            string guid = selectedNode?.Tag?.ToString();
            if (string.IsNullOrEmpty(guid))
            {
                return;
            }
            SensorData sensor = DataCommon.GetSensorDataNoDataByGUID(guid);
            FileInfo file = DataCommon.GetFileInfoByGUID(sensor.FileGuid);
            List<ModalData> SelectDataList = new List<ModalData>();

            if (ff == "LBZCYDF" && file.LBCZYDSelectDataList != null)
            {
                SelectDataList = file.LBCZYDSelectDataList;
            }
            if (ff == "ZCYDF" && file.CZYDSelectDataList != null)
            {
                SelectDataList = file.CZYDSelectDataList;
            }

            //foreach (var item in ModalDataList)
            //{
            //    if (item.ZNIsCheck || item.PLIsCheck)
            //    {
            //        if (!item.ZNIsCheck || !item.PLIsCheck)
            //        {
            //            MessageBox.Show("阻尼和频率只能成对选择");
            //            return;
            //        }
            //    }
            //}
            List<ModalData> newselect = new List<ModalData>();
            foreach (var item in SelectDataList)
            {
                newselect.Add(item);
            }

            if (ModalDataList.Count > 0)
            {
                for (int i = newselect.Count - 1; i >= 0; i--)
                {
                    if (newselect[i].GUID == guid)
                    {
                        newselect.Remove(newselect[i]);
                    }
                }
            }

            foreach (var item in ModalDataList)
            {
                if (item.ZNIsCheck)
                {
                    ModalData data = Common.CopyData<ModalData>(item);
                    //if (!data.ZNIsCheck)
                    //{
                    //    data.ZNData = null;
                    //    data.ZNName = null;
                    //    data.PLData = null;
                    //    data.PLName = null;
                    //}
                    newselect.Add(data);
                }
            }
            if (newselect.Count > 2)
            {
                MessageBox.Show("最多只能选择两组模态数据");
                return;
            }
            SelectDataList = newselect;

            if (ff == "LBZCYDF")
            {
                file.LBCZYDSelectDataList = SelectDataList;
            }
            if (ff == "ZCYDF")
            {
                file.CZYDSelectDataList = SelectDataList;
            }
            DataCommon.EditFileInfo(file);
            ProjectInfo.Project.Step = 3;
            DataCommon.EditProject();
            this.gridModal.ItemsSource = SelectDataList;
            this.gridModal.Items.Refresh();
            if (SelectDataList.Count == 2)
            {
                Button_Click_FXSJ(null, null);
            }

        }
        private void Button_Click_ZNWTXZMT(object sender, RoutedEventArgs e)
        {
            if (ZNWTModalDataList.Count > 0)
            {
                TreeViewItem selectedNode = (TreeViewItem)treeView_ZNWT.SelectedItem;
                string guid = selectedNode?.Tag?.ToString();
                SensorData sensor = DataCommon.GetSensorDataNoDataByGUID(guid);
                if (sensor == null)
                {
                    return;
                }
                FileInfo file = DataCommon.GetFileInfoByGUID(sensor.FileGuid);

                double? sd = file.Velocity;

                for (int i = ZNWTSelectDataList.Count - 1; i >= 0; i--)
                {
                    if (ZNWTSelectDataList[i].Velocity == sd)
                    {
                        MessageBoxResult bl = MessageBox.Show("该速度已选择模态，是否替换？", "提示", MessageBoxButton.YesNo, MessageBoxImage.Question);
                        if (bl != MessageBoxResult.Yes)
                        {
                            return;
                        }
                        ZNWTSelectDataList.Remove(ZNWTSelectDataList[i]);
                    }
                }
                for (int i = ZNWTSelectDataList.Count - 1; i >= 0; i--)
                {
                    if (ZNWTSelectDataList[i].GUID == guid)
                    {
                        ZNWTSelectDataList.Remove(ZNWTSelectDataList[i]);
                    }
                }




            }
            for (int i = 0; i < ZNWTModalDataList.Count; i++)
            {
                var item = ZNWTModalDataList[i];
                if (item.ZNIsCheck)
                {
                    ModalData data = Common.CopyData<ModalData>(item);
                    ZNWTSelectDataList.Add(data);
                    ZNWTSelectIndex = i;
                }
            }
            ZNWTSelectDataList = ZNWTSelectDataList.OrderBy(p => p.Velocity).ToList(); ;
            this.gridZNWTModal.ItemsSource = ZNWTSelectDataList;
            this.gridZNWTModal.Items.Refresh();


            if (ZNWTSelectDataList.Count > 0)
            {
                double max = Math.Ceiling(ZNWTSelectDataList.Max(n => n.Velocity.GetValueOrDefault())) + 5;
                double min = Math.Ceiling(ZNWTSelectDataList.Min(n => n.Velocity.GetValueOrDefault())) - 5;
                if (min < 0)
                {
                    min = 0;
                }
                this.txtHZBKS.Text = min.ToString();
                this.txtHZBJS.Text = max.ToString();
                if (this.txtCZSD.Text.ToString() == "1" && ZNWTSelectDataList.Count > 2)
                {
                    Button_Click_FXSJ(null, null);
                }
                if (this.txtCZSD.Text.ToString() == "3" && ZNWTSelectDataList.Count > 4)
                {
                    Button_Click_FXSJ(null, null);
                }
            }
        }

        private async void Button_Click_FXSJ(object sender, RoutedEventArgs e)
        {
            try
            {
                string ff = Common.GetRadioButtonValue(Options_FFXZ, "Options_FFXZ");
                if (string.IsNullOrEmpty(ff))
                {
                    MessageBox.Show("请选择分析方法");
                    return;
                }
                if (ff == "LBZCYDF" || ff == "ZCYDF")
                {

                    TreeViewItem selectedNode = (TreeViewItem)treeView_CZYD.SelectedItem;
                    string guid = selectedNode?.Tag?.ToString();

                    if (string.IsNullOrEmpty(guid))
                    {
                        return;
                    }
                    SensorData sensor = DataCommon.GetSensorDataByGUID(guid);
                    FileInfo file = DataCommon.GetFileInfoByGUID(sensor.FileGuid);

                    List<ModalData> SelectDataList = new List<ModalData>();

                    if (ff == "LBZCYDF" && file.LBCZYDSelectDataList != null)
                    {
                        SelectDataList = file.LBCZYDSelectDataList;
                    }
                    if (ff == "ZCYDF" && file.CZYDSelectDataList != null)
                    {
                        SelectDataList = file.CZYDSelectDataList;
                    }


                    double? zn1 = null;
                    double? pl1 = null;
                    double? zn2 = null;
                    double? pl2 = null;
                    foreach (var item in SelectDataList)
                    {
                        if (item.ZNData != null && zn1 == null)
                        {
                            zn1 = item.ZNData;
                        }
                        else
                        {
                            if (item.ZNData != null && zn2 == null)
                            {
                                zn2 = item.ZNData;
                            }
                        }
                        if (item.PLData != null && pl1 == null)
                        {
                            pl1 = item.PLData;
                        }
                        else
                        {
                            if (item.PLData != null && pl2 == null)
                            {
                                pl2 = item.PLData;
                            }
                        }

                    }
                    if (zn1 == null || zn2 == null || pl1 == null || pl2 == null)
                    {
                        MessageBox.Show("请选择两组模态数据");
                        return;
                    }
                    double? res = null;
                    if (ff == "LBZCYDF")
                    {
                        res = await IFlutter.DTFM(pl1.GetValueOrDefault(), zn1.GetValueOrDefault(), pl2.GetValueOrDefault(), zn2.GetValueOrDefault());
                        file.LBCZYDVelocity = res;
                        DataCommon.EditFileInfo(file);
                        ProjectInfo.Project.Step = 3;
                        DataCommon.EditProject();
                        LoadCZYDResult(true);
                    }
                    else
                    {
                        res = await IFlutter.CZYD(pl1.GetValueOrDefault(), zn1.GetValueOrDefault(), pl2.GetValueOrDefault(), zn2.GetValueOrDefault());
                        file.CZYDVelocity = res;
                        DataCommon.EditFileInfo(file);
                        ProjectInfo.Project.Step = 3;
                        DataCommon.EditProject();
                        LoadCZYDResult(true);
                    }

                }
                if (ff == "ARMA")
                {
                    string najsstr = this.txtNAJS.Text;
                    if (string.IsNullOrEmpty(najsstr))
                    {
                        MessageBox.Show("请输入na延迟阶数");
                        return;
                    }
                    string nbjsstr = this.txtNBJS.Text;
                    if (string.IsNullOrEmpty(nbjsstr))
                    {
                        MessageBox.Show("请输入nb延迟阶数");
                        return;
                    }

                    int najs = Convert.ToInt32(najsstr);
                    int nbjs = Convert.ToInt32(nbjsstr);


                    MatrixXd xdjlsj = new MatrixXd();
                    xdjlsj.data = new List<List<double>>();

                    TreeViewItem selectedNode = (TreeViewItem)treeView_ARMA.SelectedItem;
                    string guid = selectedNode?.Tag?.ToString();

                    if (string.IsNullOrEmpty(guid))
                    {
                        MessageBox.Show("请选择数据文件");
                        return;
                    }
                    SensorData sensor = DataCommon.GetSensorDataByGUID(guid);

                    FileInfo file = DataCommon.GetFileInfoByGUID(sensor.FileGuid);

                    List<OnAnalysis> css = await LoadARMAResultData();
                    foreach (var item in css)
                    {
                        if (item.Velocity == file.Velocity)
                        {
                            MessageBoxResult bl = MessageBox.Show("该速度已分析过颤振参数，是否替换？", "提示", MessageBoxButton.YesNo, MessageBoxImage.Question);
                            if (bl != MessageBoxResult.Yes)
                            {
                                return;
                            }
                        }
                    }

                    if (file.Velocity.GetValueOrDefault() == 0)
                    {
                        MessageBox.Show("请设置该文件速度");
                        return;
                    }
                    //List<SensorData> sensors = DataCommon.GetSensorDataDataList(fileguid);

                    //MatrixXd data = Common.MergeSensorData(sensors);

                    MatrixXd data = new MatrixXd();
                    data.data = new List<List<double>>();
                    List<double> d = MatrixXd.GetColList(sensor.Data, 1);
                    data.data.Add(d);
                    MatrixXd ndata = MatrixXd.RowsColsSwap(data);
                    double? res = await IFlutter.Flutterpara(ndata, najs, nbjs);
                    if (res.HasValue)
                    {
                        //FileInfo file = DataCommon.GetFileInfoByGUID(fileguid);
                        List<SensorData> files = DataCommon.GetSensorDataAllDataList();
                        foreach (var item in files)
                        {
                            FileInfo f = DataCommon.GetFileInfoByGUID(item.FileGuid);
                            if (f.Velocity == file.Velocity)
                            {
                                item.ARMAVelocity = null;
                                item.ARMAParams = null;
                                DataCommon.EditSensorData(item);
                            }

                        }
                        sensor.ARMAVelocity = res;
                        ARMAParams aRMAP = new ARMAParams();
                        aRMAP.NAJS = this.txtNAJS.Text;
                        aRMAP.NBJS = this.txtNBJS.Text;
                        sensor.ARMAParams = aRMAP;
                        DataCommon.EditSensorData(sensor);
                        ProjectInfo.Project.Step = 3;
                        DataCommon.EditProject();
                        await LoadARMAResult(true);
                    }
                }
                if (ff == "ZNWTF")
                {
                    string czsdStr = this.txtCZSD.Text;
                    if (string.IsNullOrEmpty(czsdStr))
                    {
                        MessageBox.Show("请输入拟合阶数");
                        return;
                    }
                    string hzbsStr = this.txtHZBKS.Text;
                    if (string.IsNullOrEmpty(hzbsStr))
                    {
                        MessageBox.Show("请输入横坐标最小值");
                        return;
                    }
                    string hzbeStr = this.txtHZBJS.Text;
                    if (string.IsNullOrEmpty(hzbeStr))
                    {
                        MessageBox.Show("请输入横坐标最大值");
                        return;
                    }
                    int nhjs = Convert.ToInt32(czsdStr);
                    double hzbs = Convert.ToDouble(hzbsStr);
                    double hzbe = Convert.ToDouble(hzbeStr);
                    MatrixXd xd = new MatrixXd();
                    xd.data = new List<List<double>>();
                    foreach (var item in ZNWTSelectDataList)
                    {
                        List<double> row = new List<double>();
                        row.Add(item.Velocity.GetValueOrDefault());
                        row.Add(item.ZNData.GetValueOrDefault());
                        xd.data.Add(row);
                    }
                    if (xd.rows == 0)
                    {
                        MessageBox.Show("请选择模态阻尼");
                        return;
                    }
                    ZNWTResult result = await IFlutter.Damping_extrapolation(2, nhjs, hzbs, hzbe, xd);
                    if (result != null)
                    {
                        ProjectInfo.Project.ZNWT = JsonConvert.SerializeObject(result);

                        ProjectInfo.Project.ZNWTParams = ZNWTSelectDataList;
                        DataCommon.EditProject();

                        LoadZNWTCharts();
                    }
                }
                if (ff == "DDYCF")
                {
                    if (this.cobDDYCSJWJ.SelectedItem == null)
                    {
                        MessageBox.Show("请选择文件");
                        return;
                    }
                    string fileguid = ((ComboBoxItem)cobDDYCSJWJ.SelectedItem)?.Tag.ToString();
                    if (string.IsNullOrEmpty(fileguid))
                    {
                        MessageBox.Show("请选择文件");
                        return;
                    }
                    FileInfo file = DataCommon.GetFileInfoByGUID(fileguid);
                    MatrixXd QDLSJ = file.QDLSJ;


                    if (QDLSJ == null || QDLSJ.rows == 0)
                    {
                        MessageBox.Show("请先进行自动寻优");
                        return;
                    }

                    //string zlsjs = this.txtZLSJ_DDYC.Text;
                    //if (string.IsNullOrEmpty(zlsjs))
                    //{
                    //    MessageBox.Show("请导入质量矩阵");
                    //    return;
                    //}
                    //MatrixXd zlsj = await Common.LoadFileInfo(zlsjs);
                    //if (zlsj == null)
                    //{
                    //    MessageBox.Show("请导入质量矩阵");
                    //    return;
                    //}
                    //string gdsjs = this.txtGDSJ_DDYC.Text;
                    //if (string.IsNullOrEmpty(gdsjs))
                    //{
                    //    MessageBox.Show("请导入刚度矩阵");
                    //    return;
                    //}
                    //MatrixXd gdsj = await Common.LoadFileInfo(gdsjs);
                    //if (gdsj == null)
                    //{
                    //    MessageBox.Show("请导入刚度矩阵");
                    //    return;
                    //}
                    //string mtjzs = this.txtMTJZ_DDYC.Text;
                    //if (string.IsNullOrEmpty(mtjzs))
                    //{
                    //    MessageBox.Show("请导入模态矩阵");
                    //    return;
                    //}

                    //MatrixXd mtjz = await Common.LoadFileInfo(mtjzs);


                    string csfile = this.txtCSWJ_DDYC.Text;
                    if (string.IsNullOrEmpty(fileguid))
                    {
                        throw new Exception("请导入参数文件");
                    }

                    MatrixXd mtjz = new MatrixXd();
                    MatrixXd zljz = new MatrixXd();
                    MatrixXd mtpl = new MatrixXd();

                    List<DDYCFile> csdatas = await Common.LoadDDYCFileInfo(csfile);
                    foreach (var item in csdatas)
                    {
                        if (item.Name == "模态矩阵")
                        {
                            mtjz = item.Data;
                        }
                        if (item.Name == "质量矩阵")
                        {
                            zljz = item.Data;
                        }
                        if (item.Name == "模态频率")
                        {
                            mtpl = item.Data;
                        }
                    }
                    if (mtjz == null || mtjz.rows == 0)
                    {
                        throw new Exception("参数文件中未包含模态矩阵数据");
                    }
                    if (zljz == null || zljz.rows == 0)
                    {
                        throw new Exception("参数文件中未包含质量矩阵数据");
                    }
                    if (mtpl == null || mtpl.rows == 0)
                    {
                        throw new Exception("参数文件中未包含模态频率数据");
                    }
                    if (mtpl.rows > 1)
                    {
                        throw new Exception("参数文件中模态频率数据错误");
                    }
                    if (zljz.rows != zljz.cols)
                    {
                        throw new Exception("参数文件中质量矩阵数据错误");
                    }
                    if (mtjz.cols != zljz.cols)
                    {
                        throw new Exception("参数文件中模态矩阵与质量矩阵模态数不对应");
                    }
                    if (mtjz.cols != mtpl.cols)
                    {
                        throw new Exception("参数文件中模态矩阵与模态频率模态数不对应");
                    }
                    VectorXd pl = new VectorXd();
                    pl.data = new List<double>();
                    pl.data = mtpl.data[0];


                    MatrixXd gdjz = new MatrixXd();
                    gdjz.data = new List<List<double>>();
                    for (int i = 0; i < zljz.rows; i++)
                    {
                        List<double> row = new List<double>();
                        for (int j = 0; j < zljz.cols; j++)
                        {
                            row.Add(zljz.data[i][j] * pl.data[i] * pl.data[i]);
                        }
                        gdjz.data.Add(row);
                    }


                    int mtjs = mtjz.cols;
                    string naycjss = this.txtNAYCJS.Text;
                    if (string.IsNullOrEmpty(naycjss))
                    {
                        MessageBox.Show("请输入na延迟阶数");
                        return;
                    }
                    int naycjs = Convert.ToInt32(naycjss);
                    string nbycjss = this.txtNBYCJS.Text;
                    if (string.IsNullOrEmpty(nbycjss))
                    {
                        MessageBox.Show("请输入nb延迟阶数");
                        return;
                    }
                    int nbycjs = Convert.ToInt32(nbycjss);
                    string fxbss = this.txtFXBS.Text;
                    if (string.IsNullOrEmpty(fxbss))
                    {
                        MessageBox.Show("请输入分析步数");
                        return;
                    }
                    int fxbs = Convert.ToInt32(fxbss);
                    string dys = this.txtDY.Text;
                    if (string.IsNullOrEmpty(dys))
                    {
                        MessageBox.Show("请输入动压");
                        return;
                    }
                    double dy = Convert.ToDouble(dys);
                    string dyzls = this.txtDYZL.Text;
                    if (string.IsNullOrEmpty(dyzls))
                    {
                        MessageBox.Show("请输入动压增量");
                        return;
                    }
                    double dyzl = Convert.ToDouble(dyzls);


                    double? md = file.Density;
                    double? sd = file.Velocity;
                    string mhs = this.txtMHS.Text;

                    if (string.IsNullOrEmpty(mhs))
                    {
                        MessageBox.Show("请输入马赫数");
                        return;
                    }
                  
                  
                    if (ProjectInfo.Project.SYLX == "高速风洞试验")
                    {
                        string wd = this.txtWD.Text;
                        string wddw = this.cobWD.Text;
                      
                        if (string.IsNullOrEmpty(wd))
                        {
                            MessageBox.Show("请输入温度");
                            return;
                        }
                        double wds = double.Parse(wd);
                        if (wddw == "K")
                        {
                            wds = wds - 273.15;
                        }
                        sd = IFlutter.Hswind_MatoV(double.Parse(mhs),wds );
                    }
                    double? cyl = file.SampleRate;


                    string mhstr = this.txtMHS.Text;
                    double? mh = null;

                    if (md == null)
                    {
                        MessageBox.Show("文件的密度为空");
                        return;
                    }
                    if (sd == null)
                    {
                        MessageBox.Show("文件的速度为空");
                        return;
                    }
                    if (cyl == null)
                    {
                        MessageBox.Show("文件的识别采样率为空");
                        return;
                    }
                    if (string.IsNullOrEmpty(mhstr))
                    {
                        MessageBox.Show("马赫数不能为空");
                        return;
                    }
                    else
                    {
                        mh = double.Parse(mhstr);
                    }
                    DDYCResult res = await IFlutter.ddyc(mtjs, naycjs, nbycjs, fxbs, dy, dyzl, md.GetValueOrDefault(), sd.GetValueOrDefault(), mh.GetValueOrDefault(), cyl.GetValueOrDefault(), zljz, gdjz, QDLSJ, pl);
                    if (res != null)
                    {
                        // ProjectInfo.DDYC = JsonConvert.SerializeObject(res);

                        file.DDYCResult = res;
                        DDYCParams p = new DDYCParams();
                        p.NAZDJS = this.txtNAZDJS.Text;
                        p.NBZDJS = this.txtNBZDJS.Text;
                        p.WCYZ = this.txtWCYZ.Text;
                        p.NAJS = this.txtNAYCJS.Text;
                        p.NBJS = this.txtNBYCJS.Text;
                        p.FXBS = this.txtFXBS.Text;
                        p.CSDY = this.txtDY.Text;
                        p.DYZL = this.txtDYZL.Text;
                        p.CSWJPath = this.txtCSWJ_DDYC.Text;
                        p.WD = this.txtWD.Text;
                        p.WDDW=this.cobWD.Text; 
                        p.MHS = this.txtMHS.Text;
                        file.DDYCParams = p;
                        DataCommon.EditFileInfo(file);
                        ProjectInfo.Project.Step = 3;
                        DataCommon.EditProject();
                        LoadDDYCCharts();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }

        private void Button_Click_Save(object sender, RoutedEventArgs e)
        {

            DataCommon.EditProject();
            MessageBox.Show("保存成功");
        }



        private void txtCSWJ_DDYC_PreviewMouseDown(object sender, MouseButtonEventArgs e)
        {
            if (e.LeftButton == MouseButtonState.Pressed)
            {
                OpenFileDialog openFileDialog = Common.SelectFile();
                if (openFileDialog.ShowDialog() == true)
                {
                    this.txtCSWJ_DDYC.Text = openFileDialog.FileName;
                }
            }
        }

        private List<OnAnalysis> LoadCZYDResultData()
        {
            string ff = Common.GetRadioButtonValue(Options_FFXZ, "Options_FFXZ");
            if (string.IsNullOrEmpty(ff))
            {
                return null; ;
            }
            if (ff != "LBZCYDF" && ff != "ZCYDF")
            {
                return null; ;
            }
            List<OnAnalysis> data = new List<OnAnalysis>();
            if (ff == "LBZCYDF")
            {
                List<FileInfo> files = DataCommon.GetFileInfoDataList();
                foreach (var item in files)
                {
                    if (item.LBCZYDVelocity != null)
                    {
                        data.Add(new OnAnalysis
                        {
                            Velocity = item.Velocity.GetValueOrDefault()
                            ,
                            ResultData = item.LBCZYDVelocity.GetValueOrDefault()
                            ,
                            FileGUID = item.GUID
                            ,
                            FileName = item.Name
                        });

                    }

                }
            }
            if (ff == "ZCYDF")
            {
                List<FileInfo> files = DataCommon.GetFileInfoDataList();
                foreach (var item in files)
                {
                    if (item.CZYDVelocity != null)
                    {
                        data.Add(new OnAnalysis
                        {
                            Velocity = item.Velocity.GetValueOrDefault()
                            ,
                            ResultData = item.CZYDVelocity.GetValueOrDefault()
                            ,
                            FileGUID = item.GUID
                            ,
                            FileName = item.Name
                        });

                    }
                }
            }
            return data;
        }

        private async Task<List<OnAnalysis>> LoadARMAResultData()
        {
            List<OnAnalysis> data = new List<OnAnalysis>();
            Common.ShowLoading();
            await Task.Run(() =>
            {
                List<SensorData> files = DataCommon.GetSensorDataAllDataList();
                foreach (var item in files)
                {
                    FileInfo file = DataCommon.GetFileInfoByGUID(item.FileGuid);
                    if (item.ARMAVelocity != null)
                    {
                        data.Add(new OnAnalysis
                        {
                            Velocity = file.Velocity.GetValueOrDefault(),
                            ResultData = item.ARMAVelocity.GetValueOrDefault(),
                            FileGUID = item.GUID,
                            FileName = file.Name,
                            SensorName = item.Name,
                        });

                    }

                }

            });
            Common.CloseLoading();
            return data;
        }

        private List<OnAnalysis> LoadCZYDResult(bool ht = false)
        {
            List<OnAnalysis> data = LoadCZYDResultData();
            data = data.OrderBy(p => p.Velocity).ToList(); ;
            this.CZYDFXJGGrid.ItemsSource = data;
            this.CZYDFXJGGrid.Items.Refresh();

            if (ht && data.Count > 0)
            {
                double max = Math.Ceiling(data.Max(n => n.Velocity)) + 5;
                double min = Math.Ceiling(data.Min(n => n.Velocity)) - 5;
                if (min < 0)
                {
                    min = 0;
                }
                this.txtHZBKS_CZYD.Text = min.ToString();
                this.txtHZBJS_CZYD.Text = max.ToString();
                //if (!string.IsNullOrEmpty(this.txtHZBKS_CZYD.Text) && !string.IsNullOrEmpty(this.txtHZBJS_CZYD.Text))
                //{
                if (this.txtCZSD_CZYD.Text.ToString() == "1" && data.Count > 2)
                {
                    Button_Click_CZYDHT(null, null);
                }
                if (this.txtCZSD_CZYD.Text.ToString() == "3" && data.Count > 4)
                {
                    Button_Click_CZYDHT(null, null);
                }
                // }
            }

            return data;
        }

        private async Task<List<OnAnalysis>> LoadARMAResult(bool ht = false)
        {
            List<OnAnalysis> data = await LoadARMAResultData();
            data = data.OrderBy(p => p.Velocity).ToList(); ;
            this.ARMAFXJGGrid.ItemsSource = data;
            this.ARMAFXJGGrid.Items.Refresh();

            if (ht && data.Count > 0)
            {
                double max = Math.Ceiling(data.Max(n => n.Velocity)) + 5;
                double min = Math.Ceiling(data.Min(n => n.Velocity)) - 5;
                if (min < 0)
                {
                    min = 0;
                }
                this.txtHZBKS_ARMA.Text = min.ToString();
                this.txtHZBJS_ARMA.Text = max.ToString();
                if (this.txtCZSD_ARMA.Text.ToString() == "1" && data.Count > 2)
                {
                    Button_Click_ARMAHT(null, null);
                }
                if (this.txtCZSD_ARMA.Text.ToString() == "3" && data.Count > 4)
                {
                    Button_Click_ARMAHT(null, null);
                }
            }
            return data;
        }

        private async void Button_Click_CZYDHT(object sender, RoutedEventArgs e)
        {
            string ff = Common.GetRadioButtonValue(Options_FFXZ, "Options_FFXZ");
            if (string.IsNullOrEmpty(ff))
            {
                return;
            }
            if (ff != "LBZCYDF" && ff != "ZCYDF")
            {
                return;
            }
            List<OnAnalysis> data = LoadCZYDResultData();

            if (data != null && data.Count > 0)
            {


                if (cobNHFF_CZYD.SelectedItem == null)
                {
                    MessageBox.Show("请选择拟合方法");
                    return;
                }
                string nhffStr = ((ComboBoxItem)cobNHFF_CZYD.SelectedItem)?.Tag.ToString();
                if (string.IsNullOrEmpty(nhffStr))
                {
                    MessageBox.Show("请选择拟合方法");
                    return;
                }

                string nhjsStr = this.txtCZSD_CZYD.Text.ToString();
                if (string.IsNullOrEmpty(nhjsStr))
                {
                    MessageBox.Show("请输入拟合阶数");
                    return;
                }

                string hzbsStr = this.txtHZBKS_CZYD.Text;
                if (string.IsNullOrEmpty(hzbsStr))
                {
                    MessageBox.Show("请输入横坐标最小值");
                    return;
                }
                string hzbeStr = this.txtHZBJS_CZYD.Text;
                if (string.IsNullOrEmpty(hzbeStr))
                {
                    MessageBox.Show("请输入横坐标最大值");
                    return;
                }
                MatrixXd matrixXd = new MatrixXd();
                matrixXd.data = new List<List<double>>();
                foreach (var item in data)
                {
                    List<double> row = new List<double>();
                    row.Add(item.Velocity);
                    row.Add(item.ResultData);
                    matrixXd.data.Add(row);
                }

                int nhff = Convert.ToInt32(nhffStr);
                int nhjs = Convert.ToInt32(nhjsStr);
                double hzbs = Convert.ToDouble(hzbsStr);
                double hzbe = Convert.ToDouble(hzbeStr);

                ZNWTResult result = await IFlutter.Damping_extrapolation(nhff, nhjs, hzbs, hzbe, matrixXd);
                if (result != null)
                {
                    if (ff == "LBZCYDF")
                    {
                        ProjectInfo.Project.LBCZYD = JsonConvert.SerializeObject(result);
                    }
                    else
                    {
                        ProjectInfo.Project.CZYD = JsonConvert.SerializeObject(result);
                    }

                    LoadCZYDCharts();
                }
            }
        }

        private void LoadCZYDCharts()
        {
            CZYDCharts.Series.Clear();
            CZYDCharts.Visibility = Visibility.Collapsed;
            string ff = Common.GetRadioButtonValue(Options_FFXZ, "Options_FFXZ");
            if (string.IsNullOrEmpty(ff))
            {
                return;
            }
            if (ff != "LBZCYDF" && ff != "ZCYDF")
            {
                return;
            }
            ZNWTResult res = null;
            if (ff == "LBZCYDF")
            {
                if (!string.IsNullOrEmpty(ProjectInfo.Project.LBCZYD))
                {
                    res = JsonConvert.DeserializeObject<ZNWTResult>(ProjectInfo.Project.LBCZYD); ;

                }
            }
            else
            {
                if (!string.IsNullOrEmpty(ProjectInfo.Project.CZYD))
                {
                    res = JsonConvert.DeserializeObject<ZNWTResult>(ProjectInfo.Project.CZYD); ;

                }
            }

            if (res != null)
            {
                SeriesCollection series = new SeriesCollection();

                GearedValues<ChartsModel> linev = new GearedValues<ChartsModel>();
                GearedValues<ChartsModel> scatterv = new GearedValues<ChartsModel>();

                GearedValues<ChartsModel> scatterSD = new GearedValues<ChartsModel>();
                scatterSD.Add(new ChartsModel { X = res.Velocity, Y = 0 });
                GScatterSeries scatterS = new GScatterSeries
                {
                    Values = scatterSD,
                    Fill = System.Windows.Media.Brushes.Red,
                    Title = "flutter point"
                };
                series.Add(scatterS);
                scatterSD = null;
                scatterS = null;

                List<FileInfo> files = DataCommon.GetFileInfoDataList();

                if (ff == "LBZCYDF")
                {
                    foreach (var item in files)
                    {
                        if (item.LBCZYDVelocity != null)
                        {
                            scatterv.Add(new ChartsModel { X = item.Velocity.GetValueOrDefault(), Y = item.LBCZYDVelocity.GetValueOrDefault() });

                        }

                    }
                }
                if (ff == "ZCYDF")
                {
                    foreach (var item in files)
                    {
                        if (item.CZYDVelocity != null)
                        {
                            scatterv.Add(new ChartsModel { X = item.Velocity.GetValueOrDefault(), Y = item.CZYDVelocity.GetValueOrDefault() });

                        }
                    }
                }

                GScatterSeries scatter = new GScatterSeries
                {
                    Values = scatterv,
                    Fill = System.Windows.Media.Brushes.Blue,
                    Title = "test result"
                };
                series.Add(scatter);
                scatterv = null;
                scatter = null;


                MatrixXd x = res.ChartsX;
                MatrixXd y = res.ChartsY;
                for (int i = 0; i < x.rows; i++)
                {
                    linev.Add(new ChartsModel() { X = x.data[i][0], Y = y.data[i][0] });
                }
                GLineSeries line = new GLineSeries
                {
                    Values = linev,
                    PointGeometry = null,
                    LineSmoothness = 0,
                    Fill = System.Windows.Media.Brushes.Transparent,
                    Title = "prediction result"
                };
                series.Add(line);
                linev = null;
                line = null;


                this.CZYDCharts.Series = series;



                CZYDCharts.Visibility = Visibility.Visible;

                if (res.Velocity > 0)
                {
                    Seeting sdr = DataCommon.GetSeetingByCode("SDRund");
                    if (ProjectInfo.Project.SYLX == "高速风洞试验")
                    {
                        this.CZYD_CZSD.Content = "颤振动压：" + Math.Round(res.Velocity, int.Parse(sdr.Value)) + "pa";
                    }
                    else
                    {
                        this.CZYD_CZSD.Content = "颤振速度：" + Math.Round(res.Velocity, int.Parse(sdr.Value)) + "m/s";
                    }
                      
                    this.CZYD_CZSD.Visibility = Visibility.Visible;
                }
                else
                {
                    this.CZYD_CZSD.Visibility = Visibility.Collapsed;
                }
            }
            else
            {
                this.CZYD_CZSD.Visibility = Visibility.Collapsed;
            }
        }

        private async void Button_Click_ARMAHT(object sender, RoutedEventArgs e)
        {

            List<OnAnalysis> data = await LoadARMAResultData();

            if (data != null && data.Count > 0)
            {

                string nhjsStr = this.txtCZSD_ARMA.Text.ToString();
                if (string.IsNullOrEmpty(nhjsStr))
                {
                    MessageBox.Show("请输入拟合阶数");
                    return;
                }

                string hzbsStr = this.txtHZBKS_ARMA.Text;
                if (string.IsNullOrEmpty(hzbsStr))
                {
                    MessageBox.Show("请输入横坐标最小值");
                    return;
                }
                string hzbeStr = this.txtHZBJS_ARMA.Text;
                if (string.IsNullOrEmpty(hzbeStr))
                {
                    MessageBox.Show("请输入横坐标最大值");
                    return;
                }
                MatrixXd matrixXd = new MatrixXd();
                matrixXd.data = new List<List<double>>();
                foreach (var item in data)
                {
                    List<double> row = new List<double>();
                    row.Add(item.Velocity);
                    row.Add(item.ResultData);
                    matrixXd.data.Add(row);
                }

                int nhjs = Convert.ToInt32(nhjsStr);
                double hzbs = Convert.ToDouble(hzbsStr);
                double hzbe = Convert.ToDouble(hzbeStr);
                ZNWTResult result = await IFlutter.Damping_extrapolation(2, nhjs, hzbs, hzbe, matrixXd);
                if (result != null)
                {
                    ProjectInfo.Project.ARMA = JsonConvert.SerializeObject(result);
                    ProjectInfo.Project.Step = 3;
                    DataCommon.EditProject();
                    LoadARMACharts();
                }
            }
        }


        private void LoadARMACharts()
        {
            ARMACharts.Series.Clear();
            ARMACharts.Visibility = Visibility.Collapsed;

            ZNWTResult res = null;

            if (!string.IsNullOrEmpty(ProjectInfo.Project.ARMA))
            {
                res = JsonConvert.DeserializeObject<ZNWTResult>(ProjectInfo.Project.ARMA); ;

            }

            if (res != null)
            {
                SeriesCollection series = new SeriesCollection();

                GearedValues<ChartsModel> linev = new GearedValues<ChartsModel>();
                GearedValues<ChartsModel> scatterv = new GearedValues<ChartsModel>();

                GearedValues<ChartsModel> scatterSD = new GearedValues<ChartsModel>();
                scatterSD.Add(new ChartsModel { X = res.Velocity, Y = 0 });
                GScatterSeries scatterS = new GScatterSeries
                {
                    Values = scatterSD,
                    Fill = System.Windows.Media.Brushes.Red,
                    Title = "flutter point"
                };
                series.Add(scatterS);
                scatterSD = null;
                scatterS = null;

                List<SensorData> files = DataCommon.GetSensorDataAllDataList();
                foreach (var item in files)
                {
                    FileInfo file = DataCommon.GetFileInfoByGUID(item.FileGuid);
                    if (item.ARMAVelocity != null)
                    {
                        scatterv.Add(new ChartsModel { X = file.Velocity.GetValueOrDefault(), Y = item.ARMAVelocity.GetValueOrDefault() });

                    }

                }

                GScatterSeries scatter = new GScatterSeries
                {
                    Values = scatterv,
                    Fill = System.Windows.Media.Brushes.Blue,
                    Title = "test result"
                };
                series.Add(scatter);
                scatterv = null;
                scatter = null;

                MatrixXd x = res.ChartsX;
                MatrixXd y = res.ChartsY;
                for (int i = 0; i < x.rows; i++)
                {
                    linev.Add(new ChartsModel() { X = x.data[i][0], Y = y.data[i][0] });
                }
                GLineSeries line = new GLineSeries
                {
                    Values = linev,
                    PointGeometry = null,
                    LineSmoothness = 0,
                    Fill = System.Windows.Media.Brushes.Transparent,
                    Title = "prediction result"
                };
                series.Add(line);
                linev = null;
                line = null;

                //List<FileInfo> fiels = DataCommon.GetFileInfoDataList();
                this.ARMACharts.Series = series;
                ARMACharts.Visibility = Visibility.Visible;
                if (res.Velocity > 0)
                {
                    Seeting sdr = DataCommon.GetSeetingByCode("SDRund");
                    if (ProjectInfo.Project.SYLX == "高速风洞试验")
                    {
                        this.ARMA_CZSD.Content = "颤振动压：" + Math.Round(res.Velocity, int.Parse(sdr.Value)) + "pa";
                    }
                    else {
                        this.ARMA_CZSD.Content = "颤振速度：" + Math.Round(res.Velocity, int.Parse(sdr.Value)) + "m/s";
                    } 
                    this.ARMA_CZSD.Visibility = Visibility.Visible;
                }
                else
                {
                    this.ARMA_CZSD.Visibility = Visibility.Collapsed;
                }
            }
            else
            {
                this.ARMA_CZSD.Visibility = Visibility.Collapsed;
            }
        }


        private void LoadDDYCCharts()
        {

            this.DDYCChartsView.Visibility = Visibility.Collapsed;
            string fileguid = ((ComboBoxItem)cobDDYCSJWJ.SelectedItem)?.Tag.ToString();
            if (string.IsNullOrEmpty(fileguid))
            {
                return;
            }
            this.gridDDYCJG.ItemsSource = null;
            DDYCResult result = new DDYCResult();

            List<XYJS> newxyjs = new List<XYJS>();

            FileInfo file = DataCommon.GetFileInfoByGUID(fileguid);
            result = file.DDYCResult;
            newxyjs = file.DDYCXYJS;
            this.gridDDYCJS.ItemsSource = newxyjs;
            if (result == null)
            {
                return;
            }
            List<SolidColorBrush> colors = new List<SolidColorBrush>();
            colors.Add(Brushes.AliceBlue);
            colors.Add(Brushes.Red);
            colors.Add(Brushes.Blue);
            colors.Add(Brushes.Green);
            colors.Add(Brushes.Purple);
            colors.Add(Brushes.Yellow);
            colors.Add(Brushes.Black);

            Type type = typeof(Brushes);
            PropertyInfo[] properties = type.GetProperties();
            foreach (var item in properties)
            {
                colors.Add(item.GetValue(this) as SolidColorBrush);
            }

            if (result.PLTX != null && result.PLTY != null && result.PLTYSIM != null)
            {
                SeriesCollection series = new SeriesCollection();
                for (int i = 0; i < result.PLTY.cols; i++)
                {
                    GearedValues<ChartsModel> cv = new GearedValues<ChartsModel>();
                    for (int j = 0; j < result.PLTY.rows; j++)
                    {
                        cv.Add(new ChartsModel {
                            X = result.PLTX.data[j][0],
                            Y = result.PLTY.data[j][i] });
                    }
                    GLineSeries line = new GLineSeries
                    {
                        Values = cv,
                        PointGeometry = null,
                        LineSmoothness = 0,
                        Title = (i + 1).ToString() + "阶(实际)",
                        Fill = System.Windows.Media.Brushes.Transparent,
                        Stroke = colors[i + 1]
                    };
                    series.Add(line);
                    cv = null;
                    line = null;
                }
                for (int i = 0; i < result.PLTYSIM.cols; i++)
                {
                    GearedValues<ChartsModel> cv = new GearedValues<ChartsModel>();
                    for (int j = 0; j < result.PLTYSIM.rows; j++)
                    {
                        cv.Add(new ChartsModel { X = result.PLTX.data[j][0], Y = result.PLTYSIM.data[j][i] });
                    }
                    GLineSeries line = new GLineSeries
                    {
                        Values = cv,
                        PointGeometry = null,
                        LineSmoothness = 0,
                        Title = (i + 1).ToString() + "阶(拟合)",
                        Fill = System.Windows.Media.Brushes.Transparent,
                        StrokeDashArray = new DoubleCollection(new double[] { 2, 2 }),
                        Stroke = colors[i + 1]
                    };
                    series.Add(line);
                    cv = null;
                    line = null;
                }
                this.QDLCharts.Series = series;
                this.DDYCChartsView.Visibility = Visibility.Visible;

            }

            if (result.SDZNData != null)
            {
                SeriesCollection series1 = new SeriesCollection();
                SeriesCollection series2 = new SeriesCollection();
                int cols = result.SDZNData.cols;
                int js = (cols - 1) / 2;
                int zli = 1;
                int pli = 1;
                for (int i = 0; i < result.SDZNData.cols; i++)
                {
                    if (i != 0)
                    {
                        GearedValues<ChartsModel> cv = new GearedValues<ChartsModel>();
                        for (int j = 0; j < result.SDZNData.rows; j++)
                        {
                            cv.Add(new ChartsModel { X = result.SDZNData.data[j][0], Y = result.SDZNData.data[j][i] });
                        }
                        if (i > 0 && i <= js)
                        {
                            GLineSeries line = new GLineSeries
                            {
                                Values = cv,
                                PointGeometry = null,
                                LineSmoothness = 0,
                                Title = zli.ToString() + "阶阻尼",
                                Fill = System.Windows.Media.Brushes.Transparent,
                                Stroke = colors[zli]
                            };
                            series1.Add(line);
                            zli++;
                        }
                        else
                        {
                            GLineSeries line = new GLineSeries
                            {
                                Values = cv,
                                PointGeometry = null,
                                LineSmoothness = 0,
                                Title = pli.ToString() + "阶频率",
                                Fill = System.Windows.Media.Brushes.Transparent,
                                Stroke = colors[pli]
                            };
                            series2.Add(line);
                            pli++;
                        }
                    }
                }

                if (result.CZSD != null && result.CZSD.cols == 3)
                {
                    List<ResultShowModel> DDYCResult = new List<ResultShowModel>();
                    for (int i = 0; i < js; i++)
                    {

                        List<Double> SD = new List<double>();
                        GearedValues<ChartsModel> scatterv = new GearedValues<ChartsModel>();
                        for (int j = 0; j < result.CZSD.rows; j++)
                        {
                            if (result.CZSD.data[j][1] == i + 1)
                            {
                                scatterv.Add(new ChartsModel { X = result.CZSD.data[j][0], Y = 0 });
                                SD.Add(result.CZSD.data[j][0]);
                            }
                        }
                        if (scatterv.Count > 0)
                        {
                            GScatterSeries scatter = new GScatterSeries
                            {
                                Values = scatterv,
                                Title = (i + 1).ToString() + "阶颤振速度",
                                Stroke = colors[i + 1],
                                Fill = colors[i + 1]
                            };
                            series1.Add(scatter);
                        }




                        GearedValues<ChartsModel> scatterp = new GearedValues<ChartsModel>();

                        for (int j = 0; j < result.CZSD.rows; j++)
                        {
                            if (result.CZSD.data[j][1] == i + 1)
                            {
                                scatterp.Add(new ChartsModel { X = result.CZSD.data[j][0], Y = result.CZSD.data[j][2] });

                                Seeting plr = DataCommon.GetSeetingByCode("PLRund");
                                Seeting sdr = DataCommon.GetSeetingByCode("SDRund");

                                DDYCResult.Add(new ResultShowModel()
                                {
                                    Name = file.Name,
                                    CZSD = Math.Round(result.CZSD.data[j][0], int.Parse(sdr.Value)),
                                    CZPL = Math.Round(result.CZSD.data[j][2], int.Parse(plr.Value)),
                                    JS = result.CZSD.data[j][1],
                                    YCFF = "单点预测法"
                                });
                            }
                        }
                        if (scatterp.Count > 0)
                        {
                            GScatterSeries scatter1 = new GScatterSeries
                            {
                                Values = scatterp,
                                Title = (i + 1).ToString() + "阶颤振频率",
                                Stroke = colors[i + 1],
                                Fill = colors[i + 1]
                            };
                            series2.Add(scatter1);
                            List<ResultShowModel> ddyc = ProjectInfo.Project.DDYC;
                            if (ddyc == null)
                            {
                                ddyc = new List<ResultShowModel>();
                            }
                            ddyc.RemoveAll(n => n.Name == file.Name);
                            ddyc.AddRange(DDYCResult);
                            ProjectInfo.Project.DDYC = ddyc;
                            this.gridDDYCJG.ItemsSource = ddyc;
                            DataCommon.EditProject();
                        }
                    }




                    //GearedValues<ChartsModel> scatterp = new GearedValues<ChartsModel>();
                    //for (int i = 0; i < result.CZPL.size; i++)
                    //{
                    //    scatterp.Add(new ChartsModel { X = result.CZSD.data[i], Y = result.CZPL.data[i] });
                    //}
                    //GScatterSeries scatter1 = new GScatterSeries
                    //{
                    //    Values = scatterp,
                    //    Fill = System.Windows.Media.Brushes.Red,
                    //    Title = "flutter point"
                    //};
                    //series2.Add(scatter1);
                }

                this.DDYCZNCharts.Series = series1;
                this.DDYCPLCharts.Series = series2;
                this.DDYCChartsView.Visibility = Visibility.Visible;
            }
        }

        private void LoadZNWTCharts()
        {
            ZNWTCharts.Series.Clear();
            ZNWTCharts.Visibility = Visibility.Collapsed;
            ZNWTResult res = null;

            List<ModalData> Mlist = ProjectInfo.Project.ZNWTParams;

            if (Mlist != null)
            {
                ZNWTSelectDataList = Mlist;
                this.gridZNWTModal.ItemsSource = ZNWTSelectDataList;
                this.gridZNWTModal.Items.Refresh();
            }

            if (!string.IsNullOrEmpty(ProjectInfo.Project.ZNWT))
            {
                res = JsonConvert.DeserializeObject<ZNWTResult>(ProjectInfo.Project.ZNWT); ;
            }
            if (res != null)
            {
                SeriesCollection series = new SeriesCollection();

                GearedValues<ChartsModel> linev = new GearedValues<ChartsModel>();

                GearedValues<ChartsModel> scatterSD = new GearedValues<ChartsModel>();
                scatterSD.Add(new ChartsModel { X = res.Velocity, Y = 0 });
                GScatterSeries scatterS = new GScatterSeries
                {
                    Values = scatterSD,
                    Fill = System.Windows.Media.Brushes.Red,
                    Title = "flutter point"
                };
                series.Add(scatterS);
                scatterSD = null;
                scatterS = null;

                MatrixXd x = res.ChartsX;
                MatrixXd y = res.ChartsY;

                MatrixXd parmData = res.ParmData;
                for (int i = 0; i < x.rows; i++)
                {
                    linev.Add(new ChartsModel() { X = x.data[i][0], Y = y.data[i][0] });
                }

                GearedValues<ChartsModel> sv = new GearedValues<ChartsModel>();
                if (parmData != null)
                {
                    for (int i = 0; i < parmData.rows; i++)
                    {
                        sv.Add(new ChartsModel() { X = parmData.data[i][0], Y = parmData.data[i][1] });
                    }
                }
                GLineSeries line = new GLineSeries
                {
                    Values = linev,
                    PointGeometry = null,
                    LineSmoothness = 0,
                    Fill = System.Windows.Media.Brushes.Transparent,
                    Title = "prediction result"
                };
                series.Add(line);
                linev = null;
                line = null;

                GScatterSeries scatter = new GScatterSeries
                {
                    Values = sv,
                    Fill = System.Windows.Media.Brushes.Blue,
                    Title = "test result"
                };
                series.Add(scatter);
                sv = null;
                scatter = null;

                this.ZNWTCharts.Series = series;
                ZNWTCharts.Visibility = Visibility.Visible;

                Seeting sdr = DataCommon.GetSeetingByCode("SDRund");

                if (res.Velocity != 0)
                {
                    if (ProjectInfo.Project.SYLX == "高速风洞试验")
                    {
                        this.ZNWT_CZSD.Content = "颤振动压：" + Math.Round(res.Velocity, int.Parse(sdr.Value)) + "pa";
                    }
                    else
                    {
                        this.ZNWT_CZSD.Content = "颤振速度：" + Math.Round(res.Velocity, int.Parse(sdr.Value)) + "m/s";
                    }
                    this.ZNWT_CZSD.Visibility = Visibility.Visible;
                }
                else
                {
                    this.ZNWT_CZSD.Visibility = Visibility.Collapsed;
                }
            }
            else
            {
                this.ZNWT_CZSD.Visibility = Visibility.Collapsed;
            }
        }
        private void cobDDYCSJWJ_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            LoadDDYCCharts();
            string fileguid = ((ComboBoxItem)cobDDYCSJWJ.SelectedItem)?.Tag.ToString();
            if (string.IsNullOrEmpty(fileguid))
            {
                return;
            }
            FileInfo file = DataCommon.GetFileInfoByGUID(fileguid);
            if (file.DDYCParams != null)
            {

                this.txtNAZDJS.Text = file.DDYCParams.NAZDJS;
                this.txtNBZDJS.Text = file.DDYCParams.NBZDJS;
                this.txtWCYZ.Text = file.DDYCParams.WCYZ;
                this.txtCSWJ_DDYC.Text = file.DDYCParams.CSWJPath;
                this.txtNAYCJS.Text = file.DDYCParams.NAJS;
                this.txtNBYCJS.Text = file.DDYCParams.NBJS;
                this.txtFXBS.Text = file.DDYCParams.FXBS;
                this.txtDY.Text = file.DDYCParams.CSDY;
                this.txtDYZL.Text = file.DDYCParams.DYZL;
                this.txtWD.Text = file.DDYCParams.WD;
                this.txtMHS.Text = file.DDYCParams.MHS;
                this.cobWD.Text = file.DDYCParams.WDDW;
            }
            this.txtMHS.Text = file.Mach?.ToString();
            this.txtMD.Text = file.Density?.ToString();
            this.cobMD.Text = file.DensityUnit;
        }

        private void DelCZYDCS(string fileguid)
        {
            if (!string.IsNullOrEmpty(fileguid))
            {
                FileInfo file = DataCommon.GetFileInfoByGUID(fileguid);

                //MessageBoxResult bl = MessageBox.Show("是否删除文件" + file.Name + "分析结果？", "提示", MessageBoxButton.YesNo, MessageBoxImage.Question);
                //if (bl != MessageBoxResult.Yes)
                //{
                //    return;
                //}
                string ff = Common.GetRadioButtonValue(Options_FFXZ, "Options_FFXZ");
                if (string.IsNullOrEmpty(ff))
                {
                    return;
                }
                if (ff == "LBZCYDF")
                {
                    file.LBCZYDVelocity = null; ;
                }
                if (ff == "ZCYDF")
                {
                    file.CZYDVelocity = null;
                }
                DataCommon.EditFileInfo(file);
                LoadCZYDResult(true);
            }
        }
        private void CZYDFXJGGrid_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            OnAnalysis selectedRow = (OnAnalysis)this.CZYDFXJGGrid.SelectedItem;
            if (selectedRow != null)
            {
                string guid = selectedRow.FileGUID;
                DelCZYDCS(guid);
            }
        }

        private void CZYD_DelMX(object sender, MouseButtonEventArgs e)
        {
            Image image = (Image)sender;
            string fileguid = image.Tag?.ToString();
            DelCZYDCS(fileguid);
        }

        private void DelCZYDMT(string guid)
        {
            if (!string.IsNullOrEmpty(guid))
            {
                string ff = Common.GetRadioButtonValue(Options_FFXZ, "Options_FFXZ");

                List<ModalData> data = this.gridModal.ItemsSource as List<ModalData>;
                ModalData selectd = new ModalData();
                foreach (var item in data)
                {
                    if (item.OnlyGuid == guid)
                    {
                        selectd = item;
                    }
                }

                //MessageBoxResult bl = MessageBox.Show("是否删除模态" + selectd.ZNName + "？", "提示", MessageBoxButton.YesNo, MessageBoxImage.Question);
                //if (bl != MessageBoxResult.Yes)
                //{
                //    return;
                //}
                data.Remove(selectd);
                this.gridModal.ItemsSource = data;
                this.gridModal.Items.Refresh();
                SensorData sensor = DataCommon.GetSensorDataNoDataByGUID(selectd.GUID);
                FileInfo file = DataCommon.GetFileInfoByGUID(sensor.FileGuid);
                if (ff == "LBZCYDF")
                {
                    file.LBCZYDSelectDataList = data;
                }
                if (ff == "ZCYDF")
                {
                    file.CZYDSelectDataList = data;
                }
                DataCommon.EditFileInfo(file);
                ProjectInfo.Project.Step = 3;
                DataCommon.EditProject();
            }
        }

        private void gridModal_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            ModalData selectedRow = (ModalData)this.gridModal.SelectedItem;
            if (selectedRow != null)
            {
                string guid = selectedRow.OnlyGuid;
                DelCZYDMT(guid);
            }
        }


        private void CZYD_DelMT(object sender, MouseButtonEventArgs e)
        {
            Image image = (Image)sender;
            string guid = image.Tag?.ToString();
            DelCZYDMT(guid);


        }

        private async void delARMACS(string fileguid)
        {
            if (!string.IsNullOrEmpty(fileguid))
            {
                SensorData file = DataCommon.GetSensorDataNoDataByGUID(fileguid);



                file.ARMAVelocity = null;
                DataCommon.EditSensorData(file);
                await LoadARMAResult(true);
            }
        }

        private void ARMAFXJGGrid_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            OnAnalysis selectedRow = (OnAnalysis)this.ARMAFXJGGrid.SelectedItem;
            if (selectedRow != null)
            {
                string guid = selectedRow.FileGUID;
                delARMACS(guid);
            }
        }

        private async void ARMA_DelMX(object sender, MouseButtonEventArgs e)
        {
            Image image = (Image)sender;
            string fileguid = image.Tag?.ToString();
            delARMACS(fileguid);
        }

        private void delZNWTCS(string fileguid)
        {
            if (!string.IsNullOrEmpty(fileguid))
            {

                ModalData d = null;
                foreach (var item in ZNWTSelectDataList)
                {
                    if (item.GUID == fileguid)
                    {
                        d = item;
                    }
                }
                if (d != null)
                {
                    //MessageBoxResult bl = MessageBox.Show("是否删除数据文件" + d.SensorName + "选择的模态？", "提示", MessageBoxButton.YesNo, MessageBoxImage.Question);
                    //if (bl != MessageBoxResult.Yes)
                    //{
                    //    return;
                    //}
                    ZNWTSelectDataList.RemoveAll(n => n.GUID == fileguid);
                    this.gridZNWTModal.Items.Refresh();
                    if (ZNWTSelectDataList.Count > 0)
                    {
                        double max = Math.Ceiling(ZNWTSelectDataList.Max(n => n.Velocity.GetValueOrDefault())) + 5;
                        double min = Math.Ceiling(ZNWTSelectDataList.Min(n => n.Velocity.GetValueOrDefault())) - 5;
                        if (min < 0)
                        {
                            min = 0;
                        }
                        this.txtHZBKS.Text = min.ToString();
                        this.txtHZBJS.Text = max.ToString();
                        if (this.txtCZSD.Text.ToString() == "1" && ZNWTSelectDataList.Count > 2)
                        {
                            Button_Click_FXSJ(null, null);
                        }
                        if (this.txtCZSD.Text.ToString() == "3" && ZNWTSelectDataList.Count > 4)
                        {
                            Button_Click_FXSJ(null, null);
                        }
                    }
                }

            }
        }


        private void ZNWT_DelMX(object sender, MouseButtonEventArgs e)
        {
            Image image = (Image)sender;
            string fileguid = image.Tag?.ToString();
            delZNWTCS(fileguid);
        }
        private void ZNWT_DelMX_Double(object sender, MouseButtonEventArgs e)
        {
            ModalData selectedRow = (ModalData)this.gridZNWTModal.SelectedItem;
            if (selectedRow != null)
            {
                string guid = selectedRow.GUID;
                delZNWTCS(guid);
            }
        }

        private async void CheckBox_Click_CZYDMT(object sender, RoutedEventArgs e)
        {
            CheckBox ck = (CheckBox)sender;
            var js = ck.Tag?.ToString(); ;
            string ff = Common.GetRadioButtonValue(Options_FFXZ, "Options_FFXZ");
            if (string.IsNullOrEmpty(ff))
            {
                return;
            }
            if (ff != "LBZCYDF" && ff != "ZCYDF")
            {
                return;
            }


            TreeViewItem selectedNode = (TreeViewItem)treeView_CZYD.SelectedItem;
            string guid = selectedNode?.Tag?.ToString();
            if (string.IsNullOrEmpty(guid))
            {
                return;
            }
            SensorData sensor = DataCommon.GetSensorDataNoDataByGUID(guid);
            if (sensor == null)
            {
                return;
            }
            FileInfo file = DataCommon.GetFileInfoByGUID(sensor.FileGuid);
            List<ModalData> SelectDataList = new List<ModalData>();

            if (ff == "LBZCYDF" && file.LBCZYDSelectDataList != null)
            {
                SelectDataList = file.LBCZYDSelectDataList;
            }
            if (ff == "ZCYDF" && file.CZYDSelectDataList != null)
            {
                SelectDataList = file.CZYDSelectDataList;
            }
            List<ModalData> newselect = new List<ModalData>();
            foreach (var item in SelectDataList)
            {
                newselect.Add(item);
            }

            if (ModalDataList.Count > 0)
            {
                for (int i = newselect.Count - 1; i >= 0; i--)
                {
                    if (newselect[i].GUID == guid)
                    {
                        newselect.Remove(newselect[i]);
                    }
                }
            }

            foreach (var item in ModalDataList)
            {
                if (item.ZNIsCheck)
                {
                    ModalData data = Common.CopyData<ModalData>(item);
                    newselect.Add(data);
                }
            }
            if (newselect.Count > 2)
            {
                List<ModalData> newM = new List<ModalData>();
                foreach (var item in ModalDataList)
                {
                    if (item.JS.ToString() == js)
                    {

                        item.ZNIsCheck = false;

                    }
                    newM.Add(item);
                }
                ModalDataList = newM;
            }
        }

        private void gridZNWTModal_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ModalData selectedRow = (ModalData)this.gridZNWTModal.SelectedItem;
            if (selectedRow != null)
            {
                string guid = selectedRow.GUID;
                List<TreeViewItem> tree = (List<TreeViewItem>)treeView_ZNWT.ItemsSource;
                foreach (var item in tree)
                {
                    foreach (TreeViewItem item2 in item.Items)
                    {
                        if (item2.Tag?.ToString() == guid)
                        {
                            item2.IsSelected = true;
                        }

                    }

                }
            }
        }

        private void ARMAFXJGGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            OnAnalysis selectedRow = (OnAnalysis)this.ARMAFXJGGrid.SelectedItem;
            if (selectedRow != null)
            {
                string guid = selectedRow.FileGUID;
                List<TreeViewItem> tree = (List<TreeViewItem>)treeView_ARMA.ItemsSource;
                foreach (var item in tree)
                {
                    foreach (TreeViewItem item2 in item.Items)
                    {
                        if (item2.Tag?.ToString() == guid)
                        {
                            item2.IsSelected = true;
                        }

                    }

                }
            }
        }

        private void treeView_ARMA_SelectedItemChanged(object sender, RoutedPropertyChangedEventArgs<object> e)
        {

            TreeViewItem selectedNode = (TreeViewItem)treeView_ARMA.SelectedItem;
            string guid = selectedNode?.Tag?.ToString();

            if (string.IsNullOrEmpty(guid))
            {
                return;
            }
            SensorData sensor = DataCommon.GetSensorDataByGUID(guid);
            if (sensor.ARMAParams != null && !string.IsNullOrEmpty(sensor.ARMAParams.NAJS))
            {
                this.txtNAJS.Text = sensor.ARMAParams.NAJS;
            }
            else
            {
                this.txtNAJS.Text = "";
            }

            if (sensor.ARMAParams != null && !string.IsNullOrEmpty(sensor.ARMAParams.NBJS))
            {
                this.txtNBJS.Text = sensor.ARMAParams.NBJS;
            }
            else
            {
                this.txtNBJS.Text = "";
            }

        }

        private void CZYDFXJGGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            OnAnalysis selectedRow = (OnAnalysis)this.CZYDFXJGGrid.SelectedItem;
            if (selectedRow != null)
            {
                string guid = selectedRow.FileGUID;
                List<TreeViewItem> tree = (List<TreeViewItem>)treeView_CZYD.ItemsSource;
                foreach (var item in tree)
                {
                    if (item.Tag?.ToString() == guid)
                    {
                        ((TreeViewItem)item.Items[0]).IsSelected = true;
                        //foreach (TreeViewItem item2 in item.Items)
                        //{
                        //    if (item2.Tag?.ToString() == guid)
                        //    {
                        //        item2.IsSelected = true;
                        //    }

                        //}
                    }


                }
            }
        }

        private void gridModal_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ModalData selectedRow = (ModalData)this.gridModal.SelectedItem;
            if (selectedRow != null)
            {
                string guid = selectedRow.GUID;
                List<TreeViewItem> tree = (List<TreeViewItem>)treeView_CZYD.ItemsSource;
                foreach (var item in tree)
                {

                    foreach (TreeViewItem item2 in item.Items)
                    {
                        if (item2.Tag?.ToString() == guid)
                        {
                            item2.IsSelected = true;
                        }

                    }

                }
            }
        }
        private void DDYCXYJS_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            var grid = sender as DataGrid;
            if (grid != null)
            {
                // 获取双击的行
                var row = ItemsControl.ContainerFromElement((DataGrid)sender, e.OriginalSource as DependencyObject) as DataGridRow;
                if (row != null && row.Item != null)
                {
                    XYJS data = row.Item as XYJS;
                    this.txtNAYCJS.Text = data.NAJS.ToString();
                    this.txtNBYCJS.Text = data.NBJS.ToString();
                }

            }
        }
    }

}
