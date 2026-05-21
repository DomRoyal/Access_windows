using LiveCharts.Configurations;
using LiveCharts;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using win_app.Windows;
using System.Windows.Interop;

namespace win_app
{
    /// <summary>
    /// App.xaml 的交互逻辑
    /// </summary>
    public partial class App : Application
    {

       
        public App()
        {
           // RenderOptions.ProcessRenderMode = RenderMode.SoftwareOnly;
            ProjectInfo.Project = new Project();
            string fonsize = Common.GetConfigValue("FontSize");
            RenderOptions.ProcessRenderMode = RenderMode.SoftwareOnly;
            SeetIngInfo.FontSizeStr = fonsize;
            // this.FontSize = 30;
            Color color = (Color)ColorConverter.ConvertFromString("#222222");
            Style labelStyle = new Style(typeof(Label));
            labelStyle.Setters.Add(new Setter(Label.FontSizeProperty, SeetIngInfo.FontSize));
            labelStyle.Setters.Add(new Setter(Label.ForegroundProperty, new SolidColorBrush(color)));
            this.Resources.Add(typeof(Label), labelStyle);

           
            Style buttonStyle = new Style(typeof(Button));
            buttonStyle.Setters.Add(new Setter(Button.FontSizeProperty, SeetIngInfo.FontSize));

            Trigger triggerb = new Trigger()
            {
                Property = Button.IsEnabledProperty,
                Value = false
            };
            triggerb.Setters.Add(new Setter(Button.OpacityProperty, 1.0));
            Trigger triggerb1 = new Trigger()
            {
                Property = Button.IsEnabledProperty,
                Value = true
            };
            triggerb1.Setters.Add(new Setter(Button.OpacityProperty, 1.0));
            buttonStyle.Triggers.Add(triggerb1);

            this.Resources.Add(typeof(Button), buttonStyle);

            Style textBoxStyle = new Style(typeof(TextBox));
            textBoxStyle.Setters.Add(new Setter(TextBox.FontSizeProperty, SeetIngInfo.FontSize));
            textBoxStyle.Setters.Add(new Setter(TextBox.ForegroundProperty, new SolidColorBrush(color)));
            textBoxStyle.Setters.Add(new Setter(TextBox.VerticalContentAlignmentProperty, VerticalAlignment.Center));
            this.Resources.Add(typeof(TextBox), textBoxStyle);

            Style ntextBoxStyle = new Style(typeof(NumericTextBox));
            ntextBoxStyle.Setters.Add(new Setter(NumericTextBox.FontSizeProperty, SeetIngInfo.FontSize));
            ntextBoxStyle.Setters.Add(new Setter(NumericTextBox.ForegroundProperty, new SolidColorBrush(color)));
            ntextBoxStyle.Setters.Add(new Setter(NumericTextBox.VerticalContentAlignmentProperty, VerticalAlignment.Center));
            this.Resources.Add(typeof(NumericTextBox), ntextBoxStyle);

            
            Color bcolor = (Color)ColorConverter.ConvertFromString("#CDD3DE");
            Style gridTextBoxStyle = new Style(typeof(DataGridCell));
            gridTextBoxStyle.Setters.Add(new Setter(DataGridCell.FontSizeProperty, SeetIngInfo.FontSize));
            gridTextBoxStyle.Setters.Add(new Setter(DataGridCell.ForegroundProperty, new SolidColorBrush(color)));
            gridTextBoxStyle.Setters.Add(new Setter(DataGridCell.BorderBrushProperty, new SolidColorBrush(bcolor)));
            gridTextBoxStyle.Setters.Add(new Setter(DataGridCell.BorderThicknessProperty, new Thickness(1)));
            Trigger trigger1 = new Trigger()
            {
                Property = DataGridCell.IsSelectedProperty,
                Value = true
            };
            trigger1.Setters.Add(new Setter(Control.BackgroundProperty, Brushes.LightBlue));
            gridTextBoxStyle.Triggers.Add(trigger1);
            this.Resources.Add(typeof(DataGridCell), gridTextBoxStyle);



            Style radioButtonStyle = new Style(typeof(RadioButton));
            radioButtonStyle.Setters.Add(new Setter(RadioButton.FontSizeProperty, SeetIngInfo.FontSize));
            radioButtonStyle.Setters.Add(new Setter(RadioButton.ForegroundProperty, new SolidColorBrush(color)));
            ThicknessConverter converter = new ThicknessConverter();
            string marginString = "10,5,15,20";
            Thickness margin = (Thickness)converter.ConvertFromString(marginString);
            radioButtonStyle.Setters.Add(new Setter(RadioButton.MarginProperty, margin));
            Trigger trigger2 = new Trigger()
            {
                Property = RadioButton.IsCheckedProperty,
                Value = true
            };
            trigger2.Setters.Add(new Setter(Control.ForegroundProperty, Brushes.Blue));
            radioButtonStyle.Triggers.Add(trigger2);
            this.Resources.Add(typeof(RadioButton), radioButtonStyle);


            Style cobStyle = new Style(typeof(ComboBox));
            cobStyle.Setters.Add(new Setter(ComboBox.FontSizeProperty, SeetIngInfo.FontSize));
            cobStyle.Setters.Add(new Setter(ComboBox.ForegroundProperty, new SolidColorBrush(color)));
            cobStyle.Setters.Add(new Setter(ComboBox.VerticalContentAlignmentProperty, VerticalAlignment.Center));
            this.Resources.Add("ComboBoxItemStyle", cobStyle);



        }
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            // 订阅全局异常事件
            App.Current.DispatcherUnhandledException += AppDispatcherUnhandledException;

          

        }

        private void AppDispatcherUnhandledException(object sender, System.Windows.Threading.DispatcherUnhandledExceptionEventArgs e)
        {
            Common.CloseLoading();
            MessageBox.Show(e.Exception.Message);
            e.Handled = true;
        }

       



    }
}
