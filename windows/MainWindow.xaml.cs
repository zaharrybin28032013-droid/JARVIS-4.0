using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;

namespace Jarvis.Windows;

public partial class MainWindow : Window
{
    private static readonly HttpClient Http = new() { Timeout = TimeSpan.FromSeconds(90) };
    private readonly string _dataDirectory = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "JARVIS4");
    private string MemoryFile => Path.Combine(_dataDirectory, "memory.txt");
    private string SettingsFile => Path.Combine(_dataDirectory, "settings.json");
    private readonly List<ChatTurn> _conversation = new();
    private bool _isBusy;

    private sealed record ChatTurn(string role, string content);
    private sealed record JarvisSettings(string Endpoint, string Model, string ApiKeyEnvironmentVariable);

    public MainWindow()
    {
        InitializeComponent();
        Directory.CreateDirectory(_dataDirectory);
        EnsureSettingsFile();
        SystemStatus.Text = "LOCAL CORE READY";
        AppendMessage("JARVIS", $"Локальная память готова. Сохранено заметок: {ReadMemory().Count}. " +
            "Свободный диалог подключается через настройки. Скажите «помощь» для команд.");
    }

    private void EnsureSettingsFile()
    {
        if (File.Exists(SettingsFile)) return;
        var defaults = new JarvisSettings(
            "https://api.openai.com/v1/chat/completions",
            "gpt-4o-mini",
            "JARVIS_API_KEY");
        File.WriteAllText(SettingsFile,
            JsonSerializer.Serialize(defaults, new JsonSerializerOptions { WriteIndented = true }),
            new UTF8Encoding(false));
    }

    private JarvisSettings LoadSettings()
    {
        var json = File.ReadAllText(SettingsFile, Encoding.UTF8);
        return JsonSerializer.Deserialize<JarvisSettings>(json)
            ?? throw new InvalidDataException("Файл settings.json имеет неверный формат.");
    }

    private async void SendButton_Click(object sender, RoutedEventArgs e) => await ProcessInputAsync();

    private async void UserInput_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.Enter)
        {
            await ProcessInputAsync();
            e.Handled = true;
        }
    }

    private async Task ProcessInputAsync()
    {
        if (_isBusy) return;
        var input = UserInput.Text.Trim();
        if (input.Length == 0) return;
        UserInput.Clear();
        AppendMessage("ВЫ", input);

        var normalized = input.ToLowerInvariant();
        string? localResponse = null;

        if (normalized is "помощь" or "help" or "команды")
            localResponse = "Команды: время / дата; запомни: текст; что ты помнишь; " +
                "открой блокнот; открой калькулятор; открой папку памяти; очисти чат. " +
                "Любые другие фразы отправляются в подключённую языковую модель.";
        else if (normalized is "время" or "который час" or "сколько времени")
            localResponse = $"Сейчас {DateTime.Now:HH:mm}, сэр.";
        else if (normalized is "дата" or "какое сегодня число")
            localResponse = $"Сегодня {DateTime.Now:dd.MM.yyyy}, сэр.";
        else if (normalized.StartsWith("запомни:") || normalized.StartsWith("запомни "))
        {
            var note = input["запомни".Length..].Trim().TrimStart(':').Trim();
            if (note.Length == 0) localResponse = "Укажите текст после команды «запомни».";
            else
            {
                File.AppendAllText(MemoryFile,
                    $"{DateTime.Now:yyyy-MM-dd HH:mm:ss}\t{note}{Environment.NewLine}", Encoding.UTF8);
                localResponse = "Сохранил заметку в локальной памяти, сэр.";
            }
        }
        else if (normalized is "что ты помнишь" or "покажи память" or "мои заметки")
        {
            var notes = ReadMemory();
            localResponse = notes.Count == 0 ? "В локальной памяти пока нет заметок."
                : "Последние заметки:\n" + string.Join("\n", notes.TakeLast(20));
        }
        else if (normalized is "открой блокнот" or "запусти блокнот")
            localResponse = LaunchAllowed("notepad.exe", "Блокнот");
        else if (normalized is "открой калькулятор" or "запусти калькулятор")
            localResponse = LaunchAllowed("calc.exe", "Калькулятор");
        else if (normalized is "открой папку памяти")
        {
            OpenMemoryFolder();
            localResponse = "Открыл папку локальной памяти, сэр.";
        }
        else if (normalized is "очисти поле диалога" or "очисти чат")
        {
            ChatLog.Clear();
            _conversation.Clear();
            localResponse = "История диалога очищена. Файл долговременной памяти не затронут.";
        }

        if (localResponse is not null)
        {
            AppendMessage("JARVIS", localResponse);
            return;
        }

        await AskLanguageModelAsync(input);
    }

    private async Task AskLanguageModelAsync(string input)
    {
        _isBusy = true;
        SystemStatus.Text = "AI THINKING";
        SendButton.IsEnabled = false;
        try
        {
            var settings = LoadSettings();
            if (!Uri.TryCreate(settings.Endpoint, UriKind.Absolute, out var endpoint) ||
                (endpoint.Scheme != Uri.UriSchemeHttps && endpoint.Scheme != Uri.UriSchemeHttp))
                throw new InvalidDataException("В settings.json указан неверный Endpoint.");

            var key = Environment.GetEnvironmentVariable(settings.ApiKeyEnvironmentVariable);
            var request = new HttpRequestMessage(HttpMethod.Post, endpoint);
            if (!string.IsNullOrWhiteSpace(key))
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", key);

            var messages = new List<ChatTurn>
            {
                new("system", "Ты JARVIS 4.0 — персональный ассистент. Отвечай естественно на русском языке, " +
                    "обращайся к пользователю «сэр», если это уместно. Будь дружелюбным, точным и честным. " +
                    "Не утверждай, что выполнил действия на компьютере, если приложение этого не сделало.")
            };
            messages.AddRange(_conversation.TakeLast(16));
            messages.Add(new ChatTurn("user", input));

            request.Content = new StringContent(JsonSerializer.Serialize(new
            {
                model = settings.Model,
                messages,
                temperature = 0.7
            }), Encoding.UTF8, "application/json");

            using var response = await Http.SendAsync(request);
            var body = await response.Content.ReadAsStringAsync();
            if (!response.IsSuccessStatusCode)
                throw new HttpRequestException($"Сервер ИИ вернул {(int)response.StatusCode}: {body}");

            using var document = JsonDocument.Parse(body);
            var answer = document.RootElement.GetProperty("choices")[0]
                .GetProperty("message").GetProperty("content").GetString();

            if (string.IsNullOrWhiteSpace(answer))
                throw new InvalidDataException("Сервер ИИ вернул пустой ответ.");

            _conversation.Add(new ChatTurn("user", input));
            _conversation.Add(new ChatTurn("assistant", answer.Trim()));
            if (_conversation.Count > 32) _conversation.RemoveRange(0, _conversation.Count - 32);
            AppendMessage("JARVIS", answer.Trim());
            SystemStatus.Text = "AI ONLINE";
        }
        catch (FileNotFoundException)
        {
            AppendMessage("JARVIS", "Не найден файл настроек. Перезапустите приложение, чтобы создать его.");
            SystemStatus.Text = "AI NOT CONFIGURED";
        }
        catch (Exception ex)
        {
            AppendMessage("JARVIS", "Не удалось получить ответ от ИИ: " + ex.Message +
                "\nПроверьте подключение, Endpoint, Model и переменную API-ключа в settings.json / Windows.");
            SystemStatus.Text = "AI OFFLINE";
        }
        finally
        {
            _isBusy = false;
            SendButton.IsEnabled = true;
        }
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

    private List<string> ReadMemory()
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
