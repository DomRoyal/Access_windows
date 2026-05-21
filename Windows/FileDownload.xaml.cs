using SX.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Forms;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace win_app.Windows
{
    /// <summary>
    /// FileDownload.xaml 的交互逻辑
    /// </summary>
    public partial class FileDownload : Window
    {


        public string Path { get; set; }

        public string SelectPath { get; set; }

        public string FileName { get; set; }
        public FileDownload()
        {
            InitializeComponent();
        }

        private void DownloadFile(string url, string savePath)
        {
            Common.ShowLoading();
            using (var client = new System.Net.WebClient())
            {
                client.DownloadFileCompleted += WebClient_DownloadFileCompleted;
                client.DownloadFileAsync(new Uri(url), savePath);
            }
        }

        private void WebClient_DownloadFileCompleted(object sender, System.ComponentModel.AsyncCompletedEventArgs e)
        {
            Common.CloseLoading();
            // 下载完成事件处理
            if (e.Error != null)
            {
                // 下载过程中出现错误
                System.Windows.MessageBox.Show("下载文件时出现错误：" + e.Error.Message);
                Path = null;
            }
            else if (e.Cancelled)
            {
                // 下载被取消
                System.Windows.MessageBox.Show("下载被取消！");
                Path = null;
            }
            else
            {
                // 下载完成
              
                System.Windows.MessageBox.Show("文件下载完成！");
                Path = SelectPath;
                string fileName = System.IO.Path.GetFileName(Path);
            }
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {

            string path = this.txtPath.Text;
            Path = null;
            if (string.IsNullOrEmpty(path))
            {
                this.Close();
            }
          
            FolderBrowserDialog folderBrowserDialog = new FolderBrowserDialog();

            // 显示对话框并获取用户选择的目录
            DialogResult result = folderBrowserDialog.ShowDialog();

            if (result == System.Windows.Forms.DialogResult.OK)
            {
                string selectedPath = folderBrowserDialog.SelectedPath;
                SelectPath = selectedPath;
                DownloadFile(path, selectedPath);
            }
        }
    }
}
