using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace win_app
{
    [Serializable]
    public class MatrixXcd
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

        public List<List<Plural>> data { get; set; }

        public static MatrixXcd RowsColsSwap(MatrixXcd data)
        {
            MatrixXcd mat = new MatrixXcd();
            mat.data = new List<List<Plural>>();
            for (int i = 0; i < data.cols; i++)
            {
                List<Plural> row = new List<Plural>();
                for (int j = 0; j < data.rows; j++)
                {
                    row.Add(data.data[j][i]);
                }
                mat.data.Add(row);
            }
            return mat;
        }

        public static List<Plural> GetColList(MatrixXcd data, int colNum)
        {
            List<Plural> col = new List<Plural>();
            if (colNum > data.cols - 1 || colNum < 0)
            {
                return col;
            }
            for (var i = 0; i < data.data.Count; i++)
            {
                col.Add(data.data[i][colNum]);
            }
            return col;
        }
    }
}
