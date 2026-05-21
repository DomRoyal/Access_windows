using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Runtime.Serialization.Formatters.Binary;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Markup;
using System.Windows.Media;
using System.Reflection;

namespace win_app
{
    [Serializable]
    public class FileInfo : INotifyPropertyChanged
    {
        public string GUID { get; set; }
        public int NO { get; set; }
        /// <summary>
        /// 采样率
        /// </summary>
        public double SampleRate { get { return _SampleRate; } set { _SampleRate = value; OnPropertyChanged(nameof(SampleRate)); } }
        private double _SampleRate { get; set; }

        /// <summary>
        /// 文件地址
        /// </summary>
        public string Path { get { return _Path; } set { _Path = value; OnPropertyChanged(nameof(Path)); } }
        private string _Path { get; set; }
        /// <summary>
        /// 速度
        /// </summary>
        /// 


        public double? ZKVelocity
        {
            get
            {
                if (ProjectInfo.Project.SYLX == "低速风洞试验")
                {
                    if (DSFDSDDW == "m/s")
                    {
                        return DSFDSD;
                    }
                    else if (DSFDSDDW == "Km/h")
                    {
                        return (1 / 3.6) * DSFDSD;
                    }
                }
                else if (ProjectInfo.Project.SYLX == "高速风洞试验")
                {
                    if (GSFDDYDW == "Pa")
                    {
                        return GSFDDY;
                    }
                    else if (GSFDDYDW == "Kpa")
                    {
                        return GSFDDY * 1000;
                    }
                }
                else if (ProjectInfo.Project.SYLX == "飞行试验")
                {
                    if (FXSYSDLX == "真空速")
                    {
                        if (FXSYSD.HasValue)
                        {
                            double? sd = null;
                            if (FXSYSDDW == "m/s")
                            {
                                sd= FXSYSD;
                            }
                            else if (DSFDSDDW == "Km/h")
                            {
                                sd= (1 / 3.6) * FXSYSD;
                            }
                            if (!Mach.HasValue)
                            {
                                double ma = IFlutter.Flight_VtoMa(ProjectInfo.Project.Height.GetValueOrDefault(), sd.GetValueOrDefault());
                                Seeting maseeting = DataCommon.GetSeetingByCode("MHRund");
                                int mr = 4;
                                if (maseeting != null)
                                {
                                    mr = int.Parse(maseeting.Value);
                                }
                                Mach =Math.Round( ma,mr);
                            }
                            Seeting seeting = DataCommon.GetSeetingByCode("SDRund");
                            int r = 4;
                            if (seeting != null)
                            {
                                r = int.Parse(seeting.Value);
                            }
                            return Math.Round( sd.GetValueOrDefault(),r);
                        }
                        else if (Mach.HasValue && ProjectInfo.Project.Height.HasValue)
                        {
                            double sd = IFlutter.Flight_MatoV(ProjectInfo.Project.Height.GetValueOrDefault(), Mach.GetValueOrDefault());
                            Seeting seeting = DataCommon.GetSeetingByCode("SDRund");
                            int r = 4;
                            if (seeting != null)
                            {
                              r=int.Parse(seeting.Value);
                            }
                            FXSYSD = Math.Round(sd, r);
                            FXSYSDDW = "m/s";
                            return sd;
                        }
                    }
                    else if (FXSYSDLX == "校准空速")
                    {
                        double? sd = null;
                        if (FXSYSD.HasValue)
                        {
                            if (FXSYSDDW == "m/s")
                            {
                                sd = FXSYSD.GetValueOrDefault();
                            }
                            else if (DSFDSDDW == "Km/h")
                            {
                                sd = (1 / 3.6) * FXSYSD.GetValueOrDefault(); ;
                            }

                        }
                        if (sd.HasValue)
                        {
                            double zks = IFlutter.Flight_VctoV(ProjectInfo.Project.Height.GetValueOrDefault(), sd.GetValueOrDefault());
                            if (!Mach.HasValue)
                            {
                                double ma = IFlutter.Flight_VtoMa(ProjectInfo.Project.Height.GetValueOrDefault(), zks);
                                Seeting maseeting = DataCommon.GetSeetingByCode("MHRund");
                                int mr = 4;
                                if (maseeting != null)
                                {
                                    mr = int.Parse(maseeting.Value);
                                }
                                Mach = Math.Round(ma, mr);
                            }
                            Seeting seeting = DataCommon.GetSeetingByCode("SDRund");
                            int r = 4;
                            if (seeting != null)
                            {
                                r = int.Parse(seeting.Value);
                            }
                            return Math.Round(zks,r);
                        }
                    }
                    else if (FXSYSDLX == "当量空速")
                    {
                        double? sd = null;
                        if (FXSYSD.HasValue)
                        {
                            if (FXSYSDDW == "m/s")
                            {
                                sd = FXSYSD.GetValueOrDefault();
                            }
                            else if (DSFDSDDW == "Km/h")
                            {
                                sd = (1 / 3.6) * FXSYSD.GetValueOrDefault(); ;
                            }

                        }
                        if (sd.HasValue)
                        {
                            double zks = IFlutter.Flight_VetoV(ProjectInfo.Project.Height.GetValueOrDefault(), sd.GetValueOrDefault());
                            if (!Mach.HasValue)
                            {
                                double ma = IFlutter.Flight_VtoMa(ProjectInfo.Project.Height.GetValueOrDefault(), zks);
                                Seeting maseeting = DataCommon.GetSeetingByCode("MHRund");
                                int mr = 4;
                                if (maseeting != null)
                                {
                                    mr = int.Parse(maseeting.Value);
                                }
                                Mach =Math.Round( ma,mr);
                            }
                            Seeting seeting = DataCommon.GetSeetingByCode("SDRund");
                            int r = 4;
                            if (seeting != null)
                            {
                                r = int.Parse(seeting.Value);
                            }
                            return Math.Round(zks, r);
                        }
                    }
                }
                return null;
            }
        }

