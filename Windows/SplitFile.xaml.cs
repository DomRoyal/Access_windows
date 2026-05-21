using System;
using System.Collections.Generic;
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
using static win_app.Windows.DynamicDataInput;

namespace win_app.Windows
{
    /// <summary>
    /// SplitFile.xaml 的交互逻辑
    /// </summary>
    public partial class SplitFile : Window, INotifyPropertyChanged
    {
        private List<SplitFileModel> _DataList { get; set; }
        public List<SplitFileModel> DataList
        {
            get
            {
                return _DataList;
            }
            set
            {
                _DataList = value;
                OnPropertyChanged(nameof(DataList));
            }
        }

        public bool IsSure { get; set; }

        public SplitFile(List<SplitFileModel> list)
        {
            InitializeComponent();
            DataList = new List<SplitFileModel>();
            this.DataContext = this;

            if (list != null && list.Count > 0)
            {
                this.txtJS.Text = list.Count.ToString();
                DataList = list;
            }
        }


        private void Button_Click_XZJS(object sender, RoutedEventArgs e)
        {
            DataList = new List<SplitFileModel>();
            string jss = this.txtJS.Text;
            if (string.IsNullOrEmpty(jss))
            {
                return;
            }
            List<SplitFileModel> data = new List<SplitFileModel>();
            int js = Convert.ToInt32(jss);
            for (int i = 0; i < js; i++)
            {
                data.Add(new SplitFileModel()
                {
                    NO = i,
                    Time = null,
                    Velocity = null,
                }); ;
            }
            DataList = data;
        }



        public event PropertyChangedEventHandler PropertyChanged;
        protected virtual void OnPropertyChanged(string propertyName)
        {
            if (PropertyChanged != null)
            {
                PropertyChanged.Invoke(this, new PropertyChangedEventArgs(propertyName));

            }
        }

        private void Button_Click_Sure(object sender, RoutedEventArgs e)
        {
            for(int i=0;i<DataList.Count;i++)
            {
                SplitFileModel item = DataList[i];
                if (item.TimeS == null|| item.Time == null)
                {
                    MessageBox.Show("时间不能为空");
                    return;
                }
                if (item.Velocity == null)
                {
                    MessageBox.Show("速度不能为空");
                    return;
                }
                //if (i <= DataList.Count - 2)
                //{
                //    if(item.Time>= DataList[i + 1].Time)
                //    {
                //        MessageBox.Show("拆分时间请按顺序填写");
                //        return;
                //    }
                  
                //}
                //if (i == DataList.Count-1)
                //{
                //    DataList[i].Time = 9999999;
                //}
                //else
                //{
                //    DataList[i].Time = DataList[i + 1].TimeS;
                //}
            }
            IsSure = true;
            this.Close();
        }

        private void Button_Click_Close(object sender, RoutedEventArgs e)
        {
            DataList = new List<SplitFileModel>();
            IsSure = true;
            this.Close();
        }

   
    }
}
