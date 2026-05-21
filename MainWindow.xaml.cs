using Microsoft.Win32;
using Newtonsoft.Json;
using SX.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Forms;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using win_app.Model;
using win_app.Windows;

namespace win_app
{
    /// <summary>
    /// MainWindow.xaml 的交互逻辑
    /// </summary>
    public partial class MainWindow : Window
    {
        //public string[] btnList = ["createBtn", "openBtn", "seetingBtn", "helpBtn"];
        //public string[] btnBackList = ["createBack", "openBack", "seetingBack", "helpBack"];
        //public string[] btnImgList = ["createImg", "openImg", "seetingImg", "helpImg"];
        //public string[] btnSelectImgList = ["/Images/createbtn2.png", "/Images/openbtn2.png", "/Images/seetingbtn2.png", "/Images/helpbtn2.png"];
        //public string[] btnNotSelectImgList = ["/Images/createbtn1.png", "/Images/openbtn1.png", "/Images/seetingbtn1.png", "/Images/helpbtn1.png"];


        private string btnname { get; set; }
        public MainWindow()
        {
            InitializeComponent();
            this.MaxHeight = SystemParameters.MaximizedPrimaryScreenHeight;
            this.MaxWidth = SystemParameters.MaximizedPrimaryScreenWidth;
            CreateHome a = new CreateHome();
            a.main = this;
            this.frame0.Content = a;

            //OldFile oldFile = new OldFile(this);
            //this.frame2.Content = oldFile;

            //SeetingPage seetingPage = new SeetingPage();
            //this.frame3.Content = seetingPage;

            //HelpPage helpPage = new HelpPage();
            //this.frame4.Content = helpPage;
            btnname = "createBtn";







            MainW.ManWindow = this;
        }
        int userIndex = 1;
        private void Button_Click(object sender, RoutedEventArgs e)
        {
            System.Windows.Controls.Button btn = (System.Windows.Controls.Button)sender;
            setBtnSelect(btn.Name);
        }

        public void ClearProject()
        {
            System.Windows.Application.Current.Dispatcher.Invoke(() =>
            {

                this.frame1.Content = null;
                this.frame2.Content = null;
                this.frame3.Content = null;
                this.frame4.Content = null;

                this.frame0.Visibility = Visibility.Collapsed;
                this.frame1.Visibility = Visibility.Collapsed;
                this.frame2.Visibility = Visibility.Collapsed;
                this.frame3.Visibility = Visibility.Collapsed;
                this.frame4.Visibility = Visibility.Collapsed;
                this.step1btn.Visibility = Visibility.Collapsed;
                this.step2btn.Visibility = Visibility.Collapsed;
                this.step3btn.Visibility = Visibility.Collapsed;
                this.step4btn.Visibility = Visibility.Collapsed;
                CreateHome a = new CreateHome();
                a.main = this;
                this.frame0.Content = a;
            });
        }


