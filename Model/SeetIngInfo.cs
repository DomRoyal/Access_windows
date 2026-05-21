using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace win_app
{
    [Serializable]
    public static class SeetIngInfo
    {
        public static string FontSizeStr { get; set; }

        public static double FontSize
        {
            get
            {
                if (FontSizeStr == "大")
                {
                    return 20;
                }
                else if (FontSizeStr == "小") {
                    return 12;
                }
                else
                {
                    return 16;
                }
            }
        }


    }
}
