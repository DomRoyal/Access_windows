using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Media3D;
using win_app.Windows;
using MathNet.Numerics.LinearAlgebra;
using MathNet.Numerics.LinearAlgebra.Double;
using MathNet.Numerics.LinearAlgebra.Factorization;
namespace win_app
{
    public static class IFlutter
    {
        /// <summary>
        /// 鲁棒颤振裕度法(通过)
        /// </summary>
        /// <param name="f1"></param>
        /// <param name="g1"></param>
        /// <param name="f2"></param>
        /// <param name="g2"></param>
        /// <returns></returns>
        [DllImport("flutter_soft.dll", CallingConvention = CallingConvention.Cdecl, EntryPoint = "CZYD")]
        public static extern double CZYD(double f1, double g1, double f2, double g2, ref IntPtr ptr);
        public static async Task<double?> CZYD(double f1, double g1, double f2, double g2)
        {
            try
            {
                Common.ShowLoading();
                IntPtr res = new IntPtr();
                double d = 0;
                await Task.Run(() =>
                {
                    d = CZYD(f1, g1, f2, g2, ref res);
                });
                Common.CloseLoading();
                if (d != 0)
                {
                    return d;
                }
                else
                {
                    string a = Marshal.PtrToStringAnsi(res);
                    throw new Exception(a);
                }
            }
            catch (Exception e)
            {
                Common.CloseLoading();
                throw new Exception("计算失败：" + e.Message);
            }
        }
        /// <summary>
        /// 颤振余度法(通过)
        /// </summary>
        /// <param name="f1"></param>
        /// <param name="f2"></param>
        /// <param name="f3"></param>
        /// <param name="f4"></param>
        /// <returns></returns>
        [DllImport("flutter_soft.dll", CallingConvention = CallingConvention.Cdecl, EntryPoint = "DTFM")]
        public static extern double DTFM(double f1, double g1, double f2, double g2, ref IntPtr ptr);
        public static async Task<double?> DTFM(double f1, double g1, double f2, double g2)
        {
            try
            {
                IntPtr res = new IntPtr();
                double d = 0;
                Common.ShowLoading();
                await Task.Run(() =>
                {
                    d = DTFM(f1, g1, f2, g2, ref res);
                });
                Common.CloseLoading();
                if (d != 0)
                {
                    return d;
                }
                else
                {
                    string a = Marshal.PtrToStringAnsi(res);
                    throw new Exception(a);
                }
            }
            catch (Exception e)
            {
                Common.CloseLoading();
                throw new Exception("计算失败：" + e.Message);
            }
        }

        /// <summary>
        /// 傅里叶正变换
        /// </summary>
        /// <param name="signal_json">VectorXd</param>
        /// <param name="nfft">默认-1</param>
        /// <returns></returns>
        [DllImport("flutter_soft.dll", CallingConvention = CallingConvention.Cdecl, EntryPoint = "FFT_lvbo")]
        private static extern int FFT_lvbo(string signal_json, double fre, ref IntPtr plotx, ref IntPtr ploty, ref IntPtr res);
        public static async Task<FFTResult> FFT_lvbo(MatrixXd data, double cyl)
        {
            try
            {
                FFTResult result = new FFTResult();
                string jdata = Common.JsonSerializer(data);
                IntPtr res1 = new IntPtr();
                IntPtr res2 = new IntPtr();
                IntPtr res3 = new IntPtr();
                int s = 0;
                // Common.ShowLoading();
                await Task.Run(() =>
                {
                    s = FFT_lvbo(jdata, cyl, ref res1, ref res2, ref res3);
                });
                // Common.CloseLoading();
                string a = Marshal.PtrToStringAnsi(res1);
                string b = Marshal.PtrToStringAnsi(res2);
                string c = Marshal.PtrToStringAnsi(res3);
                if (s == 1)
                {
                    VectorXd x = Common.DeserializeObject<VectorXd>(a);
                    MatrixXd y = Common.DeserializeObject<MatrixXd>(b);
                    MatrixXcd pydata = Common.DeserializeObject<MatrixXcd>(c);
                    result.X = x;
                    result.Y = y;
                    result.PYData = pydata;
                }
                else
                {
                    throw new Exception(a + b + c);
                }
                return result;
            }
            catch (Exception e)
            {
                Common.CloseLoading();
                throw new Exception("计算失败：" + e.Message);
            }
        }
        /// <summary>
        /// ARMA方法
        /// </summary>
        /// <param name="A_json"></param>
        /// <param name="num_modal"></param>
        /// <returns></returns>
        [DllImport("flutter_soft.dll", CallingConvention = CallingConvention.Cdecl, EntryPoint = "Flutterpara")]
        public static extern double Flutterpara(string data, int na, int nb, ref IntPtr msg);

