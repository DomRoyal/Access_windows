using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace win_app
{
    [Serializable]
    public class DDYCResult
    {
        public MatrixXd PLTX { get; set; }

        public MatrixXd PLTY { get; set; }


        public MatrixXd PLTYSIM { get; set; }

        public MatrixXd SDZNData { get; set; }

        public MatrixXd CZSD { get; set; }

        public MatrixXd CZSDJS { get; set; }
    }
    [Serializable]
    public  class ZNWTResult
    {

        public MatrixXd ParmData { get; set; }
        public double Velocity { get; set; }

        public MatrixXd ChartsX { get; set; }

        public MatrixXd ChartsY { get; set; }
    }

    public class SJJQResult
    {
        public VectorXd X { get; set; }

        public MatrixXd Y { get; set; }

    }

    public class FFTResult
    {
        public VectorXd X { get; set; }

        public MatrixXd Y { get; set; }

        public MatrixXcd PYData { get; set;}

    }
}
