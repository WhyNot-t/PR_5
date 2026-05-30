using System.Windows;
using System.Windows.Controls;

namespace PR_5_WPF.Pages
{
    public partial class AdminPage : Page
    {
        private readonly Frame _frame;

        public AdminPage(Frame frame)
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