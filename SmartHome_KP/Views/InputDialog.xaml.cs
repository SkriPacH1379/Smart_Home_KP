using System.Windows;

namespace SmartHome_KP.Views
{
    public partial class InputDialog : Window
    {
        public string Value { get; set; }
        public string TitleText
        {
            set { Title = value; }
        }

        public InputDialog(string title)
        {
            InitializeComponent();
            Title = title;
            DataContext = this;
        }

        private void Ok_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = true;
        }
    }
}