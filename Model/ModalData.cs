using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace win_app
{
    [Serializable]
    public class ModalData
    {
        public int JS { get; set; }
        public string FileGUID { get; set; }
        public string GUID { get; set; }
        public string SensorName { get; set; }
        public string FileName { get; set; }
        public string ZNName { get; set; }

        public bool ZNIsCheck { get; set; }

        public double? ZNData { get; set; }
        public string PLName { get; set; }

        public bool PLIsCheck { get; set; }

        public double? PLData { get; set; }

        public double? Velocity { get; set; }

        public string VelocityUnit { get; set; }

        public string OnlyGuid { get
            {
                return GUID + ZNName;
            } }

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


    }
}
