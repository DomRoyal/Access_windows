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
using System.Diagnostics;
using System.IO;

namespace win_app.Windows
{
    /// <summary>
    /// HelpPage.xaml 的交互逻辑
    /// </summary>
    public partial class HelpPage : Page
    {
        public HelpPage()
        {
            InitializeComponent();
        }

        private void Button_Click_DKAL(object sender, RoutedEventArgs e)
        {

            string basePath = AppDomain.CurrentDomain.BaseDirectory;
            // 需要打开的文件夹名称
            string folderName = "案例验证文档";
           // string folderPath = "/案例验证文档";
            string folderPath = Path.Combine(basePath, folderName);

            // 使用资源管理器打开文件夹
            Process.Start("explorer.exe", folderPath);
        }

        private void Button_Click_CZBZ(object sender, RoutedEventArgs e)
        {

            string basePath = AppDomain.CurrentDomain.BaseDirectory;
            // 需要打开的文件夹名称
            string folderName = "操作帮助文档";
            // string folderPath = "/案例验证文档";
            string folderPath = Path.Combine(basePath, folderName);

            // 使用资源管理器打开文件夹
            Process.Start("explorer.exe", folderPath);
        }

        private void Button_Click_BQ(object sender, RoutedEventArgs e)
        {
            System.Windows.MessageBox.Show("版本号：V2.0\r\n开发单位：西咸新区天枢航空科技有限公司、西北工业大学\r\n开发时间：2024年10月");
        }
    }
}
