using System.Windows;
using System.Windows.Controls;

namespace PR_5_WPF.Pages
{
    public partial class MasterPage : Page
    {
        private readonly Frame _frame;

        public MasterPage(Frame frame)
        {
            InitializeComponent();
            _frame = frame;
        }

        private void Logout_Click(object sender, RoutedEventArgs e)
        {
            _frame.Navigate(new LoginPage(_frame));
        }
    }
}