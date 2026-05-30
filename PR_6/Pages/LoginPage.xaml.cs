using PR_5.Models;
using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Navigation;

namespace PR_5_WPF.Pages
{
    public partial class LoginPage : Page
    {
        private readonly Frame _frame;
        private readonly UserRepository _repo = new UserRepository();
        private int _failedAttempts = 0;
        private string _captchaAnswer = "";

        public LoginPage(Frame frame)
        {
            InitializeComponent();
            _frame = frame;
        }

        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            string login = LoginBox.Text.Trim();
            string password = PasswordBox.Password;

            if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password))
            {
                ShowMessage("Заполните все поля", isError: true);
                return;
            }

            // Проверка капчи если показана
            if (CaptchaPanel.Visibility == Visibility.Visible)
            {
                if (CaptchaBox.Text.Trim() != _captchaAnswer)
                {
                    ShowMessage("Неверная капча", isError: true);
                    GenerateCaptcha();
                    CaptchaBox.Clear();
                    return;
                }
            }

            string passwordHash = PR_5_Hash_Passwords.Hash.HashPassword(password);
            string role = _repo.GetUserRole(login, passwordHash);

            if (role == null)
            {
                _failedAttempts++;
                ShowMessage($"Неверный логин или пароль (попытка {_failedAttempts})", isError: true);

                // Показать капчу после 3 неудачных попыток
                if (_failedAttempts >= 3)
                {
                    CaptchaPanel.Visibility = Visibility.Visible;
                    GenerateCaptcha();
                    CaptchaBox.Clear();
                }
                return;
            }

            // Успешный вход — сбросить попытки и скрыть капчу
            _failedAttempts = 0;
            CaptchaPanel.Visibility = Visibility.Collapsed;
            CaptchaBox.Clear();

            // Навигация по роли
            NavigateByRole(role);
        }

        private void NavigateByRole(string role)
        {
            Page page;
            switch (role)
            {
                case "Администратор":
                    page = new AdminPage(_frame);
                    break;
                case "Мастер":
                    page = new MasterPage(_frame);
                    break;
                case "Клиент":
                    page = new ClientPage(_frame);
                    break;
                default:
                    page = new ManagerPage(_frame);
                    break;
            }
            _frame.Navigate(page);
        }

        private void GoToRegister_Click(object sender, RoutedEventArgs e)
        {
            ClearAll();
            _frame.Navigate(new RegisterPage(_frame));
        }

        private void RefreshCaptcha_Click(object sender, RoutedEventArgs e)
        {
            GenerateCaptcha();
            CaptchaBox.Clear();
        }

        private void GenerateCaptcha()
        {
            const string chars = "ABCDEFGHJKLMNPQRSTUVWXYZ23456789";
            var rnd = new Random();
            char[] result = new char[5];
            for (int i = 0; i < 5; i++)
                result[i] = chars[rnd.Next(chars.Length)];
            _captchaAnswer = new string(result);
            CaptchaText.Text = _captchaAnswer;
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
            LoginBox.Clear();
            PasswordBox.Clear();
            CaptchaBox.Clear();
            CaptchaPanel.Visibility = Visibility.Collapsed;
            MessageText.Visibility = Visibility.Collapsed;
            _failedAttempts = 0;
        }
    }
}