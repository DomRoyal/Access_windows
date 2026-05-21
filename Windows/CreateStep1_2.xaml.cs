using System;
using System.Collections.Generic;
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
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace win_app.Windows
{
    /// <summary>
    /// CreateStep1_2.xaml 的交互逻辑
    /// </summary>
    public partial class CreateStep1_2 : Page
    {
        public List<FileInfo> FileList { get; set; }

        public List<SensorData> YDataList { get; set; }

        public List<SensorData> CLDataList { get; set; }
        public CreateStep1_2(List<FileInfo> files)
        {
            InitializeComponent();
            FileList = files;
            YDataList = new List<SensorData>();
            CLDataList = new List<SensorData>();
            foreach (var item in FileList)
            {

                YDataList.AddRange(item.CLData.Where(n => n.IsProcessData == false).ToList());
            }
            foreach (var item in FileList)
            {
                CLDataList.AddRange(item.CLData.Where(n => n.IsProcessData == true).ToList());
            }
            this.gridFile.ItemsSource = YDataList;
            this.gridFile1.ItemsSource = CLDataList;

        }

        private void RadioButton_Checked(object sender, RoutedEventArgs e)
        {
            try
            {
                string value = Common.GetRadioButtonValue(this.Options_FF, "Options_FF");
                if (string.IsNullOrEmpty(value) || this.viewSJZC == null)
                {
                    return;
                }
                if (value == "ZRJL")
                {
                    this.viewSJZC.Visibility = Visibility.Visible;
                    this.viewSCSJCD.Visibility = Visibility.Collapsed;
                }
                else
                {
                    this.viewSJZC.Visibility = Visibility.Collapsed;
                    this.viewSCSJCD.Visibility = Visibility.Visible;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private  void Button_Click_Sure(object sender, RoutedEventArgs e)
        {
            SensorData selectedRow = (SensorData)this.gridFile.SelectedItem;
            if (selectedRow == null)
            {
                MessageBox.Show("没有选择要处理的数据文件");
                return;
            }
            if (selectedRow.IsProcess)
            {
                MessageBox.Show("该数据文件已处理，不能再次处理");
                return;
            }
            string value = Common.GetRadioButtonValue(this.Options_FF, "Options_FF");
            string filename = this.txtWJMC.Text;
            string yname = selectedRow.Name;
            foreach (var item in YDataList)
            {
                if (item.Name == filename)
                {
                    MessageBox.Show("该文件名称已被使用,请重命名");
                    return;
                }
            }
            foreach (var item in CLDataList)
            {
                if (item.Name == filename)
                {
                    MessageBox.Show("该文件名称已被使用,请重命名");
                    return;
                }
            }

            if (string.IsNullOrEmpty(filename))
            {
                filename = yname + "_S";
            }
            double bc = 0;
            foreach(var item in FileList)
            {
                if(item.GUID== selectedRow.FileGuid)
                {
                    if (item.SampleRate == null)
                    {
                        MessageBox.Show("未输入识别采样率");
                        return;
                    }
                    else
                    {
                        bc = 1 / item.SampleRate;
                    }
                }
            }
            if (bc==0)
            {
                MessageBox.Show("时间步长不能为空");
                return;
            }
           

            MatrixXd res = null;
            int sccd1 = 0;
            double zc = 0;

            if (value == "ZRJL")
            {
                string sjzc = this.txtSJZC.Text;
                if (string.IsNullOrEmpty(sjzc))
                {
                    MessageBox.Show("时间总长不能为空");
                    return;
                }
                zc = Convert.ToDouble(sjzc);
               // res = await IFlutter.NExT(selectedRow.Data, bc, zc);
            }
            else
            {
                string sccd = this.txtSJCD.Text;
                if (string.IsNullOrEmpty(sccd))
                {
                    MessageBox.Show("输出数据长度不能为空");
                    return;
                }
                sccd1 = Convert.ToInt32(sccd);
               // res = await IFlutter.RDT(selectedRow.Data, bc, sccd1);
            }
            if (res != null)
            {
                SensorData data = new SensorData();
                data.FileGuid = selectedRow.FileGuid;
                data.Name = filename;
                data.Data = res;
                data.IsProcessData = true;
                data.TimeStep = bc;
                data.TotalTime = zc;
                data.OutDataLength = sccd1;
                data.ProcessingMethod = value;
                data.YSName = yname;
                CLDataList.Add(data);
                selectedRow.IsProcess = true;
                for (int i = 0; i < FileList.Count; i++)
                {
                    if (FileList[i].GUID == selectedRow.FileGuid)
                    {
                        FileList[i].CLData.Add(data);
                    }
                }
                this.gridFile1.ItemsSource = CLDataList;
                this.gridFile.Items.Refresh();
                this.gridFile1.Items.Refresh();
            }


        }

        private void btnCancel_Click_Cancel(object sender, RoutedEventArgs e)
        {
            SensorData selectedRow = (SensorData)this.gridFile1.SelectedItem;
            if (selectedRow == null)
            {
                MessageBox.Show("没有选择要取消处理的数据文件");
                return;
            }
            string fileGUID = selectedRow.FileGuid;
            string ysname = selectedRow.YSName;
            string name = selectedRow.Name;
            for (int i = 0; i < YDataList.Count; i++)
            {
                if (YDataList[i].FileGuid == fileGUID && YDataList[i].Name == ysname)
                {
                    YDataList[i].IsProcess = false;
                }
            }
            for (int i = CLDataList.Count - 1; i >= 0; i--)
            {
                if (CLDataList[i].FileGuid == fileGUID && CLDataList[i].Name == name)
                {
                    CLDataList.Remove(CLDataList[i]);
                }
            }
            for (int i = 0; i < FileList.Count; i++)
            {
                if (FileList[i].GUID == selectedRow.FileGuid)
                {
                    FileList[i].CLData.Remove(selectedRow);
                }
            } 

            this.gridFile.Items.Refresh();
            this.gridFile1.Items.Refresh();
        }

        private void gridFile_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            int sindex = this.gridFile.SelectedIndex;
            if (sindex == -1)
            {
                return;
            }
            this.gridFile1.SelectedIndex = -1;
            SensorData selectedRow = (SensorData)this.gridFile.SelectedItem;
            if (selectedRow != null)
            {
                this.btnSure.Visibility = Visibility.Visible;
                this.btnCancel.Visibility = Visibility.Collapsed;
                this.Options_FF.IsEnabled = true;
                this.txtWJMC.IsEnabled = true;
               // this.txtSJBC.IsEnabled = true;
                this.txtSJZC.IsEnabled = true;
                this.txtSJCD.IsEnabled = true;
                this.txtWJMC.Text = selectedRow.Name + "_S";
               // this.txtSJBC.Text = "";
                this.txtSJZC.Text = "";
                this.txtSJCD.Text = "";

                string fileGUID=selectedRow.FileGuid;
                double bc = 0;

                FileInfo file = new FileInfo();
                foreach (var item in FileList)
                {
                    if (item.GUID == selectedRow.FileGuid)
                    {
                        if (item.SampleRate == null)
                        {
                            MessageBox.Show("未输入识别采样率");
                            return;
                        }
                        else
                        {
                            bc = 1 / item.SampleRate;
                        }
                        file = item;
                    }
                }

                this.labSJZCTips.Content = "时间总长范围:" + "0<T<" + (bc * (selectedRow.Data.rows - 1)).ToString("0.000");

               // this.labSJCDTips.Content = "数据长度:" + selectedRow.Data.rows;

                if (selectedRow.Data.rows > 0 && selectedRow.Data.cols > 0)
                {
                    this.txtQSSJ.Content = selectedRow.Data.data[0][0].ToString();
                    this.txtJSSJ.Content = selectedRow.Data.data[selectedRow.Data.rows-1][0].ToString();
                    this.txtSJGS.Content = selectedRow.Data.rows;

                    this.txtSD.Content = file.Velocity;
                    this.txtCYL.Content = file.SampleRate;
                    this.txtMD.Content = file.Density;
                    this.txtGD.Content = file.Height; ;
                }
                else
                {
                    this.txtQSSJ.Content ="";
                    this.txtJSSJ.Content = "";
                    this.txtSJGS.Content = "";

                    this.txtSD.Content ="";
                    this.txtCYL.Content = "";
                    this.txtMD.Content = "";
                    this.txtGD.Content = ""; ;
                }

            }
        }
        private void gridFile_SelectionChanged1(object sender, SelectionChangedEventArgs e)
        {
            int sindex = this.gridFile1.SelectedIndex;
            if (sindex == -1)
            {
                return;
            }
            this.gridFile.SelectedIndex = -1;
            SensorData selectedRow = (SensorData)this.gridFile1.SelectedItem;
            if (selectedRow != null)
            {
                this.btnSure.Visibility = Visibility.Collapsed;
                this.btnCancel.Visibility = Visibility.Visible;
                this.Options_FF.IsEnabled = false;
                this.txtWJMC.IsEnabled = false;
              //  this.txtSJBC.IsEnabled = false;
                this.txtSJZC.IsEnabled = false;
                this.txtSJCD.IsEnabled = false;
                this.txtWJMC.Text = selectedRow.Name;
              //  this.txtSJBC.Text = selectedRow.TimeStep.ToString();
                this.txtSJZC.Text = selectedRow.TotalTime.ToString();
                this.txtSJCD.Text = selectedRow.OutDataLength.ToString();
                if (selectedRow.ProcessingMethod == "ZRJL")
                {
                    this.viewSJZC.Visibility = Visibility.Visible;
                    this.viewSCSJCD.Visibility = Visibility.Collapsed;
                }
                else
                {
                    this.viewSJZC.Visibility = Visibility.Collapsed;
                    this.viewSCSJCD.Visibility = Visibility.Visible;
                }
                string fileGUID = selectedRow.FileGuid;
                double bc = 0;
                foreach (var item in FileList)
                {
                    if (item.GUID == selectedRow.FileGuid)
                    {
                        if (item.SampleRate == null)
                        {
                            MessageBox.Show("未输入识别采样率");
                            return;
                        }
                        else
                        {
                            bc = 1 / item.SampleRate;
                        }
                    }
                }

                this.labSJZCTips.Content = "时间总长范围:" + "0<T<" + (bc * (selectedRow.Data.rows - 1)).ToString("0.000");

              //  this.labSJCDTips.Content = "数据长度:" + selectedRow.Data.rows;
                Common.SetRadioButtonValue(this.Options_FF, "Options_FF", selectedRow.ProcessingMethod);
                if (selectedRow.Data.rows > 0 && selectedRow.Data.cols > 0)
                {
                    this.txtQSSJ.Content = selectedRow.Data.data[0][0].ToString();
                    this.txtJSSJ.Content = selectedRow.Data.data[selectedRow.Data.rows - 1][0].ToString();
                    this.txtSJGS.Content = selectedRow.Data.rows;
                }
                else
                {
                    this.txtQSSJ.Content = "";
                    this.txtJSSJ.Content = "";
                    this.txtSJGS.Content = "";
                }
            }
        }

        private void Button_Click_Next(object sender, RoutedEventArgs e)
        {
            //CreateStep2 a = new CreateStep2(FileList);
            //this.NavigationService.Navigate(a);
        }
        private void Button_Click_Save(object sender, RoutedEventArgs e)
        {
           // Common.SaveProject(2, FileList);
        }

        private void Button_Click_Back(object sender, RoutedEventArgs e)
        {
           // this.NavigationService.GoBack();
           // CreateStep1 a = new CreateStep1(FileList);
            //this.NavigationService.Navigate(a);
        }
    }
}
