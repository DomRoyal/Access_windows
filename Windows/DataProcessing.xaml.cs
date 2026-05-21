using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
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
using System.Windows.Shapes;

namespace win_app.Windows
{
    /// <summary>
    /// DataProcessing.xaml 的交互逻辑
    /// </summary>
    public partial class DataProcessing : Window, INotifyPropertyChanged
    {

        public List<SensorData> _YDataList { get; set; }
        public List<SensorData> YDataList
        {
            get { return _YDataList; }
            set
            {
                _YDataList = value;
                OnPropertyChanged(nameof(YDataList));
            }
        }

        public List<SensorData> CLDataList { get; set; }

        private string Type { get; set; }

        public bool IsSure { get; set; }
        public DataProcessing(string fileGUID,string lineGUID,string type)
        {
            InitializeComponent();
            IsSure = false;
            if (type == "1")
            {
                this.Title = "自然激励";
            }
            if (type == "2")
            {
                this.Title = "随机减量";
            }
            Type = type;

            int n = 0;
            List<SensorData> datas = new List<SensorData>();
            if (string.IsNullOrEmpty(lineGUID))
            {
                datas = DataCommon.GetSensorDataDataList(fileGUID);
            }
            else
            {
                SensorData d = DataCommon.GetSensorDataByGUID(lineGUID);
                datas.Add(d);
            }

            this.DataContext = this;
            // FileList = files;
            YDataList = new List<SensorData>();
            CLDataList = new List<SensorData>();
            YDataList.AddRange(datas.Where(n => n.IsProcess == false).ToList());
            CLDataList.AddRange(datas.Where(n => n.IsProcess == true).ToList());

            if (YDataList.Count > 0)
            {
                n = YDataList[0].Data.rows;
                this.labTips.Content = "<=" + (n - 2).ToString();
                this.txtSCCD.Text = (n - 2).ToString();
            }
            this.gridFile.ItemsSource = YDataList;
            this.gridFile1.ItemsSource = CLDataList;
            this.gridFile.SelectAll();
        }

        private void chkSelectAll_Checked(object sender, RoutedEventArgs e)
        {
            gridFile.SelectAll();
        }

        private void chkSelectAll_Unchecked(object sender, RoutedEventArgs e)
        {
            gridFile.UnselectAll();
        }
        private void CheckBox_PreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            e.Handled = true;
            var checkBox = sender as CheckBox;
            if (checkBox != null)
            {
                checkBox.IsChecked = !checkBox.IsChecked;
            }
        }
        private async void Button_Click_Sure(object sender, RoutedEventArgs e)
        {
            var datas =  this.gridFile.SelectedItems;
            if (datas == null)
            {
                MessageBox.Show("没有选择要处理的数据文件");
                 return;
            }
            string sccd = this.txtSCCD.Text;
            if (string.IsNullOrEmpty(sccd))
            {
                MessageBox.Show("请填写输出数据长度");
                return;
            }
            int cd = int.Parse(sccd);
            foreach (var item in datas)
            {
                SensorData selectedRow = (SensorData)item;
                if (cd > selectedRow.Data.rows - 2)
                {
                    MessageBox.Show("输出长度不能大于" + (selectedRow.Data.rows - 2).ToString());
                    return;
                }
                if (Type == "1")
                {
                    FileInfo info = DataCommon.GetFileInfoByGUID(selectedRow.FileGuid);
                    MatrixXd res = await IFlutter.NExT(selectedRow.Data,cd,info.SampleRate);
                    if (res != null)
                    {
                        selectedRow.Data = res;
                        selectedRow.IsProcess = true;
                        selectedRow.ProcessingMethod = Type;
                        DataCommon.EditSensorDataAndData(selectedRow);
                        DataCommon.EditSensorDataXYFX(selectedRow.FileGuid);
                        ProjectInfo.Project.Step = 1;
                        DataCommon.EditProject();
                    }
                }
                if (Type == "2")
                {
                    FileInfo info = DataCommon.GetFileInfoByGUID(selectedRow.FileGuid);
                    MatrixXd res = await IFlutter.RDT(selectedRow.Data, cd,info.SampleRate);
                    if (res != null)
                    {
                        selectedRow.Data = res;
                        selectedRow.IsProcess = true;
                        selectedRow.ProcessingMethod = Type;
                        DataCommon.EditSensorDataAndData(selectedRow);
                        DataCommon.EditSensorDataXYFX(selectedRow.FileGuid);
                        ProjectInfo.Project.Step = 1;
                        DataCommon.EditProject();
                    }
                 
                }
              
            }
            IsSure = true;
            this.Close();
        }

        private void btnCancel_Click_Cancel(object sender, RoutedEventArgs e)
        {
            IsSure = false;
            this.Close();
        }
     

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
