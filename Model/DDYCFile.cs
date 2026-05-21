using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace win_app
{
    public class DDYCFile
    {
        public string Name { get; set; }

        public MatrixXd Data { get; set; }
    }

    public class DDYCFileString
    {
        public string Name { get; set; }

        public List<string> RowString { get; set; }
    }
}
