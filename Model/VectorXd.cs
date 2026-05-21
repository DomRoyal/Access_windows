using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace win_app
{
    [Serializable]
    public class VectorXd
    {

        public int size
        {
            get
            {
                if (data != null && data.Count > 0)
                {
                    return data.Count;
                }
                else
                {
                    return 0;
                }
            }
        }

        public List<double> data { get; set; }
    }
}