        public static async Task<double?> Flutterpara(MatrixXd data, int na, int nb)
        {
            try
            {
                string A_json = Common.JsonSerializer(data);
                IntPtr res = new IntPtr();
                double s = 0;
                Common.ShowLoading();
                await Task.Run(() =>
                {
                    s = Flutterpara(A_json, na, nb, ref res);
                });
                Common.CloseLoading();
                string a = Marshal.PtrToStringAnsi(res);
                if (s != 0 && !Double.IsNaN(s))
                {
                    return s;
                }
                else
                {
                    throw new Exception(a);
                }
            }
            catch (Exception ex)
            {
                Common.CloseLoading();
                throw new Exception("计算失败：" + ex.Message);
            }
        }



        /// <summary>
        /// 傅里叶逆变换
        /// </summary>
        /// <param name="signal_json"></param>
        /// <param name="nfft"></param>
        /// <returns></returns>
        [DllImport("flutter_soft.dll", CallingConvention = CallingConvention.Cdecl, EntryPoint = "IFFT_lvbo")]
        public static extern int IFFT_lvbo(string signal_json, double nfft, ref IntPtr res);
        /// <summary>
        /// 
        /// </summary>
        /// <param name="data"></param>
        /// <param name="nfft">变换因子，默认=-1</param>
        /// <returns></returns>
        public static async Task<VectorXd> IFFT_lvbo(VectorXcd data, double nfft)
        {
            try
            {

                VectorXd xd = null;
                string jdata = Common.JsonSerializer(data);
                IntPtr res = new IntPtr();
                int s = 0;
                Common.ShowLoading();
                await Task.Run(() =>
                {
                    s = IFFT_lvbo(jdata, nfft, ref res);
                });
                Common.CloseLoading();
                if (s == 1)
                {
                    string a = Marshal.PtrToStringAnsi(res);
                    xd = Common.DeserializeObject<VectorXd>(a);
                }
                return xd;
            }
            catch (Exception ex)
            {
                Common.CloseLoading();
                throw new Exception("计算失败:" + ex.Message);
            }

        }



