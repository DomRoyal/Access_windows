using Newtonsoft.Json;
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
using System.Windows.Navigation;
using System.Windows.Shapes;
using win_app.Model;

namespace win_app.Windows
{
    /// <summary>
    /// CreateStep4.xaml 的交互逻辑
    /// </summary>
    public partial class CreateStep4 : Page
    {
        public List<FileInfo> FileList { get; set; }

        public List<ResultShowModel> ddata { get; set; }
        public CreateStep4()
        {
            InitializeComponent();
            //FileList = fileList;

            List<ResultShowModel> jgdata = new List<ResultShowModel>();

            if (ProjectInfo.Project.DDYC != null && ProjectInfo.Project.DDYC.Count > 0)
            {
                if (ProjectInfo.Project.SYLX == "高速风洞试验")
                {
                    for (int i = 0; i < ProjectInfo.Project.DDYC.Count; i++)
                    {
                        ProjectInfo.Project.DDYC[i].DY = ProjectInfo.Project.DDYC[i].CZSD;
                        ProjectInfo.Project.DDYC[i].CZSD = null;
                    }
                    jgdata.AddRange(ProjectInfo.Project.DDYC);
                }
                else
                {
                    jgdata.AddRange(ProjectInfo.Project.DDYC);
                }
                  
            }
            if (!string.IsNullOrEmpty(ProjectInfo.Project.ZNWT))
            {
                ZNWTResult res = JsonConvert.DeserializeObject<ZNWTResult>(ProjectInfo.Project.ZNWT);
                if (ProjectInfo.Project.SYLX == "高速风洞试验")
                {
                    jgdata.Add(new ResultShowModel()
                    {
                        DY = res.Velocity,
                        YCFF = "阻尼外推法"
                    });
                }
                else
                {
                    jgdata.Add(new ResultShowModel()
                    {
                        CZSD = res.Velocity,
                        YCFF = "阻尼外推法"
                    });
                }

            }
            if (!string.IsNullOrEmpty(ProjectInfo.Project.ARMA))
            {
                ZNWTResult res = JsonConvert.DeserializeObject<ZNWTResult>(ProjectInfo.Project.ARMA);
                if (ProjectInfo.Project.SYLX == "高速风洞试验")
                {
                    jgdata.Add(new ResultShowModel()
                    {
                        DY = res.Velocity,
                        YCFF = "ARMA法"
                    });
                }
                else
                {
                    jgdata.Add(new ResultShowModel()
                    {
                        CZSD = res.Velocity,
                        YCFF = "ARMA法"
                    });
                }

            }

            if (!string.IsNullOrEmpty(ProjectInfo.Project.LBCZYD))
            {
                ZNWTResult res = JsonConvert.DeserializeObject<ZNWTResult>(ProjectInfo.Project.LBCZYD);
                if (ProjectInfo.Project.SYLX == "高速风洞试验")
                {
                    jgdata.Add(new ResultShowModel()
                    {
                        DY = res.Velocity,
                        YCFF = "鲁棒颤振裕度法"
                    });
                }
                else
                {
                    jgdata.Add(new ResultShowModel()
                    {
                        CZSD = res.Velocity,
                        YCFF = "鲁棒颤振裕度法"
                    });
                }

            }
            if (!string.IsNullOrEmpty(ProjectInfo.Project.CZYD))
            {
                ZNWTResult res = JsonConvert.DeserializeObject<ZNWTResult>(ProjectInfo.Project.CZYD);
                if (ProjectInfo.Project.SYLX == "高速风洞试验")
                {
                    jgdata.Add(new ResultShowModel()
                    {
                        DY = res.Velocity,
                        YCFF = "颤振余度法"
                    });
                }
                else
                {
                    jgdata.Add(new ResultShowModel()
                    {
                        CZSD = res.Velocity,
                        YCFF = "颤振余度法"
                    });
                }

            }
            this.gridJG.ItemsSource = jgdata;
            ddata = jgdata;
            // this.ddycsd.Content = ProjectInfo.DDYC;
        }
        private void Button_Click_Save(object sender, RoutedEventArgs e)
        {
            // Common.SaveProject(5, FileList);
            DataCommon.EditProject();
            System.Windows.MessageBox.Show("保存成功");
        }

        private void Button_Click_FH(object sender, RoutedEventArgs e)
        {
            //SaveDataToTxt(JsonConvert.SerializeObject(ddata));
            MainW.ManWindow.setBtnSelect("step3btn");
        }
        public void SaveDataToTxt(string content, string defaultFileName = "data.txt")
        {
            try
            {
                // 显示保存文件对话框
                SaveFileDialog saveFileDialog = new SaveFileDialog
                {
                    Filter = "文本文件 (*.txt)|*.txt|所有文件 (*.*)|*.*",
                    DefaultExt = "txt",
                    FileName = defaultFileName,
                    Title = "保存文件到本地"
                };

                DialogResult result = saveFileDialog.ShowDialog();

                if (result == System.Windows.Forms.DialogResult.OK)
                {
                    string savePath = saveFileDialog.FileName;
                   var SelectPath = savePath;

                    // 写入文件
                    System.IO.File.WriteAllText(savePath, content, Encoding.UTF8);

                    System.Windows.MessageBox.Show($"文件保存成功！\n路径：{savePath}", "提示",
                        MessageBoxButton.OK, MessageBoxImage.Information);

                    
                }
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show($"保存文件失败：{ex.Message}", "错误",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
