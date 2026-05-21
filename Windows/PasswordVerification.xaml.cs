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
    /// PasswordVerification.xaml 的交互逻辑
    /// </summary>
    public partial class PasswordVerification : Window
    {
        public string Password { get; set; }
        public PasswordVerification()
        {
            InitializeComponent();
            Password = null;
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            Password = new System.Net.NetworkCredential(string.Empty, this.txtPassword.SecurePassword).Password;
            Password = Common.CalculateMD5Hash(Password);
            this.Close();
        }
    }
}