        /// <summary>
        /// ITD方法
        /// 
        /// </summary>
        [DllImport("flutter_soft.dll", CallingConvention = CallingConvention.Cdecl, EntryPoint = "ITD")]
        public static extern int ITD(string inputdata, int nm, double f, ref IntPtr zn, ref IntPtr pl);
        public static async Task<List<VectorXd>> IDT(MatrixXd data, int nm, double f)
        {
            try
            {
                List<VectorXd> xd = new List<VectorXd>();
                string jdata = Common.JsonSerializer(data);
                IntPtr res1 = new IntPtr();
                IntPtr res2 = new IntPtr();
                int s = 0;
                Common.ShowLoading();
                await Task.Run(() =>
                {
                    s = ITD(jdata, nm, f, ref res1, ref res2);
                });
                Common.CloseLoading();
                string a = Marshal.PtrToStringAnsi(res1);
                string b = Marshal.PtrToStringAnsi(res2);
                if (s == 1)
                {
                    VectorXd zn = Common.DeserializeObject<VectorXd>(a);
                    VectorXd pl = Common.DeserializeObject<VectorXd>(b);
                    xd.Add(zn);
                    xd.Add(pl);
                }
                else
                {
                    Common.CloseLoading();
                    throw new Exception(a);
                }
                return xd;

            }
            catch (Exception e)
            {
                Common.CloseLoading();
                throw new Exception("计算错误：" + e.Message);
            }
        }
        /// <summary>
        /// MP方法
        /// </summary>
        /// <param name="data_json"></param>
        /// <returns></returns>
        [DllImport("flutter_soft.dll", CallingConvention = CallingConvention.Cdecl, EntryPoint = "MP")]
        public static extern int MP(string inputdata, int nm, double f, ref IntPtr zn, ref IntPtr pl);
        public static async Task<List<VectorXd>> MP(MatrixXd data, int nm, double f)
        {
            try
            {
                List<VectorXd> xd = new List<VectorXd>();
                string jdata = Common.JsonSerializer(data);
                IntPtr res1 = new IntPtr();
                IntPtr res2 = new IntPtr();
                int s = 0;
                Common.ShowLoading(1800000);
                await Task.Run(() =>
                {
                    s = MP(jdata, nm, f, ref res1, ref res2);
                });
                Common.CloseLoading();
                string a = Marshal.PtrToStringAnsi(res1);
                string b = Marshal.PtrToStringAnsi(res2);
                if (s == 1)
                {
                    VectorXd zn = Common.DeserializeObject<VectorXd>(a);
                    VectorXd pl = Common.DeserializeObject<VectorXd>(b);
                    xd.Add(zn);
                    xd.Add(pl);
                }
                else
                {
                    throw new Exception(a);
                }
                return xd;

            }
            catch (Exception e)
            {
                Common.CloseLoading();
                throw new Exception("计算错误：" + e.Message);
            }
        }

        public static async Task<List<VectorXd>> MPS(MatrixXd data, int mn, double f)
        {
            List<VectorXd> xd = new List<VectorXd>();

            List<double> b = MatrixXd.GetColList(data, 1);
            double average = b.Average();
            for (int i = 0; i < b.Count; i++)
            {
                b[i] = b[i] - average;
            }
            int nm = 2 * mn;
            int n = (int)(b.Count / 2);
            List<double> h = b.Take(2 * n).ToList();
            double dt = 1 / f;
            int L = n;
            double[,] Y_hankel = new double[2 * n - L, L + 1];

            int h_index = 0;
            for (int i = 0; i < 2 * n - L; i++)
            {
                h_index = i;
                for (int j = 0; j < L + 1; j++)
                {
                    Y_hankel[i, j] = h[h_index];
                    h_index += 1;
                }
            }
            var matrix = DenseMatrix.OfArray(Y_hankel);
            var svd = matrix.Svd();

            var U = svd.U;       // 左奇异向量矩阵
            var S = svd.W;       // 奇异值对角矩阵
            var V = svd.VT.Transpose();     // 右奇异向量矩阵的转置

            Matrix<double> Vs = Common.GetMatrixLeftCols(V, nm);
            Matrix<double> V1 = Common.GetMatrixTopRows(Vs, L);
            Matrix<double> V2 = Common.GetMatrixBittomRows(Vs, L);

            Matrix<double> Y1 = U * Common.GetMatrixLeftCols(S, nm) * V1.Transpose();   //
            Matrix<double> Y2 = U * Common.GetMatrixLeftCols(S, nm) * V2.Transpose();   //

            Matrix<double> Matrixpencil = Y1.PseudoInverse() * Y2;

            var ev = Matrixpencil.Evd();

            // 获取特征值
            var eigValues = ev.EigenVectors;

            return null;
        }

