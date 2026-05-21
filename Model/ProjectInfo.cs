using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using win_app.Model;

namespace win_app
{
    [Serializable]
    public static class ProjectInfo
    {
        public static Project Project { get; set; }
        //public static string ProjectName { get; set; }

        //public static string Password { get; set; }

        //public static int? Step { get; set; }

        //public static string CreateTime { get; set; }

        //public static string DataPath{ get; set; }
        //public static string GUID { get; set; }


        //public static int? ID { get; set; }

        //public static string Name { get; set; }


        //public static int? ModeNum { get; set; }

        //public static string LBCZYD { get; set; }

        //public static string CZYD { get; set; }

        //public static string DDYC { get; set; }

        //public static string ZNWT { get; set; }

        //public static string ARMA { get; set; }
     
       
        public  static  void Clear()
        {
            Project = new Project();
           MainW.ManWindow.ClearProject();

        }

    }
}
