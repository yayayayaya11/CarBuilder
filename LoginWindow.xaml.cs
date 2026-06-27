using System.Linq;
using System.Windows;
using CarBuilder.Data;
using CarBuilder.Models;

namespace CarBuilder
{
    public partial class LoginWindow : Window
    {
        public LoginWindow()
        {
            InitializeComponent();
        }

        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            string username = UsernameBox.Text.Trim();
            string password = PasswordBox.Password;

            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                ErrorText.Text = "Введите логин и пароль.";
                return;
            }

            var foundUser = DataStore.Users.FirstOrDefault(u => u.Username == username && u.Password == password);
            if (foundUser == null)
            {
                ErrorText.Text = "Неверный логин или пароль.";
                return;
            }

            DataStore.CurrentUser = foundUser;
            OpenMainMenuAndClose();
        }

        private void RegisterButton_Click(object sender, RoutedEventArgs e)
        {
            string username = UsernameBox.Text.Trim();
            string password = PasswordBox.Password;
            string fullName = FullNameBox.Text.Trim();

            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                ErrorText.Text = "Для регистрации заполните логин и пароль.";
                return;
            }

            if (string.IsNullOrWhiteSpace(fullName))
            {
                ErrorText.Text = "Укажите ваше полное имя.";
                return;
            }

            if (DataStore.Users.Any(u => u.Username == username))
            {
                ErrorText.Text = "Этот логин уже занят, выберите другой.";
                return;
            }

            var newUser = new User
            {
                Id = DataStore.GetNextUserId(),
                Username = username,
                Password = password,
                FullName = fullName
            };
            DataStore.Users.Add(newUser);

            // Сразу сохраняем обновлённый список пользователей на диск,
            // чтобы этот пользователь "пережил" перезапуск приложения.
            DataStore.SaveUsersToDisk();

            DataStore.CurrentUser = newUser;

            OpenMainMenuAndClose();
        }

        private void OpenMainMenuAndClose()
        {
            var mainMenu = new MainMenuWindow();
            mainMenu.Show();
            Close();
        }
    }
}
