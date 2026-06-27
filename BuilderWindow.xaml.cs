using System.Linq;
using System.Windows;
using System.Windows.Controls;
using CarBuilder.Data;
using CarBuilder.Models;

namespace CarBuilder
{
    public partial class BuilderWindow : Window
    {
        public BuilderWindow()
        {
            InitializeComponent();

            // --- Заполняем список кузовов и выбираем первый по умолчанию ---
            BodyCombo.ItemsSource = DataStore.Bodies;
            if (DataStore.Bodies.Count > 0)
            {
                BodyCombo.SelectedIndex = 0;
            }

            // Список двигателей зависит от выбранного кузова - заполняем его
            // отдельным методом (он же вызовется повторно при смене кузова)
            UpdateEnginesForSelectedBody();

            // --- Трансмиссии и цвета не зависят от кузова - заполняем сразу полностью ---
            TransmissionCombo.ItemsSource = DataStore.Transmissions;
            if (DataStore.Transmissions.Count > 0) TransmissionCombo.SelectedIndex = 0;

            ColorCombo.ItemsSource = DataStore.Colors;
            if (DataStore.Colors.Count > 0) ColorCombo.SelectedIndex = 0;

            UpdateSpecs();
        }

        // Срабатывает при смене кузова: пересчитываем список доступных
        // двигателей и обновляем итоговые характеристики
        private void BodyCombo_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            UpdateEnginesForSelectedBody();
            UpdateSpecs();
        }

        // Срабатывает при смене любой другой части (двигатель/трансмиссия/цвет)
        private void AnyPart_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            UpdateSpecs();
        }

        // Заполняет ComboBox двигателей только теми, что совместимы
        // с выбранным в данный момент кузовом (реализация "двигатель под кузов")
        private void UpdateEnginesForSelectedBody()
        {
            if (BodyCombo.SelectedItem is not CarBody selectedBody)
            {
                EngineCombo.ItemsSource = null;
                return;
            }

            var compatibleEngines = DataStore.GetCompatibleEngines(selectedBody);
            EngineCombo.ItemsSource = compatibleEngines;

            if (compatibleEngines.Count > 0)
            {
                EngineCombo.SelectedIndex = 0;
            }
        }

        // Пересчитывает и показывает в правой панели итоговые характеристики
        // получившегося автомобиля на основе того, что выбрано в данный момент
        private void UpdateSpecs()
        {
            var body = BodyCombo.SelectedItem as CarBody;
            var engine = EngineCombo.SelectedItem as Engine;
            var transmission = TransmissionCombo.SelectedItem as Transmission;
            var color = ColorCombo.SelectedItem as CarColor;

            // Суммируем цену только тех частей, которые реально выбраны
            decimal totalPrice = 0;
            if (body != null) totalPrice += body.Price;
            if (engine != null) totalPrice += engine.Price;
            if (transmission != null) totalPrice += transmission.Price;
            if (color != null) totalPrice += color.Price;

            SpecsText.Text =
                $"Кузов: {body?.Name ?? "не выбран"}\n" +
                $"Вес кузова: {(body != null ? body.WeightKg.ToString() : "—")} кг\n\n" +
                $"Двигатель: {engine?.Name ?? "не выбран"}\n" +
                $"Мощность: {(engine != null ? engine.HorsePower.ToString() : "—")} л.с.\n" +
                $"Топливо: {engine?.FuelType ?? "—"}\n\n" +
                $"Трансмиссия: {transmission?.Name ?? "не выбрана"}\n\n" +
                $"Цвет: {color?.Name ?? "не выбран"}\n\n" +
                $"ИТОГОВАЯ ЦЕНА: {totalPrice} руб.";
        }

        private void SaveBuild_Click(object sender, RoutedEventArgs e)
        {
            // Проверяем, что все 4 части выбраны
            if (BodyCombo.SelectedItem is not CarBody body ||
                EngineCombo.SelectedItem is not Engine engine ||
                TransmissionCombo.SelectedItem is not Transmission transmission ||
                ColorCombo.SelectedItem is not CarColor color)
            {
                MessageBox.Show("Выберите все части автомобиля перед сохранением.",
                    "Не все части выбраны", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Если пользователь не придумал название - подставляем своё, по умолчанию
            string buildName = string.IsNullOrWhiteSpace(BuildNameBox.Text)
                ? $"Сборка #{DataStore.GetNextBuildId()}"
                : BuildNameBox.Text.Trim();

            decimal totalPrice = body.Price + engine.Price + transmission.Price + color.Price;

            var newBuild = new CarBuild
            {
                Id = DataStore.GetNextBuildId(),
                OwnerUsername = DataStore.CurrentUser?.Username ?? "неизвестно",
                BuildName = buildName,
                BodyName = body.Name,
                BodyWeightKg = body.WeightKg,
                EngineName = engine.Name,
                HorsePower = engine.HorsePower,
                FuelType = engine.FuelType,
                TransmissionName = transmission.Name,
                ColorName = color.Name,
                TotalPrice = totalPrice
            };

            DataStore.Builds.Add(newBuild);

            MessageBox.Show("Сборка успешно сохранена!", "Сохранено",
                MessageBoxButton.OK, MessageBoxImage.Information);

            Close();
        }
    }
}
