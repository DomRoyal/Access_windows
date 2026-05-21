using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Security.Permissions;
using System.Text;
using System.Threading.Tasks;

namespace win_app
{

    public static class CommonUnit
    {
        /// <summary>
        /// 速度
        /// </summary>
        public static ObservableCollection<string> Velocity
        {
            get
            {
                return new ObservableCollection<string>() { "m/s", "Km/h" };
            }
        }
        /// <summary>
        /// 高度
        /// </summary>
        public static ObservableCollection<string> Height
        {
            get
            {
                return new ObservableCollection<string>() { "m", "Km" };
            }
        }
        /// <summary>
        /// 密度
        /// </summary>
        public static ObservableCollection<string> Density
        {
            get
            {
                return new ObservableCollection<string>() { "kg/m^3", "g/cm^3" };
            }
        }
        /// <summary>
        /// 动压
        /// </summary>
        public static ObservableCollection<string> Pressure

        {
            get
            {
                return new ObservableCollection<string>() { "Pa", "Kpa" };
            }
        }
        /// <summary>
        /// 马赫
        /// </summary>
        public static ObservableCollection<string> Mach

        {
            get
            {
                return new ObservableCollection<string>() { "Ma" };
            }
        }
        /// <summary>
        /// 数据类型
        /// </summary>
        public static ObservableCollection<string> DataType

        {
            get
            {
                return new ObservableCollection<string>() { "位移", "应变", "加速度" };
            }
        }

        public static ObservableCollection<string> FontSizeStr
        {
            get
            {
                return new ObservableCollection<string>() { "大", "中", "小" };
            }
        }
        public static ObservableCollection<string> ChartsLineTyle
        {
            get
            {
                return new ObservableCollection<string>() { "实线", "虚线" };
            }
        }
        public static ObservableCollection<string> ChartsLineThickness
        {
            get
            {
                return new ObservableCollection<string>() { "0.5", "1", "1.5", "2" };
            }
        }
        public static ObservableCollection<string> Acceleration
        {
            get
            {
                return new ObservableCollection<string>() { "m^2/s", "km^2/s" };
            }
        }
        public static ObservableCollection<string> WDUnit

        {
            get
            {
                return new ObservableCollection<string>() { "℃", "K" };
            }
        }

        public static ObservableCollection<string> EType

        {
            get
            {
                return new ObservableCollection<string>() { "低速风洞试验", "高速风洞试验", "飞行试验" };
            }
        }
        public static ObservableCollection<string> VelocityType

        {
            get
            {
                return new ObservableCollection<string>() { "真空速", "校准空速", "当量空速" };
            }
        }
    }

    public class ResultShowModel
    {
        public string Name { get; set; }

        public string YCFF { get; set; }

        public double? CZSD { get; set; }

        public double? CZPL { get; set; }

        public double? DY { get; set; }

        public double? JS { get; set; }

        public double? CZSDRound
        {
            get
            {
                Seeting sdr = DataCommon.GetSeetingByCode("SDRund");
                return Math.Round(CZSD.GetValueOrDefault(), int.Parse(sdr.Value));
            }
        }

        public double? CZPLRund
        {
            get
            {
                if (CZPL.HasValue)
                {
                    Seeting plr = DataCommon.GetSeetingByCode("PLRund");
                    return Math.Round(CZPL.GetValueOrDefault(), int.Parse(plr.Value));
                }
                else
                {
                    return null;
                }
               

            }
        }
    }

    public class ChartsStrModel
    {
        public string X { get; set; }
        public double Y { get; set; }
    }

    public class XYJS
    {
        public double NAJS { get; set; }

        public double NBJS { get; set; }

        public double WC { get; set; }
    }

    public class OnAnalysis
    {
        public string FileGUID { get; set; }
        public double Velocity { get; set; }

        public double ResultData { get; set; }

        public string FileName { get; set; }

        public string SensorName { get; set; }

        string SGUID { get; set; }

        public string VelocityStr
        {
            get
            {
                if (ProjectInfo.Project.SYLX == "高速风洞试验")
                {
                    return Velocity.ToString() + "pa";
                }
                else
                {
                    return Velocity.ToString() + "m/s";
                }
            }
        }

        public double ResultDataRund
        {
            get
            {
                Seeting csr = DataCommon.GetSeetingByCode("CSRund");
                return Math.Round(ResultData, int.Parse(csr.Value));
            }
        }
    }

    //public class FileData
    //{
    //    public string FilePath { get; set; }

    //    public string FileName { get; set; }
    //}
}
