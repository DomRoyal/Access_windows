using Microsoft.Win32;
using Newtonsoft.Json;
using SX.Data;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using win_app.Model;
using static win_app.DataCommon;

namespace win_app.Windows
{
    /// <summary>
    /// OldFile.xaml 的交互逻辑
    /// </summary>
    public partial class OldFile : Page
    {
       
        public OldFile()
        {
            try
            {
                InitializeComponent();
                GetProject();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        public void GetProject()
        {
            try
            {
                List<Project> info = Common.LoadFileList();
                info = info.OrderByDescending(x => x.EditTime).ToList();
                if (info != null && info.Count > 0)
                {
                    for (int i = 0; i < info.Count; i++)
                    {
                        info[i].ID = i + 1;
                    }
                }
                this.gridProject.ItemsSource = info;
                this.gridProject.Items.Refresh();
                this.delbtn.Visibility = Visibility.Visible;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        private void MyDataGrid_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            try
            {
                var grid = sender as DataGrid;

                if (grid != null)
                {
                    // 获取双击的行
                    var row = ItemsControl.ContainerFromElement((DataGrid)sender, e.OriginalSource as DependencyObject) as DataGridRow;

                    if (row != null && row.Item != null)
                    {
                        Project project = row.Item as Project;

                        if (!string.IsNullOrEmpty(ProjectInfo.Project.GUID))
                        {
                            MessageBoxResult bl = MessageBox.Show("当前项目正在进行中，是否打开该历史项目?", "提示", MessageBoxButton.YesNo, MessageBoxImage.Question);
                            if (bl != MessageBoxResult.Yes)
                            {
                                return;
                            }
                        }
                        Common.OpenProjectFile(project.DataPath);

                        //Project project1 = OpenProject(project.DataPath);
                        //if (!string.IsNullOrEmpty(project1.Password))
                        //{
                        //    PasswordVerification password = new PasswordVerification();
                        //    password.ShowDialog();
                        //    if (string.IsNullOrEmpty(password.Password))
                        //    {
                        //        return;
                        //    }
                        //    if (password.Password != project1.Password)
                        //    {
                        //        MessageBox.Show("密码错误!", "提示");
                        //        return;
                        //    }
                        //}

                        //ProjectInfo.Clear();
                        //ProjectInfo.Project = project1;
                        //DataCommon.InitData();
                        //if (ProjectInfo.Project.Step == 1)
                        //{
                        //    MainW.ManWindow.setBtnSelect("step1btn");
                        //}
                        //if (ProjectInfo.Project.Step == 2)
                        //{
                        //    MainW.ManWindow.setBtnSelect("step2btn");
                        //}
                        //if (ProjectInfo.Project.Step == 3)
                        //{
                        //    MainW.ManWindow.setBtnSelect("step3btn");
                        //}
                        //if (ProjectInfo.Project.Step == 4)
                        //{
                        //    MainW.ManWindow.setBtnSelect("step4btn");
                        //}

                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void Button_Click_SX(object sender, RoutedEventArgs e)
        {
            GetProject();
        }

        private void Button_Click_SC(object sender, RoutedEventArgs e)
        {
            Project selectedRow = (Project)this.gridProject.SelectedItem;
            if (selectedRow != null)
            {
                MessageBoxResult bl = MessageBox.Show("是否确定删除实验《" + selectedRow.Name + "》?", "提示", MessageBoxButton.YesNo, MessageBoxImage.Question);
                if (bl != MessageBoxResult.Yes)
                {
                    return;
                }
                File.Delete(selectedRow.DataPath);
                DataCommon.DelFile(selectedRow.GUID);
                MessageBox.Show("删除成功");
                GetProject();
            }

        }

        private Project OpenProject(string Path)
        {
            ConnectionStringInfo connectionStringInfo = new ConnectionStringInfo();
            string guid = Guid.NewGuid().ToString();
            string constr = "Data Source=" + Path;
            connectionStringInfo.Name = guid;
            connectionStringInfo.ConnectionString = constr;
            connectionStringInfo.DBType = DBType.Ole;
            DataCommandManager.RegisterConnectionStringInfo(connectionStringInfo);

            string sql = " select Data from projectinfo; ";
            DataCommand dataCommand = DataCommandManager.CreateCustomeCommand(guid, sql, CommandType.Text);
            DataResult res = dataCommand.ExecuteEntity<DataResult>();
            Project p = JsonConvert.DeserializeObject<Project>(res.Data);
            return p;

        }

        private void Button_Click_DK(object sender, RoutedEventArgs e)
        {

            OpenFileDialog openFileDialog = new OpenFileDialog();

            // openFileDialog.InitialDirectory = "c:\\";  // 初始目录
            openFileDialog.Filter = "All files (*.db)|*.db";  // 文件过滤器

            openFileDialog.FilterIndex = 1;  // 默认过滤器索引
            //openFileDialog.RestoreDirectory = true;  // 记住上次打开的目录

            openFileDialog.Multiselect = true;
            if (openFileDialog.ShowDialog() == true)
            {
                string path = openFileDialog.FileName;

                ConnectionStringInfo connectionStringInfo = new ConnectionStringInfo();
                string guid = Guid.NewGuid().ToString();
                string constr = "Data Source=" + path;
                connectionStringInfo.Name = guid;
                connectionStringInfo.ConnectionString = constr;
                connectionStringInfo.DBType = DBType.Ole;
                DataCommandManager.RegisterConnectionStringInfo(connectionStringInfo);

                string sql = "SELECT  ID,Name,Password,Step,CreateTime ,'打开文件' Source,'" + guid + "' ConName  FROM ProjectInfo order by CreateTime DESC ";
                DataCommand dataCommand = DataCommandManager.CreateCustomeCommand(guid, sql);

                List<Project> info = dataCommand.ExecuteList<Project>();
                if (info != null)
                {
                    this.gridProject.ItemsSource = info;
                    this.gridProject.Items.Refresh();

                    this.delbtn.Visibility = Visibility.Collapsed;
                }

            }
        }
    }
}
