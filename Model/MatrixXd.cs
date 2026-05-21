using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace win_app
{
    [Serializable]
    public class MatrixXd
    {
        public int rows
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
        public List<List<double>> data { get; set; }
        public int cols
        {
            get
            {
                if (data != null && data.Count > 0)
                {
                    return data[0].Count;
                }
                else
                {
                    return 0;
                }
            }
        }
        public static List<double> GetColList(MatrixXd data, int colNum)
        {
            List<double> col = new List<double>();
            if (colNum > data.cols - 1|| colNum<0)
            {
                return col;
            }
            for(var i=0;i<data.data.Count; i++)
            {
                col.Add(data.data[i][colNum]);
            }
            return col;
        }

      

        public static MatrixXd RowsColsSwap(MatrixXd data)
        {
            MatrixXd mat = new MatrixXd();
            mat.data = new List<List<double>>();
            for(int i = 0; i < data.cols; i++)
            {
                List<double> row = new List<double>();
                for(int j = 0; j < data.rows; j++)
                {
                    row.Add(data.data[j][i]);
                }
                mat.data.Add(row);
            }
            return mat;
        }

    }



   
}
