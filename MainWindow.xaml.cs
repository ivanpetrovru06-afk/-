using System;
using System.Collections.Generic;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using MaterialDesignThemes.Wpf;

namespace BakeryWarehouse
{
    public partial class MainWindow : Window
    {
        // Константы рецепта на 16 булочек (в кг)
        private const double MUKA_RECIPE = 0.5;      // Мука - 500г
        private const double DROZHZHI_RECIPE = 0.01;  // Дрожжи - 10г
        private const double SOL_RECIPE = 0.01;      // Соль - 10г
        private const double SAHAR_RECIPE = 0.1;     // Сахар - 100г
        private const double MOLOKO_RECIPE = 0.25;   // Молоко - 250г
        private const double IZUM_RECIPE = 0.1;      // Изюм - 100г
        private const int BUNS_PER_BATCH = 16;       // Булочек в одной партии

        // Текущие результаты
        private double currentMuka;
        private double currentDrozhzhi;
        private double currentSol;
        private double currentSahar;
        private double currentMoloko;
        private double currentIzum;
        private int currentTotalBuns;
        private int currentParties;

        public MainWindow()
        {
            InitializeComponent();
        }

        private void CalculateButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Получаем значения из текстовых полей
                currentMuka = GetDoubleValue(MukaTextBox.Text);
                currentDrozhzhi = GetDoubleValue(DrozhzhiTextBox.Text);
                currentSol = GetDoubleValue(SolTextBox.Text);
                currentSahar = GetDoubleValue(SaharTextBox.Text);
                currentMoloko = GetDoubleValue(MolokoTextBox.Text);
                currentIzum = GetDoubleValue(IzumTextBox.Text);

                // Проверяем на отрицательные значения
                if (currentMuka < 0 || currentDrozhzhi < 0 || currentSol < 0 || 
                    currentSahar < 0 || currentMoloko < 0 || currentIzum < 0)
                {
                    MessageBox.Show("Количество не может быть отрицательным!", "Ошибка", 
                                  MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                // Вычисляем результаты
                CalculateAndDisplayResults();
                
                // Включаем кнопку сохранения
                SaveButton.IsEnabled = true;
                StatusTextBlock.Text = "✓ Расчёт выполнен успешно";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при расчёте: {ex.Message}", "Ошибка", 
                              MessageBoxButton.OK, MessageBoxImage.Error);
                StatusTextBlock.Text = "✗ Ошибка при расчёте";
            }
        }

        private double GetDoubleValue(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
                return 0;
            
            if (double.TryParse(text.Replace(",", "."), System.Globalization.NumberStyles.Any, 
                              System.Globalization.CultureInfo.InvariantCulture, out double value))
            {
                return value;
            }
            return 0;
        }

