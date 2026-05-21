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
    /// VMDParm.xaml 的交互逻辑
    /// </summary>
    public partial class VMDParm : Window
    {
        public double XHDK { get; set; }
        public double ZSCC { get; set; }

        public int XHMTS { get; set; }

        public int SFCS { get; set; }

        public double TolCC { get; set; }

        public double EpsCC { get; set; }

        public bool IsSure { get; set; }

        public VMDParm()
        {
            InitializeComponent();
        }

        private void Button_Click_Sure(object sender, RoutedEventArgs e)
        {
            string tXHDK = this.txtXHDK.Text;
            string tZSCC = this.txtZSCC.Text;
            string tXHMTS = this.txtXHMTS.Text;
            string tSFCS = this.txtSFCS.Text;
            string tTolCC = this.txtTolCC.Text;
            string tEpsCC = this.txtEpsCC.Text;

            if (!string.IsNullOrEmpty(tXHDK))
            {
                XHDK = Convert.ToDouble(tXHDK);
            }
            if (!string.IsNullOrEmpty(tZSCC))
            {
                ZSCC = Convert.ToDouble(tZSCC);
            }
            if (!string.IsNullOrEmpty(tXHMTS))
            {
                XHMTS = Convert.ToInt32(tXHMTS);
            }
            if (!string.IsNullOrEmpty(tSFCS))
            {
                SFCS = Convert.ToInt32(tSFCS);
            }
            if (!string.IsNullOrEmpty(tTolCC))
            {
                TolCC=Convert.ToDouble(tTolCC);
            }
            if (!string.IsNullOrEmpty(tEpsCC))
            {
                EpsCC = Convert.ToDouble(tEpsCC);
            }
            IsSure = true;
            this.Close();

        }

        private void Button_Click_Close(object sender, RoutedEventArgs e)
        {
            IsSure=false;
            this.Close();
        }
    }
}