        public void setBtnSelect(string name, bool isold = false)
        {
            // Common.ShowLoading();
            //for (int i = 0; i < btnList.Length; i++)
            //{
            //    var back = Common.FindChild<Border>(Application.Current.MainWindow, btnBackList[i]);
            //    back.Background = (Brush)new BrushConverter().ConvertFrom("#EDF1F4");
            //    var img = Common.FindChild<Image>(Application.Current.MainWindow, btnImgList[i]);
            //    img.Source = new BitmapImage(new Uri(btnNotSelectImgList[i], UriKind.Relative));
            //    if (btnList[i] == name)
            //    {
            //        back.Background = (Brush)new BrushConverter().ConvertFrom("#ffffff");
            //        img.Source = new BitmapImage(new Uri(btnSelectImgList[i], UriKind.Relative));
            //    }
            //}
            this.step1btn.Background = (Brush)new BrushConverter().ConvertFrom("#EDF1F4");
            this.step2btn.Background = (Brush)new BrushConverter().ConvertFrom("#EDF1F4");
            this.step3btn.Background = (Brush)new BrushConverter().ConvertFrom("#EDF1F4");
            this.step4btn.Background = (Brush)new BrushConverter().ConvertFrom("#EDF1F4");
            this.frame0.Visibility = Visibility.Collapsed;
            this.frame1.Visibility = Visibility.Collapsed;
            this.frame2.Visibility = Visibility.Collapsed;
            this.frame3.Visibility = Visibility.Collapsed;
            this.frame4.Visibility = Visibility.Collapsed;


            if (name == "createBtn")
            {
                this.frame0.Visibility = Visibility.Visible;
                if (!string.IsNullOrEmpty(ProjectInfo.Project.Name) && btnname == name && !isold)
                {
                    MessageBoxResult bl = System.Windows.MessageBox.Show("是否新建实验?", "提示", MessageBoxButton.YesNo, MessageBoxImage.Question);
                    if (bl == MessageBoxResult.Yes)
                    {
                        ProjectInfo.Clear();
                    }
                    else
                    {
                        return;
                    }
                }

                if (string.IsNullOrEmpty(ProjectInfo.Project.Name))
                {
                    CreateHome a = new CreateHome();
                    a.main = this;
                    this.frame0.Content = a;

                    CreateWin createWin = new CreateWin();
                    createWin.ShowDialog();
                }

            }
            if (name == "step1btn")
            {
                this.frame1.Visibility = Visibility.Visible;
                this.step1btn.Background = (Brush)new BrushConverter().ConvertFrom("#ffffff");
                this.step1btn.Visibility = Visibility.Visible;
                using (CreateStep1 step1 = new CreateStep1())
                {
                    this.frame1.Content = step1;
                }
                this.WTitle.Text= "飞机结构响应数据快速分析及颤振边界预测系统("+ProjectInfo.Project.ProjectName+")";
            }
            if (name == "step2btn")
            {
                this.frame2.Visibility = Visibility.Visible;
                this.step2btn.Background = (Brush)new BrushConverter().ConvertFrom("#ffffff");
                this.step2btn.Visibility = Visibility.Visible;
                this.step1btn.Visibility = Visibility.Visible;
                if (ProjectInfo.Project.Step < 2 || this.frame2.Content == null)
                {
                    CreateStep2 a = new CreateStep2();
                    this.frame2.Content = a;
                }
            }
            if (name == "step3btn")
            {
                this.frame3.Visibility = Visibility.Visible;
                this.step3btn.Background = (Brush)new BrushConverter().ConvertFrom("#ffffff");
                this.step3btn.Visibility = Visibility.Visible;
                this.step2btn.Visibility = Visibility.Visible;
                this.step1btn.Visibility = Visibility.Visible;
                if (ProjectInfo.Project.Step < 3 || this.frame3.Content == null)
                {
                    CreateStep3 a = new CreateStep3();
                    this.frame3.Content = a;
                }
            }
            if (name == "step4btn")
            {
                this.frame4.Visibility = Visibility.Visible;
                this.step4btn.Background = (Brush)new BrushConverter().ConvertFrom("#ffffff");
                this.step4btn.Visibility = Visibility.Visible;
                this.step3btn.Visibility = Visibility.Visible;
                this.step2btn.Visibility = Visibility.Visible;
                this.step1btn.Visibility = Visibility.Visible;
                if (ProjectInfo.Project.Step < 4 || this.frame4.Content == null)
                {
                    CreateStep4 a = new CreateStep4();
                    this.frame4.Content = a;
                }
            }
            if (name == "menu")
            {
                this.frame0.Visibility = Visibility.Visible;
            }


            btnname = name;
        }
        private void Minimize_Click(object sender, RoutedEventArgs e)
        {
            this.WindowState = WindowState.Minimized;
        }

