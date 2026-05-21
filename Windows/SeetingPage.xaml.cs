using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
namespace win_app.Windows
{
    /// <summary>
    /// SeetingPage.xaml的交互逻辑
    /// </summary>
    public partial class SeetingPage : Page
    {
        public SeetingPage()
        {
            InitializeComponent();

            Init();

        }

        private void Init()
        {
            this.cob_CD.ItemsSource = CommonUnit.Height;
            this.cob_SD.ItemsSource = CommonUnit.Velocity;

            this.cob_DY.ItemsSource = CommonUnit.Pressure;
            this.cob_MD.ItemsSource = CommonUnit.Density;
            this.cob_WD.ItemsSource = CommonUnit.WDUnit;
            List<Seeting> seets = DataCommon.GetSeetingAll();
            foreach (Seeting seeting in seets)
            {
                if (seeting.Code == "HeightUnit")
                {
                    this.cob_CD.SelectedValue = seeting.Value;
                }
                if (seeting.Code == "VelocityUnit")
                {
                    this.cob_SD.SelectedValue = seeting.Value;
                }
                if (seeting.Code == "PressureUnit")
                {
                    this.cob_DY.SelectedValue = seeting.Value;
                }
                if (seeting.Code == "DensityUnit")
                {
                    this.cob_MD.SelectedValue = seeting.Value;
                }
                if (seeting.Code == "ZNRund")
                {
                    this.txtZN.Text = seeting.Value;
                }
                if (seeting.Code == "PLRund")
                {
                    this.txtPL.Text = seeting.Value;
                }
                if (seeting.Code == "SDRund")
                {
                    this.txtSD.Text = seeting.Value;
                }
                if (seeting.Code == "CSRund")
                {
                    this.txtCS.Text = seeting.Value;
                }
                if (seeting.Code == "MHRund")
                {
                    this.txtMH.Text = seeting.Value;
                }
                if(seeting.Code == "WDUnit")
                {
                    this.cob_WD.SelectedValue = seeting.Value;
                }
            }
        }
        private void SaveConfigValue(ComboBox comboBox, string key)
        {
            if (comboBox.SelectedItem != null)
            {
                string value = comboBox.SelectedItem.ToString();
                Common.SaveConfigValue(key, value);
            }
        }
        private void cob_CD_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            SaveConfigValue(this.cob_CD, "LengthUnit");
        }
        private void cob_SD_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            SaveConfigValue(this.cob_SD, "SpeedUnit");
        }
        private void cob_JSD_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            SaveConfigValue(this.cob_MD, "AccelerationUnit");
        }
        private void txt_TextChanged(object sender, TextChangedEventArgs e)
        {

        }
        private void Button_Save(object sender, RoutedEventArgs e)
        {
            string cd = this.cob_CD.SelectedValue.ToString();
            if (string.IsNullOrEmpty(cd))
            {
                cd = "m";
            }
            DataCommon.UpdateSeeting("HeightUnit", cd);
            string sd = this.cob_SD.SelectedValue.ToString();
            if (string.IsNullOrEmpty(sd))
            {
                sd = "m/s";
            }
            DataCommon.UpdateSeeting("VelocityUnit", sd);

            string dy = this.cob_DY.SelectedValue.ToString();
            if (string.IsNullOrEmpty(dy))
            {
                dy = "Pa";
            }
            DataCommon.UpdateSeeting("PressureUnit", dy);

            string md = this.cob_MD.SelectedValue.ToString();
            if (string.IsNullOrEmpty(md))
            {
                md = "kg/m^3";
            }
            DataCommon.UpdateSeeting("DensityUnit", md);

            string wd = this.cob_WD.SelectedValue.ToString();
            if (string.IsNullOrEmpty(wd))
            {
                wd = "℃";
            }
            DataCommon.UpdateSeeting("WDUnit", wd);

            string znr = this.txtZN.Text;
            if (string.IsNullOrEmpty(znr))
            {
                znr = "4";
            }
            DataCommon.UpdateSeeting("ZNRund", znr);

            string plr = this.txtPL.Text;
            if (string.IsNullOrEmpty(plr))
            {
                plr = "4";
            }
            DataCommon.UpdateSeeting("PLRund", plr);

            string sdr = this.txtSD.Text;
            if (string.IsNullOrEmpty(sdr))
            {
                sdr = "4";
            }
            DataCommon.UpdateSeeting("SDRund", sdr);

            string csr = this.txtCS.Text;
            if (string.IsNullOrEmpty(csr))
            {
                csr = "4";
            }
            DataCommon.UpdateSeeting("CSRund", csr);

            string mhr = this.txtMH.Text;
            if (string.IsNullOrEmpty(mhr))
            {
                mhr = "4";
            }
            DataCommon.UpdateSeeting("MHRund", mhr);

            MessageBox.Show("保存成功");
        }
    }
}
