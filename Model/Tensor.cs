using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace win_app
{
    [Serializable]
    public class Tensor
    {
        public List<List<List<double>>> Data {  get; set; }
    }
}