        /// <summary>
        /// 自然激励方法
        /// </summary>
        /// <param name="y_json"></param>
        /// <param name="dt"></param>
        /// <param name="Ts"></param>
        /// <param name="method"></param>
        /// <returns></returns>
        [DllImport("flutter_soft.dll", CallingConvention = CallingConvention.Cdecl, EntryPoint = "NExT")]
        public static extern int NExT(string y_json, int M, double fs, ref IntPtr res1);
        [System.Runtime.ExceptionServices.HandleProcessCorruptedStateExceptions]
        public static async Task<MatrixXd> NExT(MatrixXd data, int cd, double fs)
        {
            try
            {
                IntPtr res1 = new IntPtr();
                string jdata = Common.JsonSerializer(data);
                int s = 0;
                Common.ShowLoading();
                await Task.Run(() =>
                {
                    s = NExT(jdata, cd, fs, ref res1);
                });
                Common.CloseLoading();
                MatrixXd xd = null;
                string a = Marshal.PtrToStringAnsi(res1);
                if (s == 1)
                {
                    xd = Common.DeserializeObject<MatrixXd>(a);
                }
                else
                {
                    throw new Exception(a);
                }
                return xd;
            }
            catch (Exception e)
            {
                Common.CloseLoading();
                throw new Exception("计算失败：" + e.Message);
            }



        }
        /// <summary>
        /// 随机减量方法
        /// </summary>
        /// <param name="data_json"></param>
        /// <returns></returns>
        [DllImport("flutter_soft.dll", CallingConvention = CallingConvention.Cdecl, EntryPoint = "RDT")]
        public static extern int RDT(string data_json, int m, double fs, ref IntPtr out_char);

        /// <summary>
        /// 随机减量方法
        /// </summary>
        /// <param name="data"></param>
        /// <param name="Fs">默认10</param>
        /// <param name="np">默认20</param>
        /// <param name="window">默认20</param>
        /// <param name="noverlap">默认0</param>
        /// <returns></returns>
        public static async Task<MatrixXd> RDT(MatrixXd data, int cd, double fs)
        {
            try
            {
                MatrixXd xd = null;
                string jdata = Common.JsonSerializer(data);
                IntPtr res = new IntPtr();
                int s = 0;
                Common.ShowLoading();
                await Task.Run(() =>
                {
                    s = RDT(jdata, cd, fs, ref res);
                });
                Common.CloseLoading();
                string a = Marshal.PtrToStringAnsi(res);
                if (s == 1)
                {
                    xd = Common.DeserializeObject<MatrixXd>(a);
                }
                else
                {
                    throw new Exception(a);
                }
                return xd;
            }
            catch (Exception e)
            {
                Common.CloseLoading();
                throw new Exception("计算失败：输入参数错误");
            }

        }
        /// <summary>
        /// 变分模态分解
        /// </summary>
        /// <param name="u_json"></param>
        /// <param name="u_hat_json"></param>
        /// <param name="omega_json"></param>
        /// <param name="signal_json"></param>
        /// <param name="alpha"></param>
        /// <param name="tau"></param>
        /// <param name="K"></param>
        /// <param name="DC"></param>
        /// <param name="init"></param>
        /// <param name="tol"></param>
        /// <param name="eps"></param>
        /// <returns></returns>
        [DllImport("flutter_soft.dll", CallingConvention = CallingConvention.Cdecl, EntryPoint = "VMD")]
        public static extern int VMD(string signal_json, double alpha, double tau, int K, int DC, int init, double tol, double eps, ref IntPtr u_char, ref IntPtr u_hat_char, ref IntPtr omega_char);
        public static async Task<VectorXd> VMD(VectorXd signal_json, double alpha, double tau, int K, int DC, int init, double tol, double eps)
        {

            try
            {
                IntPtr res1 = new IntPtr();
                IntPtr res2 = new IntPtr();
                IntPtr res3 = new IntPtr();
                VectorXd result = null;
                string signal = Common.JsonSerializer(signal_json);
                int s = 0;
                Common.ShowLoading();
                await Task.Run(() =>
                {
                    s = VMD(signal, alpha, tau, K, DC, init, tol, eps, ref res1, ref res2, ref res3);
                });
                Common.CloseLoading();
                string u_char = Marshal.PtrToStringAnsi(res1);
                if (s == 1)
                {
                    result = Common.DeserializeObject<VectorXd>(u_char);
                }
                else
                {
                    throw new Exception(u_char);
                }
                return result;
            }
            catch (Exception e)
            {
                Common.CloseLoading();
                throw new Exception("计算失败：输入参数错误");
            }
        }
        /// <summary>
        /// 阻尼外推法
        /// </summary>
        /// <param name="m_currentMethodTemp"></param>
        /// <param name="coeffs0_envTemp"></param>
        /// <param name="iAeroInitialOrderTemp"></param>
        /// <param name="iNumPointsTemp"></param>
        /// <param name="dIn2fit"></param>
        /// <param name="dOut2fitLine"></param>
        /// <returns></returns>
        [DllImport("flutter_soft.dll", CallingConvention = CallingConvention.Cdecl, EntryPoint = "Damping_extrapolation")]
        public static extern double Damping_extrapolation(int Method, int Order, double plot_s, double plot_e, string dIn2fit_char, ref IntPtr plotx, ref IntPtr ploty, ref IntPtr msg);
        public static async Task<ZNWTResult> Damping_extrapolation(int m_currentMethodTemp, int Order, double plot_s, double plot_e, MatrixXd data)
        {
            try
            {
                ZNWTResult result = new ZNWTResult();
                string jdata = Common.JsonSerializer(data);
                IntPtr res1 = new IntPtr();
                IntPtr res2 = new IntPtr();
                IntPtr res3 = new IntPtr();
                double s = 0;
                await Task.Run(() =>
                {
                    s = Damping_extrapolation(m_currentMethodTemp, Order, plot_s, plot_e, jdata, ref res1, ref res2, ref res3);
                });
                Common.CloseLoading();
                string a = Marshal.PtrToStringAnsi(res1);
                string b = Marshal.PtrToStringAnsi(res2);
                string c = Marshal.PtrToStringAnsi(res3);
                if (s != 0)
                {
                    result.Velocity = s;
                    result.ChartsX = Common.DeserializeObject<MatrixXd>(a);
                    result.ChartsY = Common.DeserializeObject<MatrixXd>(b);
                }
                else
                {
                    throw new Exception(c);
                }
                result.ParmData = data;
                return result;
            }
            catch (Exception ex)
            {
                Common.CloseLoading();
                throw new Exception("计算失败：" + ex.Message);
            }
        }

