using System.Windows;
using System.Windows.Controls;
using PR_5.Models;

namespace PR_5_WPF.Pages
{
    public partial class RegisterPage : Page
    {
        private readonly Frame _frame;
        private readonly UserRepository _repo = new UserRepository();

        public RegisterPage(Frame frame)
        {
            InitializeComponent();
            _frame = frame;
        }

        private void RegisterButton_Click(object sender, RoutedEventArgs e)
        {
            string firstName = FirstNameBox.Text.Trim();
            string lastName = LastNameBox.Text.Trim();
            string login = LoginBox.Text.Trim();
            string password = PasswordBox.Password;
            string confirm = PasswordConfirmBox.Password;
            string role = (RoleBox.SelectedItem as ComboBoxItem)?.Content?.ToString();

            if (string.IsNullOrEmpty(firstName) || string.IsNullOrEmpty(lastName) ||
                string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password))
            {
                ShowMessage("Заполните все поля", isError: true);
                return;
            }

            if (password != confirm)
            {
                ShowMessage("Пароли не совпадают", isError: true);
                PasswordBox.Clear();
                PasswordConfirmBox.Clear();
                return;
            }

            if (_repo.LoginExists(login))
            {
                ShowMessage("Такой логин уже существует", isError: true);
                return;
            }

            // Хешируем пароль перед отправкой в БД
            string passwordHash = PR_5_Hash_Passwords.Hash.HashPassword(password);

            var user = new User
            {
                Login = login,
                PasswordHash = passwordHash,
                Role = role
            };

            try
            {
                _repo.AddUserSimple(user);
                ShowMessage("Учётная запись создана!", isError: false);
                ClearAll();

                // Переход на страницу входа
                _frame.Navigate(new LoginPage(_frame));
            }
            catch (System.Exception ex)
            {
                ShowMessage("Ошибка: " + ex.Message, isError: true);
            }
        }

        private void GoToLogin_Click(object sender, RoutedEventArgs e)
        {
            ClearAll();
            _frame.Navigate(new LoginPage(_frame));
        }

        private void ShowMessage(string text, bool isError)
        {
            MessageText.Text = text;
            MessageText.Foreground = isError
                ? new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(185, 28, 28))
                : new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(21, 128, 61));
            MessageText.Visibility = Visibility.Visible;
        }

        private void ClearAll()
        {
            FirstNameBox.Clear();
            LastNameBox.Clear();
            LoginBox.Clear();
            PasswordBox.Clear();
            PasswordConfirmBox.Clear();
            MessageText.Visibility = Visibility.Collapsed;
        }
    }
}