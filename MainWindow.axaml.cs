using System.IO;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Media;
using System;
using System.Globalization;

namespace StudyPractice_24_1387_2_Akopyan;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        LoadSettingsFromFile();

    }
    private void MenuClear_Click(object? sender, RoutedEventArgs e)
    {
        SurnameTextBox.Text = string.Empty;
        WeightTextBox.Text = string.Empty;
        HeightTextBox.Text = string.Empty;
        BmiRadioButton.IsChecked = true;
        ExplanationCheckBox.IsChecked = false;
        ResultTextBlock.Foreground = Brushes.Blue;
        ResultTextBlock.Text = "Поля очищены. Введите новые данные.";
    }

    private void ToggleToolBar_Click(object? sender, RoutedEventArgs e)
    {
        ToolBarPanel.IsVisible = !ToolBarPanel.IsVisible;
    }

    private void MenuExit_Click(object? sender, RoutedEventArgs e)
    {
        Close();
    }

    private async void MenuSettings_Click(object? sender, RoutedEventArgs e)
    {
        var settingsWin = new SettingsWindow();
        await settingsWin.ShowDialog(this);
        if (settingsWin.IsApplied)
        {
            ApplyWindowSettings(settingsWin.SelectedWidth, settingsWin.SelectedBgColor);
            SaveSettingsToFile(settingsWin.SelectedWidth, settingsWin.SelectedBgColor);
        }
    }

    private void ApplyWindowSettings(int width, string colorName)
    {
        this.Width = width;
        this.Background = colorName == "LightGray" ? Brushes.LightGray : Brushes.White;
    }

    private void SaveSettingsToFile(int width, string colorName)
    {
        try
        {
            using var writer = new StreamWriter("settings.txt", append: false);
            writer.WriteLine($"{width};{colorName}");
        }
        catch (Exception ex)
        {
            ShowError($"Ошибка сохранения настроек: {ex.Message}");
        }
    }

    private void LoadSettingsFromFile()
    {
        if (!File.Exists("settings.txt")) return;
        try
        {
            using var reader = new StreamReader("settings.txt");
            string? line = reader.ReadLine();
            if (!string.IsNullOrWhiteSpace(line))
            {
                string[] parts = line.Split(';');
                if (parts.Length == 2 && int.TryParse(parts[0], out int w))
                    ApplyWindowSettings(w, parts[1]);
            }
        }
        catch { }
    }

    private async void MenuAbout_Click(object? sender, RoutedEventArgs e)
    {
        var aboutWin = new AboutWindow();
        await aboutWin.ShowDialog(this);
    }


    private void Calculate_Click(object? sender, RoutedEventArgs e)
    {
        string surname = SurnameTextBox.Text?.Trim() ?? string.Empty;
        string? weightText = WeightTextBox.Text;
        string? heightText = HeightTextBox.Text;

        if (string.IsNullOrWhiteSpace(surname) || string.IsNullOrWhiteSpace(weightText) || string.IsNullOrWhiteSpace(heightText))
        {
            ShowError("Заполните все текстовые поля ввода!");
            return;
        }

        weightText = weightText.Replace(',', '.');
        heightText = heightText.Replace(',', '.');

        if (!double.TryParse(weightText, NumberStyles.Any, CultureInfo.InvariantCulture, out double weight) || weight < 20 || weight > 300)
        {
            ShowError("Вес должен быть числом от 20 до 300 кг!");
            return;
        }

        if (!double.TryParse(heightText, NumberStyles.Any, CultureInfo.InvariantCulture, out double heightCm) || heightCm < 100 || heightCm > 250)
        {
            ShowError("Рост должен быть числом от 100 до 250 см!");
            return;
        }

        double heightM = heightCm / 100.0;
        double bmi = weight / (heightM * heightM);
        string output;

        if (BmiRadioButton.IsChecked == true)
        {
            output = $"Студент: {surname}. ИМТ = {bmi:F2} кг/м²";
        }
        else if (CategoryRadioButton.IsChecked == true)
        {
            output = $"Студент: {surname}. Категория: {GetBmiCategory(bmi)} (ИМТ = {bmi:F2})";
        }
        else
        {
            double ideal = heightCm < 165 ? heightCm - 100 : (heightCm <= 175 ? heightCm - 105 : heightCm - 110);
            output = $"Студент: {surname}. Рекомендуемый вес: {ideal:F1} кг";
        }

        if (ExplanationCheckBox.IsChecked == true)
        {
            output += $"\nПояснение: {GetExplanation(bmi)}";
        }

        ResultTextBlock.Foreground = Brushes.Green;
        ResultTextBlock.Text = output;
    }

    private void ShowError(string message)
    {
        ResultTextBlock.Foreground = Brushes.Red;
        ResultTextBlock.Text = $"Ошибка: {message}";
    }

    private static string GetBmiCategory(double bmi) => bmi switch
    {
        < 16.0 => "Выраженный дефицит массы тела",
        < 18.5 => "Недостаточная масса тела",
        < 25.0 => "Нормальная масса тела",
        < 30.0 => "Избыточная масса тела",
        < 35.0 => "Ожирение I степени",
        < 40.0 => "Ожирение II степени",
        _ => "Ожирение III степени"
    };

    private static string GetExplanation(double bmi)
    {
        if (bmi < 18.5) return "Масса тела ниже нормы ВОЗ.";
        if (bmi < 25.0) return "Показатель в пределах нормы ВОЗ (18,5–24,9).";
        return "Масса тела превышает норму ВОЗ.";
    }
}
