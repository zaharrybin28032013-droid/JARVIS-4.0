using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Input;

namespace Jarvis.Windows;

public partial class MainWindow : Window
{
    private readonly string _dataDirectory = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "JARVIS4");
    private string MemoryFile => Path.Combine(_dataDirectory, "memory.txt");

    public MainWindow()
    {
        InitializeComponent();
        Directory.CreateDirectory(_dataDirectory);
        SystemStatus.Text = "LOCAL CORE READY";
        AppendMessage("JARVIS", $"Локальная память готова. Сохранено заметок: {ReadMemory().Count}. Скажите «помощь» для списка команд.");
    }

    private void SendButton_Click(object sender, RoutedEventArgs e) => ProcessInput();

    private void UserInput_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.Enter)
        {
            ProcessInput();
            e.Handled = true;
        }
    }

    private void ProcessInput()
    {
        var input = UserInput.Text.Trim();
        if (input.Length == 0) return;
        UserInput.Clear();
        AppendMessage("ВЫ", input);

        var normalized = input.ToLowerInvariant();
        string response;

        if (normalized is "помощь" or "help" or "команды")
        {
            response = "Доступные команды:\n• время / дата\n• запомни: текст заметки\n• что ты помнишь\n• открой блокнот\n• открой калькулятор\n• открой папку памяти\n• очисти чат";
        }
        else if (normalized is "время" or "который час" or "сколько времени")
            response = $"Сейчас {DateTime.Now:HH:mm}, сэр.";
        else if (normalized is "дата" or "какое сегодня число")
            response = $"Сегодня {DateTime.Now:dd.MM.yyyy}, сэр.";
        else if (normalized.StartsWith("запомни:") || normalized.StartsWith("запомни "))
        {
            var note = input.Substring("запомни".Length).Trim().TrimStart(':').Trim();
            if (note.Length == 0) response = "Укажите текст заметки после команды «запомни».";
            else
            {
                File.AppendAllText(MemoryFile, $"{DateTime.Now:yyyy-MM-dd HH:mm:ss}\t{note}{Environment.NewLine}", Encoding.UTF8);
                response = "Сохранил заметку в локальной памяти, сэр.";
            }
        }
        else if (normalized is "что ты помнишь" or "покажи память" or "мои заметки")
        {
            var notes = ReadMemory();
            response = notes.Count == 0 ? "В локальной памяти пока нет заметок."
                : "Последние заметки:\n" + string.Join("\n", notes.TakeLast(20));
        }
        else if (normalized is "открой блокнот" or "запусти блокнот")
            response = LaunchAllowed("notepad.exe", "Блокнот");
        else if (normalized is "открой калькулятор" or "запусти калькулятор")
            response = LaunchAllowed("calc.exe", "Калькулятор");
        else if (normalized is "открой папку памяти")
        {
            OpenMemoryFolder();
            response = "Открыл папку локальной памяти, сэр.";
        }
        else if (normalized is "очисти поле диалога" or "очисти чат")
        {
            ChatLog.Clear();
            response = "История на экране очищена. Файл памяти не затронут.";
        }
        else
            response = "Я пока работаю в локальном командном режиме. Я не подключён к языковой модели, поэтому не буду выдавать за ИИ обычный шаблонный ответ. Напишите «помощь» для списка доступных команд.";

        AppendMessage("JARVIS", response);
    }

    private static string LaunchAllowed(string executable, string displayName)
    {
        try
        {
            Process.Start(new ProcessStartInfo(executable) { UseShellExecute = true });
            return $"{displayName} запущен, сэр.";
        }
        catch (Exception ex)
        {
            return $"Не удалось открыть {displayName}: {ex.Message}";
        }
    }

    private System.Collections.Generic.List<string> ReadMemory()
    {
        if (!File.Exists(MemoryFile)) return new();
        return File.ReadAllLines(MemoryFile, Encoding.UTF8)
            .Where(line => !string.IsNullOrWhiteSpace(line)).ToList();
    }

    private void AppendMessage(string speaker, string message)
    {
        ChatLog.AppendText($"{Environment.NewLine}{speaker}: {message}{Environment.NewLine}");
        ChatLog.ScrollToEnd();
    }

    private void OpenMemoryFolder()
    {
        Directory.CreateDirectory(_dataDirectory);
        Process.Start(new ProcessStartInfo("explorer.exe", _dataDirectory) { UseShellExecute = true });
    }

    private void OpenMemoryFolder_Click(object sender, RoutedEventArgs e) => OpenMemoryFolder();
}