        /// <summary>
        /// 单点预测法-自动寻优
        /// </summary>
        /// <param name="weiyi_json"></param>
        /// <param name="fi_json"></param>
        /// <param name="M_json"></param>
        /// <param name="K_json"></param>
        /// <param name="mode_f_json"></param>
        /// <param name="filt_json"></param>
        /// <returns></returns>
        [DllImport("flutter_soft.dll", CallingConvention = CallingConvention.Cdecl, EntryPoint = "bsxy")]
        public static extern int bsxy(string weiyi_json, string fi_json, string M_json, string K_json, int mtjs, int nazdjs, int nbzdjs, double wcyz, double md, double sd, double cypl, ref IntPtr qdsj, ref IntPtr xywc, ref IntPtr out_char);

        /// <summary>
        ///  单点预测法-自动寻优
        /// </summary>
        public static async Task<List<MatrixXd>> bsxy(MatrixXd weiyi, MatrixXd mtjz, MatrixXd zlsj, MatrixXd gdsj, int mtjs, int nazdjs, int nbzdjs, double wcyz, double md, double sd, double cypl)
        {
            try
            {
                List<MatrixXd> xds = new List<MatrixXd>();
                string a = Common.JsonSerializer(weiyi);
                string b = Common.JsonSerializer(mtjz);
                string c = Common.JsonSerializer(zlsj);
                string d = Common.JsonSerializer(gdsj);
                IntPtr res1 = new IntPtr();
                IntPtr res2 = new IntPtr();
                IntPtr res3 = new IntPtr();
                int s = 0;
                Common.ShowLoading();
                await Task.Run(() =>
                {
                    s = bsxy(a, b, c, d, mtjs, nazdjs, nbzdjs, wcyz, md, sd, cypl, ref res1, ref res3, ref res2);
                });
                Common.CloseLoading();
                string r1 = Marshal.PtrToStringAnsi(res1);
                string r2 = Marshal.PtrToStringAnsi(res2);
                string r3 = Marshal.PtrToStringAnsi(res3);
                if (s == 1)
                {
                    MatrixXd qdlsj = Common.DeserializeObject<MatrixXd>(r1);
                    MatrixXd ycjs = Common.DeserializeObject<MatrixXd>(r2);
                    VectorXd wc = Common.DeserializeObject<VectorXd>(r3);

                    MatrixXd nwc = new MatrixXd();
                    nwc.data = new List<List<double>>();
                    for (int i = 0; i < wc.size; i++)
                    {
                        List<double> row = new List<double>();
                        row.Add(wc.data[i]);
                        nwc.data.Add(row);
                    }
                    xds.Add(qdlsj);
                    xds.Add(ycjs);
                    xds.Add(nwc);
                    return xds;
                }
                else
                {
                    Common.CloseLoading();
                    throw new Exception(r1 + r2 + r3);

                }
            }
            catch (Exception ex)
            {
                Common.CloseLoading();
                throw new Exception("计算失败：" + ex.Message);
            }
        }
        /// <summary>
        /// 单点预测法
        /// </summary>
        /// <param name="nuy"></param>
        /// <param name="nana"></param>
        /// <param name="nbnb"></param>
        /// <param name="nstp"></param>
        /// <param name="dypre0"></param>
        /// <param name="dp"></param>
        /// <param name="M_json"></param>
        /// <param name="K_json"></param>
        /// <param name="uuyy_json"></param>
        /// <param name="strfre_json"></param>
        /// <returns></returns>
        [DllImport("flutter_soft.dll", CallingConvention = CallingConvention.Cdecl, EntryPoint = "ddyc")]
        public static extern int ddyc(int nuy, int nana, int nbnb, int nstp, double dypre0, double dp, double md, double sd, double mh, double cyl, string M_json, string K_json, string uuyy_json, string strfre_json, ref IntPtr pltx_char, ref IntPtr plty_char, ref IntPtr pltysim_char, ref IntPtr vel_char, ref IntPtr out_char);


