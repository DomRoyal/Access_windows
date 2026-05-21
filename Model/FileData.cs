using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace win_app
{
    public class FileData
    {
        public string GUID { get; set; }
        public string Name { get; set; }

        public int TimeType { get; set; }
        public double CYL { get; set; }
        public List<double> Data { get; set; }
        public List<string> Time { get; set; }

    }
}