        public double? Velocity
        {
            get
            {
                if (ZKVelocity.HasValue)
                {
                    return ZKVelocity;
                }
                else
                {
                    return _Velocity;
                }
                ;
            }
            set { _Velocity = value; OnPropertyChanged(nameof(VelocityUnit)); }
        }

        private double? _Velocity { get; set; }
        /// <summary>
        /// 速度单位
        /// </summary>
        public string VelocityUnit { get { return _VelocityUnit; } set { _VelocityUnit = value; OnPropertyChanged(nameof(VelocityUnit)); } }
        private string _VelocityUnit { get; set; }
        /// <summary>
        /// 高度
        /// </summary>
        public double? Height { get { return _Height; } set { _Height = value; OnPropertyChanged(nameof(Height)); } }
        private double? _Height { get; set; }

        /// <summary>
        /// 高度单位
        /// </summary>
        public string HeightUnit { get { return _HeightUnit; } set { _HeightUnit = value; OnPropertyChanged(nameof(HeightUnit)); } }
        private string _HeightUnit { get; set; }
        /// <summary>
        /// 密度
        /// </summary>
        public double? Density { get { return _Density; } set { _Density = value; OnPropertyChanged(nameof(Density)); } }
        private double? _Density { get; set; }
        /// <summary>
        /// 密度单位
        /// </summary>
        public string DensityUnit { get { return _DensityUnit; } set { _DensityUnit = value; OnPropertyChanged(nameof(DensityUnit)); } }
        private string _DensityUnit { get; set; }
        /// <summary>
        /// 动压
        /// </summary>
        public double? Pressure { get { return _Pressure; } set { _Pressure = value; OnPropertyChanged(nameof(Pressure)); } }
        private double? _Pressure { get; set; }
        /// <summary>
        /// 动压单位
        /// </summary>
        public string PressureUnit { get { return _PressureUnit; } set { _PressureUnit = value; OnPropertyChanged(nameof(PressureUnit)); } }
        private string _PressureUnit { get; set; }
        /// <summary>
        /// 马赫
        /// </summary>
        public double? Mach { get { return _Mach; } set { _Mach = value; OnPropertyChanged(nameof(Mach)); OnPropertyChanged(nameof(Velocity)); } }
        private double? _Mach { get; set; }
        /// <summary>
        /// 马赫单位
        /// </summary>
        public string MachUnit { get { return _MachUnit; } set { _MachUnit = value; OnPropertyChanged(nameof(MachUnit)); } }
        private string _MachUnit { get; set; }
        /// <summary>
        /// 雷诺数
        /// </summary>
        public double? ReynoldsNumber { get { return _ReynoldsNumber; } set { _ReynoldsNumber = value; OnPropertyChanged(nameof(ReynoldsNumber)); } }
        private double? _ReynoldsNumber { get; set; }
        /// <summary>
        /// 实验类型
        /// </summary>
        public string TestType { get { return _TestType; } set { _TestType = value; OnPropertyChanged(nameof(TestType)); } }
        private string _TestType { get; set; }

        public string FileName { get { return _FileName; } set { _FileName = value; OnPropertyChanged(nameof(FileName)); } }
        private string _FileName { get; set; }
        /// <summary>
        /// 变量值
        /// </summary>
        public double? Variable { get { return _Variable; } set { _Variable = value; OnPropertyChanged(nameof(Variable)); } }
        private double? _Variable { get; set; }