        public static async Task<DDYCResult> ddyc(int nuy, int nana, int nbnb, int nstp, double dypre0, double dp, double md, double sd, double mh, double cyl, MatrixXd m, MatrixXd k, MatrixXd uuyy, VectorXd strfre)
        {

            try
            {
                DDYCResult result = new DDYCResult();
                string M_json = Common.JsonSerializer(m);
                string K_json = Common.JsonSerializer(k);
                string uuyy_json = Common.JsonSerializer(uuyy);
                string strfre_json = Common.JsonSerializer(strfre);
                IntPtr res1 = new IntPtr();
                IntPtr res2 = new IntPtr();
                IntPtr res3 = new IntPtr();
                IntPtr res4 = new IntPtr();
                IntPtr res5 = new IntPtr();

                int s = 0;
                Common.ShowLoading();
                await Task.Run(() =>
                {
                    s = ddyc(nuy, nana, nbnb, nstp, dypre0, dp, md, sd, mh, cyl, M_json, K_json, uuyy_json, strfre_json, ref res1, ref res2, ref res3, ref res5, ref res4);
                });
                Common.CloseLoading();
                string a = Marshal.PtrToStringAnsi(res1);
                string b = Marshal.PtrToStringAnsi(res2);
                string c = Marshal.PtrToStringAnsi(res3);
                string d = Marshal.PtrToStringAnsi(res4);

                string e = Marshal.PtrToStringAnsi(res5);

                if (s == 1)
                {
                    if (!string.IsNullOrEmpty(a))
                    {
                        MatrixXd r1 = Common.DeserializeObject<MatrixXd>(a);
                        result.PLTX = r1;
                    }
                    if (!string.IsNullOrEmpty(b))
                    {
                        MatrixXd r2 = Common.DeserializeObject<MatrixXd>(b);
                        result.PLTY = r2;
                    }
                    if (!string.IsNullOrEmpty(c))
                    {
                        MatrixXd r3 = Common.DeserializeObject<MatrixXd>(c);

                        result.PLTYSIM = r3;
                    }
                    if (!string.IsNullOrEmpty(d))
                    {
                        MatrixXd r4 = Common.DeserializeObject<MatrixXd>(d);
                        result.SDZNData = r4;
                    }
                    if (!string.IsNullOrEmpty(e))
                    {
                        MatrixXd r5 = Common.DeserializeObject<MatrixXd>(e);
                        result.CZSD = r5;
                    }
                }
                else
                {
                    throw new Exception(a + b + c + d);
                }
                return result;

            }
            catch (Exception ex)
            {
                Common.CloseLoading();
                throw new Exception("计算失败:" + ex.Message);
            }

        }
        /// <summary>
        /// 带通滤波器
        /// </summary>
        /// <param name="fre_signal_json"></param>
        /// <param name="fre_min"></param>
        /// <param name="fre_max"></param>
        /// <returns></returns>
        [DllImport("flutter_soft.dll", CallingConvention = CallingConvention.Cdecl, EntryPoint = "fre_jiequ")]
        public static extern int fre_jiequ(string fre_signal_json, double fre_min, double fre_max, ref IntPtr out_char);

