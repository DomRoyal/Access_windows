using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using Utf8Json;

namespace win_app
{
    [Serializable]
    public class SensorData: INotifyPropertyChanged
    {
        public bool _IsSelected { get; set; }
        public bool IsSelected { get { return _IsSelected; } set { 
                _IsSelected = value; 
                OnPropertyChanged(nameof(IsSelected));
            } }
        public string FileGuid { get; set; }

        public string FileName { get; set; }

        public int FileNO { get; set; }
        public string GUID { get; set; }

        public string Name { get; set; }

      

        public MatrixXd Data { get; set; }

      
        public string DataStr { get; set; }

        public int TimeType { get; set; }

        public bool IsProcess { get; set; }

        public string IsProcessStr
        {
            get
            {
                return IsProcess ? "是" : "否";
            }
        }

        public bool IsProcessData {  get; set; }
        /// <summary>
        /// 步长
        /// </summary>
        public double? TimeStep { get; set; }
        /// <summary>
        /// 总长
        /// </summary>
        public double? TotalTime { get; set; }

        public int? OutDataLength { get; set; }
        public string YSName { get; set; }

        public double SumY { get; set; }

        public string ProcessingMethod { get; set; }

        public string ProcessingMethodStr
        {
            get
            {
                if (ProcessingMethod == "1") {
                    return "自然激励";
                }
                if (ProcessingMethod == "2")
                {
                    return "随机减量";
                }
                return null;
            }
        }

        public VectorXd ZN { get; set; }

        public VectorXd PL { get; set; }


        public bool IsChecked { get; set; }


        public string MTSBFF { get; set; }

        public int? MTSBMTS { get; set; }

        public int? MTSBKSSJXH { get; set; }

        public int? MTSBSJGS { get; set; }


        public double? ARMAVelocity { get; set; }

        public ARMAParams ARMAParams { get; set; }

        public event PropertyChangedEventHandler PropertyChanged;
        protected virtual void OnPropertyChanged(string propertyName)
        {
            if (PropertyChanged != null)
            {
                PropertyChanged.Invoke(this, new PropertyChangedEventArgs(propertyName));

            }
        }

        public SensorData DeepCopyNoData()
        {
            SensorData newPerson = new SensorData();

            // 使用反射获取所有属性，并进行赋值
            PropertyInfo[] properties = this.GetType().GetProperties();
            foreach (var property in properties)
            {
                if (property.CanWrite&& property.Name!= "Data")
                {
                    object copiedValue = property.GetValue(this);

                    property.SetValue(newPerson, copiedValue);
                }
            }

            return newPerson;
        }
      
        public string SJCLFF { get; set; }

        public string XYFXFF { get; set; }

        public string XYFXSCCD { get; set; }


    }
}
