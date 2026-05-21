using Microsoft.Win32;
using SX.Data;
using System;
using System.Collections.Generic;
using System.IO;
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
using win_app.Model;
using Path = System.IO.Path;

namespace win_app.Windows
{
    /// <summary>
    /// CreateWin.xaml 的交互逻辑
    /// </summary>
    public partial class CreateWin : Window
    {
        public CreateWin()
        {
            InitializeComponent();
            string relativePath = "Project";
            string currentDirectory = Directory.GetCurrentDirectory();
            // 构建绝对路径（将相对路径转换为绝对路径）
            // string absolutePath = Path.Combine(currentDirectory, relativePath);
            // this.txtbcdz.Text = absolutePath;


            this.cobSYLX.ItemsSource = CommonUnit.EType;
            this.cobSYLX.SelectedIndex = 0;
            this.cobGD.ItemsSource = CommonUnit.Height;

            Seeting seeting = DataCommon.GetSeetingByCode("HeightUnit");
            this.cobGD.SelectedValue = seeting.Value;

        }
        private void BtnClick_Sure(object sender, RoutedEventArgs e)
        {
            string pname = this.txtName.Text;
            string ppsw = this.txtPassword.Text;
            string tpath = this.txtbcdz.Text;

            string SYLX = this.cobSYLX.Text;
            string height = this.txtHeight.Text;
            string dw = this.cobGD.Text;
            double gd = 0;
            if (string.IsNullOrEmpty(pname))
            {
               throw new Exception("请输入本次实验名称");
            }
            List<Project> projects = Common.LoadProjectList(tpath);
            if (projects != null)
            {
                int i = 0;
                foreach (var item in projects)
                {
                    string oldname = item.Name.Split('.')[0];

                    if (oldname.Split('_')[0] == pname)
                    {
                        throw new Exception("实验名称在该文件夹重复");
                    }
                }
            }
            if(SYLX== "飞行试验")
            {
                if (!string.IsNullOrEmpty(height))
                {
                    gd = double.Parse(height);
                }
                else
                {
                    throw new Exception("请输入实验高度");
                }
            }
            ProjectInfo.Clear();
            ProjectInfo.Project.ProjectName = pname;
            ProjectInfo.Project.CreateTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            ProjectInfo.Project.Step = 1;
            ProjectInfo.Project.SYLX = SYLX;
            ProjectInfo.Project.Height = gd;
            ProjectInfo.Project.HeightDW = dw;
            if (!string.IsNullOrEmpty(ppsw))
            {
                ProjectInfo.Project.Password = Common.CalculateMD5Hash(ppsw);
            }
            string Path=  DataCommandManager.CreataSqlFile(tpath,pname);
            ProjectInfo.Project.DataPath = Path;
            ProjectInfo.Project.GUID = Guid.NewGuid().ToString();
            DataCommon.InitData();
            DataCommon.AddProject();
            CreateStep1 a = new CreateStep1();
            MainW.ManWindow.frame1.Content = a;
            MainW.ManWindow.setBtnSelect("step1btn");
            this.Close();
        }
        private void BtnClick_Close(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
        private void Button_Click_XZDZ(object sender, RoutedEventArgs e)
        {
            FolderBrowserDialog folderBrowserDialog = new FolderBrowserDialog();

            // 显示对话框并获取用户选择的目录
            DialogResult result = folderBrowserDialog.ShowDialog();
            if (result == System.Windows.Forms.DialogResult.OK)
            {
                string selectedPath = folderBrowserDialog.SelectedPath;
                this.txtbcdz.Text  = selectedPath;
            }
        }

        private void txtName_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            // 创建一个 SaveFileDialog 对象
            Microsoft.Win32.SaveFileDialog saveFileDialog = new Microsoft.Win32.SaveFileDialog();
            saveFileDialog.RestoreDirectory = true;
            // 设置对话框的标题
            saveFileDialog.Title = "输入项目名称";
            string relativePath = "Project";
            string currentDirectory = Directory.GetCurrentDirectory();
            string absolutePath = Path.Combine(currentDirectory, relativePath);
            saveFileDialog.InitialDirectory = absolutePath;

            // 设置对话框的初始目录
            saveFileDialog.Filter = "项目文件 (*.accdb)|*.accdb";

            // 显示对话框并获取用户输入的文件名
            if (saveFileDialog.ShowDialog() == true)
            {
                this.txtName.Text = saveFileDialog.SafeFileName;
                this.txtbcdz.Text = saveFileDialog.FileName.Replace(saveFileDialog.SafeFileName, "");
            }
        }

        private void cobSYLX_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            string sylx = this.cobSYLX.SelectedItem.ToString();
            if(sylx== "飞行试验")
            {
                this.vGD.Visibility = Visibility.Visible;
            }
            else
            {
                this.vGD.Visibility = Visibility.Collapsed;
            }
        }
    }
}