        public static async Task<VectorXcd> fre_jiequ(MatrixXcd data, double fre_min, double fre_max)
        {
            try
            {
                VectorXcd xd = null;
                string jdata = Common.JsonSerializer(data);
                IntPtr res = new IntPtr();
                int s = 0;
                Common.ShowLoading();
                await Task.Run(() =>
                {
                    s = fre_jiequ(jdata, fre_min, fre_max, ref res);
                });
                Common.CloseLoading();
                if (s == 1)
                {
                    string a = Marshal.PtrToStringAnsi(res);
                    xd = Common.DeserializeObject<VectorXcd>(a);
                }
                return xd;
            }
            catch (Exception ex)
            {
                Common.CloseLoading();
                throw new Exception(ex.Message);
            }

        }
        /// <summary>
        /// 时间截取
        /// </summary>
        /// <param name="origin_signal_json"></param>
        /// <param name="low_t"></param>
        /// <param name="up_t"></param>
        /// <returns></returns>
        [DllImport("flutter_soft.dll", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.Cdecl, EntryPoint = "time_jiequ")]

        public static extern int time_jiequ(string origin_signal, double low_t, double up_t, ref IntPtr res1, ref IntPtr res2);


        public static async Task<SJJQResult> time_jiequ(MatrixXd data, double low_t, double up_t)
        {
            try
            {
                SJJQResult result = new SJJQResult();
                Common.ShowLoading();
                string jdata = Common.JsonSerializer(data);
                IntPtr res1 = new IntPtr();
                IntPtr res2 = new IntPtr();
                int s = 0;

                await Task.Run(() =>
                 {
                     s = time_jiequ(jdata, low_t, up_t, ref res1, ref res2);
                 });
                Common.CloseLoading();
                string a = Marshal.PtrToStringAnsi(res1);
                string b = Marshal.PtrToStringAnsi(res2);
                if (s == 1)
                {
                    result.X = Common.DeserializeObject<VectorXd>(a);
                    result.Y = Common.DeserializeObject<MatrixXd>(b);
                }
                else
                {
                    throw new Exception(a + b);
                }
                return result;
            }
            catch (Exception ex)
            {
                Common.CloseLoading();
                throw new Exception(ex.Message);
            }

        }


        [DllImport("flutter_soft.dll", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.Cdecl, EntryPoint = "hightoTandrRho")]

        private static extern double highttoTandrRho(double h);

        public static async Task<double> IhighttoTandrRho(double h)
        {
            try
            {
                double s = 0;
                await Task.Run(() =>
                {
                    s = highttoTandrRho(h);
                });
                Common.CloseLoading();
                return s;
            }
            catch (Exception ex)
            {
                Common.CloseLoading();
                throw new Exception(ex.Message);
            }

        }