        private void CalculateAndDisplayResults()
        {
            // Вычисляем сколько партий по 16 булочек можно сделать из каждого компонента
            int partiesFromMuka = (int)(currentMuka / MUKA_RECIPE);
            int partiesFromDrozhzhi = (int)(currentDrozhzhi / DROZHZHI_RECIPE);
            int partiesFromSol = (int)(currentSol / SOL_RECIPE);
            int partiesFromSahar = (int)(currentSahar / SAHAR_RECIPE);
            int partiesFromMoloko = (int)(currentMoloko / MOLOKO_RECIPE);
            int partiesFromIzum = (int)(currentIzum / IZUM_RECIPE);

            // Минимальное количество партий - это ограничивающий фактор
            currentParties = Math.Min(partiesFromMuka,
                             Math.Min(partiesFromDrozhzhi,
                             Math.Min(partiesFromSol,
                             Math.Min(partiesFromSahar,
                             Math.Min(partiesFromMoloko, partiesFromIzum)))));

            currentTotalBuns = currentParties * BUNS_PER_BATCH;

            // Обновляем интерфейс
            TotalBunsTextBlock.Text = currentTotalBuns.ToString();
            PartiesTextBlock.Text = currentParties.ToString();

            // Добавляем детализацию
            DetailsStackPanel.Children.Clear();

            var components = new[]
            {
                ("Мука", partiesFromMuka, currentMuka),
                ("Дрожжи", partiesFromDrozhzhi, currentDrozhzhi),
                ("Соль", partiesFromSol, currentSol),
                ("Сахар", partiesFromSahar, currentSahar),
                ("Молоко", partiesFromMoloko, currentMoloko),
                ("Изюм", partiesFromIzum, currentIzum)
            };

            var icons = new Dictionary<string, string>
            {
                {"Мука", "🥖"},
                {"Дрожжи", "🍞"},
                {"Соль", "🧂"},
                {"Сахар", "🍬"},
                {"Молоко", "🥛"},
                {"Изюм", "🍇"}
            };

            foreach (var (name, parties, quantity) in components)
            {
                bool isLimiting = parties == currentParties;
                
                var card = new MaterialDesignThemes.Wpf.Card
                {
                    Padding = new Thickness(16),
                    Margin = new Thickness(0, 0, 0, 10)
                };

                if (isLimiting)
                {
                    var gradient = new LinearGradientBrush();
                    gradient.StartPoint = new Point(0, 0);
                    gradient.EndPoint = new Point(1, 0);
                    gradient.GradientStops.Add(new GradientStop((Color)ColorConverter.ConvertFromString("#9C27B0"), 0));
                    gradient.GradientStops.Add(new GradientStop((Color)ColorConverter.ConvertFromString("#7B1FA2"), 1));
                    card.Background = gradient;
                }
                else
                {
                    card.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#2D2D2D"));
                }

                var mainGrid = new Grid();
                mainGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                mainGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

                var leftPanel = new StackPanel { Orientation = Orientation.Horizontal };
                
                // Иконка
                leftPanel.Children.Add(new TextBlock 
                { 
                    Text = icons.ContainsKey(name) ? icons[name] : "•",
                    FontSize = 20,
                    Margin = new Thickness(0, 0, 8, 0),
                    VerticalAlignment = VerticalAlignment.Center
                });
                
                var infoPanel = new StackPanel();
                
                // Название и количество партий
                var namePanel = new StackPanel { Orientation = Orientation.Horizontal };
                namePanel.Children.Add(new TextBlock 
                { 
                    Text = name,
                    FontSize = 14,
                    FontWeight = FontWeights.SemiBold,
                    Foreground = new SolidColorBrush(Colors.White),
                    VerticalAlignment = VerticalAlignment.Center
                });
                
                if (isLimiting)
                {
                    namePanel.Children.Add(new TextBlock 
                    { 
                        Text = " ⚠ ОГРАНИЧИТЕЛЬ",
                        FontSize = 11,
                        FontWeight = FontWeights.Bold,
                        Foreground = new SolidColorBrush(Colors.Orange),
                        Margin = new Thickness(6, 0, 0, 0),
                        VerticalAlignment = VerticalAlignment.Center
                    });
                }
                
                infoPanel.Children.Add(namePanel);
                
                // Детали
                infoPanel.Children.Add(new TextBlock 
                { 
                    Text = $"{parties} партий × {BUNS_PER_BATCH} = {parties * BUNS_PER_BATCH} булочек",
                    FontSize = 12,
                    Opacity = 0.85,
                    Foreground = new SolidColorBrush(Colors.White),
                    Margin = new Thickness(0, 4, 0, 0)
                });
                
                leftPanel.Children.Add(infoPanel);
                
                // Правая часть - количество
                var rightPanel = new StackPanel { VerticalAlignment = VerticalAlignment.Center };
                rightPanel.Children.Add(new TextBlock
                {
                    Text = $"{quantity:F3}",
                    FontSize = 16,
                    FontWeight = FontWeights.Bold,
                    Foreground = new SolidColorBrush(Colors.White),
                    HorizontalAlignment = HorizontalAlignment.Right
                });
                rightPanel.Children.Add(new TextBlock
                {
                    Text = "кг",
                    FontSize = 11,
                    Opacity = 0.7,
                    Foreground = new SolidColorBrush(Colors.White),
                    HorizontalAlignment = HorizontalAlignment.Right,
                    Margin = new Thickness(0, 2, 0, 0)
                });

                Grid.SetColumn(leftPanel, 0);
                Grid.SetColumn(rightPanel, 1);
                mainGrid.Children.Add(leftPanel);
                mainGrid.Children.Add(rightPanel);

                card.Content = mainGrid;
                DetailsStackPanel.Children.Add(card);
            }

            // Добавляем информационный текст
            var infoCard = new MaterialDesignThemes.Wpf.Card
            {
                Padding = new Thickness(12),
                Margin = new Thickness(0, 8, 0, 0),
                Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#2D2D2D"))
            };

            var infoText = new TextBlock
            {
                Text = "💡 Ограничивающий компонент определяет максимальное количество булочек.",
                FontSize = 11,
                TextWrapping = TextWrapping.Wrap,
                Opacity = 0.8,
                Foreground = new SolidColorBrush(Colors.White)
            };

            infoCard.Content = infoText;
            DetailsStackPanel.Children.Add(infoCard);
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string fileName = "calculation_result.txt";
                using (StreamWriter sw = new StreamWriter(fileName, false, System.Text.Encoding.UTF8))
                {
                    sw.WriteLine("═══════════════════════════════════════════════════════");
                    sw.WriteLine("    РАСЧЁТ КОЛИЧЕСТВА БУЛОЧЕК ДЛЯ МИНИХЛЕБОПЕКАРНИ");
                    sw.WriteLine("═══════════════════════════════════════════════════════");
                    sw.WriteLine("\nДата расчёта: " + DateTime.Now.ToString("dd.MM.yyyy HH:mm"));
                    sw.WriteLine("\n=== РЕЦЕПТ НА 16 БУЛОЧЕК ===");
                    sw.WriteLine("Мука - 500 г (0.5 кг)");
                    sw.WriteLine("Дрожжи - 10 г (0.01 кг)");
                    sw.WriteLine("Соль - 10 г (0.01 кг)");
                    sw.WriteLine("Сахар - 100 г (0.1 кг)");
                    sw.WriteLine("Молоко - 250 г (0.25 кг)");
                    sw.WriteLine("Изюм - 100 г (0.1 кг)");
                    sw.WriteLine("\n=== ДАННЫЕ СКЛАДА ===");
                    sw.WriteLine($"Мука: {currentMuka} кг");
                    sw.WriteLine($"Дрожжи: {currentDrozhzhi} кг");
                    sw.WriteLine($"Соль: {currentSol} кг");
                    sw.WriteLine($"Сахар: {currentSahar} кг");
                    sw.WriteLine($"Молоко: {currentMoloko} кг");
                    sw.WriteLine($"Изюм: {currentIzum} кг");
                    sw.WriteLine("\n=== РЕЗУЛЬТАТ ===");
                    sw.WriteLine($"Количество партий: {currentParties}");
                    sw.WriteLine($"ВСЕГО БУЛОЧЕК: {currentTotalBuns} шт.");
                    sw.WriteLine("═══════════════════════════════════════════════════════");
                }
                
                StatusTextBlock.Text = $"✓ Результат сохранён в файл '{fileName}'";
                
                MessageBox.Show($"Результат успешно сохранён в файл:\n{Path.GetFullPath(fileName)}", 
                              "Успешно", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сохранении: {ex.Message}", "Ошибка", 
                              MessageBoxButton.OK, MessageBoxImage.Error);
                StatusTextBlock.Text = "✗ Ошибка при сохранении";
            }
        }
    }
}