        private void MaximizeOrRestore_Click(object sender, RoutedEventArgs e)
        {
            if (this.WindowState == WindowState.Normal)
                this.WindowState = WindowState.Maximized;
            else
                this.WindowState = WindowState.Normal;
        }

        private void Close_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
        private void CustomMenuBar_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            // DragMove方法允许从指定的UI元素开始拖动窗口
            this.DragMove();
        }

        private void MouseLeftButtonDown_Step(object sender, MouseButtonEventArgs e)
        {
            Border btn = (Border)sender;
            setBtnSelect(btn.Name);
        }

        private void lsmenu_Click(object sender, RoutedEventArgs e)
        {
            OldFile a = new OldFile();
            this.frame0.Content = a;
            setBtnSelect("menu");

        }

        private void open_Click(object sender, RoutedEventArgs e)
        {
            Microsoft.Win32.OpenFileDialog openFileDialog = new Microsoft.Win32.OpenFileDialog();

            // openFileDialog.InitialDirectory = "c:\\";  // 初始目录
            openFileDialog.Filter = "项目文件(*.rafp)|*.rafp";  // 文件过滤器

            openFileDialog.FilterIndex = 1;  // 默认过滤器索引
            //openFileDialog.RestoreDirectory = true;  // 记住上次打开的目录

            openFileDialog.Multiselect = true;
            if (openFileDialog.ShowDialog() == true)
            {
                string path = openFileDialog.FileName;
                Common.OpenProjectFile(path);

            }
        }

        private void set_Click(object sender, RoutedEventArgs e)
        {
            SeetingPage a = new SeetingPage();
            this.frame0.Content = a;
            setBtnSelect("menu");
        }

        private void help_Click(object sender, RoutedEventArgs e)
        {
            HelpPage a = new HelpPage();
            this.frame0.Content = a;
            setBtnSelect("menu");
        }

        private void otherSave_Click(object sender, RoutedEventArgs e)
        {

            if( string.IsNullOrEmpty(ProjectInfo.Project.ProjectName) || string.IsNullOrEmpty(ProjectInfo.Project.DataPath))
            {
                System.Windows.MessageBox.Show("您还没有创建可保存项目");
                return;
            }
            FolderBrowserDialog folderBrowserDialog = new FolderBrowserDialog();

            // 显示对话框并获取用户选择的目录
            DialogResult result = folderBrowserDialog.ShowDialog();

            if (result == System.Windows.Forms.DialogResult.OK)
            {
                string selectedPath = folderBrowserDialog.SelectedPath;

                // 复制文件到所选目录下
                string sourceFilePath = ProjectInfo.Project.DataPath; // 要复制的文件路径
                string destinationFilePath = System.IO.Path.Combine(selectedPath, ProjectInfo.Project.ProjectName+".rafp"); // 目标文件路径

                System.IO.File.Copy(sourceFilePath, destinationFilePath);

                // 显示成功消息或执行其他操作
                System.Windows.MessageBox.Show("保存成功");
            }
        }

        private void save_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(ProjectInfo.Project.ProjectName) || string.IsNullOrEmpty(ProjectInfo.Project.DataPath))
            {
                System.Windows.MessageBox.Show("您还没有可保存项目");
                return;
            }
            DataCommon.EditProject();
            System.Windows.MessageBox.Show("保存成功");
        }

        private void CSWJ_Click(object sender, RoutedEventArgs e)
        {
            TransferFiles a = new TransferFiles();
            this.frame0.Content = a;
            setBtnSelect("menu");
        }

        private void szmenu_Click(object sender, RoutedEventArgs e)
        {
            SeetingPage a = new SeetingPage();
            this.frame0.Content = a;
            setBtnSelect("menu");
        }

        private void Label_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            System.Windows.MessageBox.Show("版本号：V2.0\r\n开发单位：西咸新区天枢航空科技有限公司、西北工业大学\r\n开发时间：2024年10月");
        }
    }
}
