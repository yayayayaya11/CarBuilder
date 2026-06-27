using System.Linq;
using System.Windows;
using CarBuilder.Data;

namespace CarBuilder
{
    public partial class BuildsListWindow : Window
    {
        public BuildsListWindow()
        {
            InitializeComponent();

            // Показываем все сборки, отсортированные от самой новой к самой старой,
            // чтобы недавно сохранённая сборка сразу была видна сверху
            BuildsGrid.ItemsSource = DataStore.Builds
                .OrderByDescending(b => b.CreatedAt)
                .ToList();
        }
    }
}
