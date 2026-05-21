using System;
using System.Collections;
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

namespace win_app.Windows
{
    /// <summary>
    /// DynamicDataInput.xaml 的交互逻辑
    /// </summary>
    public partial class DynamicDataInput : Window, INotifyPropertyChanged
    {
        public class DataValue()
        {
            public string Name { get; set; }
            public double? Value { get; set; }
        }

        public string DataStr { get; set; }

        private List<DataValue> _DataList { get; set; }

        public List<DataValue> DataList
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
        public DynamicDataInput()
        {
            InitializeComponent();
            DataList = new List<DataValue>();
            DataStr = null;
            this.DataContext = this;

        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected virtual void OnPropertyChanged(string propertyName)
        {
            if (PropertyChanged != null)
            {
                PropertyChanged.Invoke(this, new PropertyChangedEventArgs(propertyName));

            }
        }

        private void Button_Click_XZJS(object sender, RoutedEventArgs e)
        {
            DataList = new List<DataValue>();
            string jss = this.txtJS.Text;
            if (string.IsNullOrEmpty(jss))
            {
                return;
            }
            List<DataValue> data = new List<DataValue>();
            int js = Convert.ToInt32(jss);
            for (int i = 0; i < js; i++)
            {
                data.Add(new DataValue()
                {
                    Name = (i + 1) + "阶数据",
                    Value = null,
                });
            }
            DataList = data;
        }
        private void Button_Click_Sure(object sender, RoutedEventArgs e)
        {
            List<double> d = new List<double>();
            foreach (var item in DataList)
            {
                if (item.Value == null)
                {
                    MessageBox.Show(item.Name + "不能为空");
                    return;
                }
                d.Add(Convert.ToDouble(item.Value));
            }
            DataStr = String.Join(",", d); ;
            this.Close();
        }
        private void Button_Click_Close(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
      
    }
}
