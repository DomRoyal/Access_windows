using LiveCharts;
using LiveCharts.Wpf;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using static win_app.Windows.CreateStep1;
using System.Windows.Markup;

namespace win_app
{
    [Serializable]
    public class SaveLineCharts
    {
        public List<double> XTime { get; set; }

        public bool IsResizing { get; set; }

        public List<double> XValues { get; set; }

        public List<double> YValues { get; set; }
        public List<double> DomainData { get; set; }

        public bool IsDragging { get; set; }

        public Point ClickPosition { get; set; }
        public double BoxLeft { get; set; }

        public  double BoxWidth { get; set; }

        public string GUID { get; set; }

        public int FileNO { get; set; }

        public string FileGUID { get; set; }

    }


}
