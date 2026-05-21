using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace win_app
{
    public class XYResult : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;
        protected virtual void OnPropertyChanged(string propertyName)
        {
            if (PropertyChanged != null)
            {
                PropertyChanged.Invoke(this, new PropertyChangedEventArgs(propertyName));

            }
        }
        private string _Title { get; set; }
        public string Title
        {
            get { return _Title; }
            set
            {
                _Title = value; OnPropertyChanged(nameof(Title));
            }
        }
        private double _PL { get; set; }
        public double PL
        {
            get { return _PL; }
            set
            {
                _PL = value; OnPropertyChanged(nameof(PL));
            }
        }

        private double _ZN { get; set; }
        public double ZN
        {
            get { return _ZN; }
            set
            {
                _ZN = value; OnPropertyChanged(nameof(ZN));
            }
        }

        private bool _IsSelect { get; set; }

        public bool IsSelect
        {
            get { return _IsSelect; }
            set
            {
                _IsSelect = value; OnPropertyChanged(nameof(IsSelect));
            }
        }

        public double PLZ { get; set; }

        public double ZNZ { get; set; }

    }
}
