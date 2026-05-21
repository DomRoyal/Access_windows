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
using System.Windows.Shapes;

namespace win_app.Windows
{
    /// <summary>
    /// TimeCutout.xaml 的交互逻辑
    /// </summary>
    public partial class TimeCutout : Window
    {
        public double KSSJ { get; set; }
        public double JSSJ { get; set; }

        public bool IsSure { get; set; }
        public TimeCutout()
        {
            InitializeComponent();
            IsSure = false;
        }

        private void BtnClick_Sure(object sender, RoutedEventArgs e)
        {

            if (string.IsNullOrEmpty(this.txtKSSJ.Text))
            {
                throw new Exception("请输入截取开始时间");
            }
            if (string.IsNullOrEmpty(this.txtJSSJ.Text))
            {
                throw new Exception("请输入截取结束时间");
            }

            this.KSSJ = double.Parse(this.txtKSSJ.Text);
            this.JSSJ = double.Parse(this.txtJSSJ.Text);

            if (this.KSSJ >= this.JSSJ)
            {
                throw new Exception("截取开始时间不能大于结束时间");
            }
           
            IsSure = true;
            this.Close();
        }

        private void BtnClick_Close(object sender, RoutedEventArgs e)
        {
            IsSure = false;
            this.Close();
        }
    }
}