        /// <summary>
        /// 马赫转真空速
        /// </summary>
        /// <param name="h"></param>
        /// <param name="ma"></param>
        /// <param name="v"></param>
        /// <returns></returns>
        [DllImport("flutter_soft.dll", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.Cdecl, EntryPoint = "Flight_MatoV")]
        private static extern double Flight_MatoV(double h, double ma, ref double v,ref IntPtr res);
        public static double Flight_MatoV(double h, double ma)
        {
            try
            {
                double s = 0;
                double v = 0;
                IntPtr msg = new IntPtr();
                s = Flight_MatoV(h, ma, ref v,ref msg);
                if (s == 0)
                {
                    string a = Marshal.PtrToStringAnsi(msg);
                    throw new Exception(a);
                }
                return v;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }

        }

        /// <summary>
        /// 马赫转真空速
        /// </summary>
        /// <param name="h"></param>
        /// <param name="ma"></param>
        /// <param name="v"></param>
        /// <returns></returns>
        [DllImport("flutter_soft.dll", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.Cdecl, EntryPoint = "Flight_VtoMa")]
        private static extern double Flight_VtoMa(double h, double v, ref double ma,ref IntPtr res);
        public static double Flight_VtoMa(double h, double v)
        {
            try
            {
                double s = 0;
                double ma = 0;
                IntPtr msg = new IntPtr();
                s = Flight_VtoMa(h, v, ref ma,ref msg);
                if (s == 0)
                {
                    string a = Marshal.PtrToStringAnsi(msg);
                    throw new Exception(a);
                }
                return ma;
            }
            catch (Exception ex)
            {
                Common.CloseLoading();
                //throw new Exception(ex.Message);
                MessageBox.Show(ex.Message);
                throw new Exception(ex.Message);
            }

        }

        /// <summary>
        /// 当量空速转真空速
        /// </summary>
        /// <param name="h"></param>
        /// <param name="ma"></param>
        /// <param name="v"></param>
        /// <returns></returns>
        [DllImport("flutter_soft.dll", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.Cdecl, EntryPoint = "Flight_VetoV")]
        private static extern double Flight_VetoV(double h, double ve, ref double v, ref IntPtr res);
        public static double Flight_VetoV(double h, double ve)
        {
            try
            {
                double s = 0;
                double v = 0;
                IntPtr msg = new IntPtr();
                s = Flight_VetoV(h, ve, ref v,ref msg);
                if (s == 0)
                {
                    string a = Marshal.PtrToStringAnsi(msg);
                    throw new Exception(a);
                }
                return v;
            }
            catch (Exception ex)
            {
                Common.CloseLoading();
                throw new Exception(ex.Message);
            }

        }

        /// <summary>
        /// 校准空速转真空速
        /// </summary>
        /// <param name="h"></param>
        /// <param name="vc"></param>
        /// <param name="v"></param>
        /// <returns></returns>

        [DllImport("flutter_soft.dll", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.Cdecl, EntryPoint = "Flight_VctoV")]
        private static extern double Flight_VctoV(double h, double vc, ref double v, ref IntPtr res);
        public static double Flight_VctoV(double h, double vc)
        {
            try
            {
                double s = 0;
                double v = 0;
                IntPtr msg = new IntPtr();
                s = Flight_VctoV(h, vc, ref v,ref msg);
                if (s == 0)
                {
                    string a = Marshal.PtrToStringAnsi(msg);
                    throw new Exception(a);
                }
                return v;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }


        /// <summary>
        /// 高速风动马赫转速度
        /// </summary>
        /// <param name="ma"></param>
        /// <param name="v"></param>
        /// <returns></returns>

        [DllImport("flutter_soft.dll", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.Cdecl, EntryPoint = "Hswind_MatoV")]
        private static extern double Hswind_MatoV(double ma,double ts, ref double v, ref IntPtr res);
        public static double Hswind_MatoV(double ma,double ts)
        {
            try
            {
                double s = 0;
                double v = 0;
                IntPtr msg = new IntPtr();
                s = Hswind_MatoV(ma,ts, ref v, ref msg);
                if (s == 0)
                {
                    string a = Marshal.PtrToStringAnsi(msg);
                    throw new Exception(a);
                }
                return v;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

       
    }
}
