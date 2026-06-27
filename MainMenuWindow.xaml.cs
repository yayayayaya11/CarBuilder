using System.Windows;
using CarBuilder.Data;

namespace CarBuilder
{
    public partial class MainMenuWindow : Window
    {
        public MainMenuWindow()
        {
            InitializeComponent();

            WelcomeText.Text = DataStore.CurrentUser != null
                ? $"Здравствуйте, {DataStore.CurrentUser.FullName}!"
                : "Здравствуйте!";
        }

        private void BuildCar_Click(object sender, RoutedEventArgs e)
        {
            var builderWindow = new BuilderWindow();
            builderWindow.ShowDialog();
        }

        private void ViewBuilds_Click(object sender, RoutedEventArgs e)
        {
            var buildsWindow = new BuildsListWindow();
            buildsWindow.ShowDialog();
        }
    }
}
