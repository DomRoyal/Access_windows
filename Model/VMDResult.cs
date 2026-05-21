using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace win_app
{
    [Serializable]
    public class VMDResult
    {
      public  MatrixXd u { get; set; }
      public   MatrixXcd u_hat { get; set; }
        public MatrixXd omega { get; set; }
    }
}
