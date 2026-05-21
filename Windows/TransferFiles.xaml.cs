using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Forms;
using System.Security.Cryptography;
using System.Windows.Media;
using LiveCharts.Geared;
using LiveCharts;
using LiveCharts.Configurations;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Documents;

namespace win_app.Windows
{
    /// <summary>
    /// TransferFiles.xaml 的交互逻辑
    /// </summary>
    public partial class TransferFiles : Page
    {
        private class ChartsModel
        {
            public double X { get; set; }
            public double Y { get; set; }
        }

        public bool IsRun { get; set; }

        public List<double> SJData { get; set; }

        public TransferFiles()
        {
            InitializeComponent();
            jsdk.Text = "8000";
            var mapper = Mappers.Xy<ChartsModel>()
              .X(model => model.X)
              .Y(model => model.Y);
            Charting.For<ChartsModel>(mapper);
            IsRun = false;
        }
        private void Button_Click_XZDZ(object sender, RoutedEventArgs e)
        {
            FolderBrowserDialog folderBrowserDialog = new FolderBrowserDialog();

            // 显示对话框并获取用户选择的目录
            DialogResult result = folderBrowserDialog.ShowDialog();

            if (result == System.Windows.Forms.DialogResult.OK)
            {
                string selectedPath = folderBrowserDialog.SelectedPath;
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;


        private TcpListener serverListener;
        private Thread serverThread;

        private void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
        private async void Button_Click_JS(object sender, RoutedEventArgs e)
        {
            try
            {
                this.JS.Visibility = Visibility.Collapsed;
                this.TZ.Visibility = Visibility.Visible;
                SJData = new List<double>();
                string serverIP = this.ipdz.Text; // 替换为服务器的IP地址
                int port = int.Parse(this.jsdk.Text);

                // 创建一个 TCP 客户端
                TcpClient clientSocket = new TcpClient(serverIP, port);

                // 获取网络流
                NetworkStream stream = clientSocket.GetStream();
                await Task.Run(() =>
                {

                    IsRun = true;
                    while (IsRun)
                    {
                        // 接收数据
                        byte[] buffer = new byte[1024];
                        int bytesRead = stream.Read(buffer, 0, buffer.Length);
                        string message = Encoding.ASCII.GetString(buffer, 0, bytesRead);
                        if (!string.IsNullOrEmpty(message))
                        {
                            List<string> a = message.Split(' ').ToList();
                            foreach (var item in a)
                            {
                                if (!string.IsNullOrEmpty(item))
                                {
                                    SJData.Add(double.Parse(item));
                                }
                            }
                            SeriesCollection series = new SeriesCollection();

                            GearedValues<ChartsModel> linev = new GearedValues<ChartsModel>();
                            for (int i = 0; i < SJData.Count; i++)
                            {
                                linev.Add(new ChartsModel() { X = i, Y = SJData[i] });
                            }

                            System.Windows.Application.Current.Dispatcher.Invoke(() =>
                            {
                                GLineSeries line = new GLineSeries
                                {
                                    Values = linev,
                                    PointGeometry = null,
                                    LineSmoothness = 0,
                                    Fill = System.Windows.Media.Brushes.Transparent,
                                };
                                series.Add(line);
                                this.Charts.Series = series;
                            });


                        }
                        // 等待一段时间
                        Thread.Sleep(1000); // 每秒接收一次数据
                    }

                });

                // 关闭连接（因为循环会一直执行，实际上不会执行到这）
                clientSocket.Close();

                Console.WriteLine("客户端已关闭");
                Console.ReadLine();
            }
            catch (Exception ex)
            {
                this.JS.Visibility = Visibility.Visible;
                this.TZ.Visibility = Visibility.Collapsed;
            }
        }

        private void Button_Click_TZ(object sender, RoutedEventArgs e)
        {
            IsRun = false;
            this.JS.Visibility = Visibility.Visible;
            this.TZ.Visibility = Visibility.Collapsed;
            //FolderBrowserDialog folderBrowserDialog = new FolderBrowserDialog();

            //// 设置对话框的标题
            //folderBrowserDialog.Description = "选择保存文件的位置";

            //// 显示对话框并获取用户选择的文件夹路径
            //if (folderBrowserDialog.ShowDialog() == DialogResult.OK)
            //{
            //    // 用户选择了文件夹
            //    string folderPath = folderBrowserDialog.SelectedPath;

            //    string a = SJData.ToString();
            //    a= a.Replace(",", "\r\n");
            //    // 将数据保存到该文件夹中的文件中
            //    File.WriteAllText(Path.Combine(folderPath, "test.txt"),a);
            //}




            // 用户选择了文件夹

            // 创建一个 SaveFileDialog 对象
            Microsoft.Win32.SaveFileDialog saveFileDialog = new Microsoft.Win32.SaveFileDialog();

            // 设置对话框的标题
            saveFileDialog.Title = "输入文件名";

            // 设置对话框的初始目录
            saveFileDialog.Filter = "文本文件 (*.txt)|*.txt";

            // 显示对话框并获取用户输入的文件名
            if (saveFileDialog.ShowDialog() == true)
            {
                // 用户输入了文件名
                string a = string.Join("\r\n", SJData);
                // 将数据保存到文件中
                File.WriteAllText(saveFileDialog.FileName, a);
            }
        }
    }
}
