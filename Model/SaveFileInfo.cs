using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media;

namespace win_app
{
    [Serializable]
    public class SaveFileInfo
    {
        public string GUID { get; set; }
        public int NO { get; set; }
        /// <summary>
        /// 采样率
        /// </summary>
        public double? SampleRate { get; set; }

        /// <summary>
        /// 文件地址
        /// </summary>
        public string Path { get; set; }
        /// <summary>
        /// 速度
        /// </summary>
        public double? Velocity { get; set; }

        /// <summary>
        /// 速度单位
        /// </summary>
        public string VelocityUnit { get; set; }
        /// <summary>
        /// 高度
        /// </summary>
        public double? Height { get; set; }

        /// <summary>
        /// 高度单位
        /// </summary>
        public string HeightUnit { get; set; }
        /// <summary>
        /// 密度
        /// </summary>
        public double? Density { get; set; }

        public string DensityUnit { get; set; }

        public double? Pressure { get; set; }

        public string PressureUnit { get; set; }

        public double? Mach { get; set; }

        public string MachUnit { get; set; }

        public double? ReynoldsNumber { get; set; }

        public string TestType { get; set; }


        public string FileName { get; set; }

        public double? Variable { get; set; }
        public string DataType { get; set; }
        public MatrixXd Data { get; set; }

        /// <summary>
        /// 处理后数据
        /// </summary>
        public List<SensorData> CLData { get; set; }


        public bool IsTimeIntercept { get; set; }

        public bool IsFreIntercept { get; set; }

        public ObservableCollection<SaveLineCharts> YSCharts { get; set; }

        public ObservableCollection<SaveLineCharts> PYCharts { get; set; }

        public bool IsJQSJ { get; set; }

        public List<ModalData> LBCZYDSelectDataList { get; set; }
        public double? LBCZYDVelocity { get; set; }

        public List<ModalData> CZYDSelectDataList { get; set; }
        public double? CZYDVelocity { get; set; }

        public double? ARMAVelocity { get; set; }

        public double? ZNWTVelocity { get; set; }

        public DDYCResult DDYCResult { get; set; }

        public List<XYJS> DDYCXYJS { get; set; }
        public MatrixXd QDLSJ { get; set; }

        public DDYCParams DDYCParams { get; set; }

        public ARMAParams ARMAParams { get; set; }

        public List<ModalData> ZNWTParams { get; set; }

    }
}