        public string DataType { get { return _DataType; } set { _DataType = value; OnPropertyChanged(nameof(DataType)); } }
        private string _DataType { get; set; }
        /// <summary>
        /// 数据
        /// </summary>
        public MatrixXd Data { get { return _Data; } set { _Data = value; OnPropertyChanged(nameof(Data)); } }
        private MatrixXd _Data { get; set; }



        public double? DSFDSD { get { return _DSFDSD; } set { _DSFDSD = value; OnPropertyChanged(nameof(DSFDSD)); OnPropertyChanged(nameof(Velocity)); } }
        private double? _DSFDSD { get; set; }

        public string DSFDSDDW { get { return _DSFDSDDW; } set { _DSFDSDDW = value; OnPropertyChanged(nameof(DSFDSDDW)); OnPropertyChanged(nameof(Velocity)); } }
        private string _DSFDSDDW { get; set; }


        public double? GSFDDY { get { return _GSFDDY; } set { _GSFDDY = value; OnPropertyChanged(nameof(GSFDDY)); OnPropertyChanged(nameof(Velocity)); } }
        private double? _GSFDDY { get; set; }

        public string GSFDDYDW { get { return _GSFDDYDW; } set { _GSFDDYDW = value; OnPropertyChanged(nameof(GSFDDYDW)); OnPropertyChanged(nameof(Velocity)); } }
        private string _GSFDDYDW { get; set; }

        private string _FXSYSDLX { get; set; }

        public string FXSYSDLX { get { return _FXSYSDLX; } set { _FXSYSDLX = value; OnPropertyChanged(nameof(FXSYSDLX)); OnPropertyChanged(nameof(Velocity)); } }

        private double? _FXSYSD { get; set; }

        public double? FXSYSD { get { return _FXSYSD; } set { _FXSYSD = value; OnPropertyChanged(nameof(FXSYSD)); OnPropertyChanged(nameof(Velocity)); } }


        public string FXSYSDDW { get { return _FXSYSDDW; } set { _FXSYSDDW = value; OnPropertyChanged(nameof(FXSYSDDW)); OnPropertyChanged(nameof(Velocity)); } }
        private string _FXSYSDDW { get; set; }


        public int SFJQ { get; set; }

        public int SFXYFX { get; set; }

        public string SFJQStr
        {
            get
            {
                if (SFJQ == 1)
                {
                    return "是";
                }
                else
                {
                    return "否";
                }
            }
        }
        public string SFXYFXStr
        {
            get
            {
                if (SFXYFX == 1)
                {
                    return "是";
                }
                else
                {
                    return "否";
                }
            }
        }


        /// <summary>
        /// 处理后数据
        /// </summary>
        public List<SensorData> CLData { get; set; }

        public bool IsTimeIntercept { get; set; }

        public bool IsFreIntercept { get; set; }

        public MatrixXd CLDataByMatrixXd
        {
            get
            {
                MatrixXd data = new MatrixXd();
                data.data = new List<List<double>>();
                if (CLData != null && CLData.Count > 0)
                {
                    data.data.Add(MatrixXd.GetColList(CLData[0].Data, 0));
                    foreach (var item in CLData)
                    {
                        data.data.Add(MatrixXd.GetColList(item.Data, 1));
                    }
                    MatrixXd ndata = MatrixXd.RowsColsSwap(data);
                    return ndata;
                }
                else
                {
                    return data;
                }

            }
        }


        public string Name
        {
            get; set;
        }

        public ObservableCollection<LineCharts> YSCharts { get; set; }

        public ObservableCollection<LineCharts> PYCharts { get; set; }

        public string ChangeMethod { get; set; }

        public event PropertyChangedEventHandler PropertyChanged;
        protected virtual void OnPropertyChanged(string propertyName)
        {
            if (PropertyChanged != null)
            {
                PropertyChanged.Invoke(this, new PropertyChangedEventArgs(propertyName));

            }
        }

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

        public FileInfo DeepCopy()
        {
            FileInfo newPerson = new FileInfo();

            // 使用反射获取所有属性，并进行赋值
            PropertyInfo[] properties = this.GetType().GetProperties();
            foreach (var property in properties)
            {
                if (property.CanWrite)
                {
                    if (property.PropertyType.IsValueType || property.PropertyType == typeof(string))
                    {
                        property.SetValue(newPerson, property.GetValue(this));
                    }
                    else
                    {
                        // 如果是引用类型，则递归进行拷贝
                        object copiedValue = property.GetValue(this);
                        if (copiedValue != null)
                        {
                            object newValue = copiedValue.GetType().GetMethod("DeepCopy").Invoke(copiedValue, null);
                            property.SetValue(newPerson, newValue);
                        }
                    }
                }
            }

            return newPerson;
        }

    }
}
