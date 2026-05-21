using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace win_app.Windows
{
    public class NumericTextBox : TextBox
    {
        public NumericTextBox()
        {
            PreviewKeyDown += NumericTextBox_PreviewKeyDown;
            PreviewTextInput += TextBox_PreviewTextInput;
          //  InputMethod.IsInputMethodEnabledProperty.OverrideMetadata(typeof(NumericTextBox), new FrameworkPropertyMetadata(false));
        }

        private void NumericTextBox_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Space)
            {
                e.Handled = true; // 不处理空格键
            }
        }
        private void TextBox_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            if(string.IsNullOrEmpty(e.Text))
            {
                e.Handled = false;
            }
            e.Handled = !Common.IsNumber(e.Text);
        }
    }
}
