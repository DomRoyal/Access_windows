using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace win_app
{
    [Serializable]
    public class Project
    {
        public string ProjectName { get; set; }

        public string Password { get; set; }

        public int? Step { get; set; }

        public string CreateTime { get; set; }

        public string EditTime { get; set; }

        public string DataPath { get; set; }
        public string GUID { get; set; }


        public int? ID { get; set; }

        public string Name { get; set; }


        public int? ModeNum { get; set; }

        public string LBCZYD { get; set; }

        public string CZYD { get; set; }

        public List<ResultShowModel> DDYC { get; set; }

        public string ZNWT { get; set; }

        public string ARMA { get; set; }

        public List<ModalData> ZNWTParams { get; set; }

        public string SYLX { get; set; }

        public double? Height
        {
            get
            {
                if (HeightDW == "Km")
                {
                    return _Height * 1000;
                }else
                {
                    return _Height;
                }
            }
            set
            {
                _Height = value;
            }
        }

        public string HeightDW { get; set; }


        private double? _Height { get; set; }


        public string SYCS
        {
            get
            {
                if (SYLX == "高速风洞试验")
                {
                    return "动压";
                }
                else
                {
                    return "速度";
                }
            }
        }
    }
}
