using System.Text;

public abstract class ReportGenerator
    {
        protected readonly ILogger Logger;
        protected readonly IEmailService EmailService;

        protected ReportGenerator(ILogger logger, IEmailService emailService = null)
        {
            Logger = logger ?? throw new ArgumentNullException(nameof(logger));
            EmailService = emailService;
        }

        // Шаблонный метод — финальный алгоритм создания отчёта
        public void GenerateReport()
        {
            try
            {
                Logger.Info($"Начало генерации: {GetReportTypeName()}");

                var data = CollectData();
                Logger.Info("Данные собраны");

                var header = GenerateHeader();
                Logger.Info("Шапка сформирована");

                var body = GenerateBody(data);
                Logger.Info("Тело отчёта сформировано");

                var formatted = FormatReport(header, body);
                Logger.Info("Отчёт отформатирован");

                // Hook: возможность выполнить дополнительные действия перед сохранением
                BeforeSaveHook();

                if (CustomerWantsSave(out var saveTarget))
                {
                    var bytes = SaveReport(formatted, saveTarget);
                    Logger.Info($"Отчёт сохранён: {saveTarget}");
                    // Hook: отправка по почте, если требуется (демонстрация)
                    if (CustomerWantsSend(out var emailTo))
                    {
                        if (EmailService != null)
                            EmailService.Send(emailTo, $"Отчёт: {GetReportTypeName()}", bytes, Path.GetFileName(saveTarget));
                        else
                            Logger.Warn("EmailService не сконфигурирован — пропускаем отправку");
                    }
                }
                else
                {
                    Logger.Info("Сохранение отменено пользователем");
                }

                AfterGenerateHook();
                Logger.Info($"Завершено: {GetReportTypeName()}");
            }
            catch (Exception ex)
            {
                Logger.Error("Ошибка при генерации отчёта", ex);
                // В реальном проекте — rethrow или специфичная обработка
            }
        }

        // Шаги алгоритма (некоторые абстрактные, некоторые виртуальные — hooks)
        protected abstract string GetReportTypeName();
        protected abstract object CollectData();
        protected abstract string GenerateHeader();
        protected abstract string GenerateBody(object data);
        protected abstract byte[] SaveReport(string formattedReport, string targetPath);

        // Форматирование по умолчанию — можно переопределить
        protected virtual string FormatReport(string header, string body)
        {
            var sb = new StringBuilder();
            sb.AppendLine(header);
            sb.AppendLine(new string('-', 40));
            sb.AppendLine(body);
            return sb.ToString();
        }

        // Hooks: опциональные действия
        protected virtual void BeforeSaveHook() { }
        protected virtual void AfterGenerateHook() { }

        // Вспомогательные методы для интерактивных решений — с валидацией
        // Возвращаем путь сохранения (если true). Реализовано с валидацией ввода.
        protected virtual bool CustomerWantsSave(out string path)
        {
            path = null;
            // По умолчанию — сохраняем в файле с именем типа отчёта и timestamp
            string defaultName = $"{GetReportTypeName()}_{DateTime.Now:yyyyMMdd_HHmmss}";
            Console.Write($"Сохранить отчёт? [y/n] (по умолчанию y). Введите путь или оставьте пустым для '{defaultName}.txt': ");
            var input = Console.ReadLine()?.Trim();

            if (string.IsNullOrEmpty(input))
            {
                path = defaultName + ".txt";
                return true;
            }

            // Обработка ответов вида 'y'/'n'
            if (string.Equals(input, "y", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(input, "yes", StringComparison.OrdinalIgnoreCase))
            {
                path = defaultName + ".txt";
                return true;
            }

            if (string.Equals(input, "n", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(input, "no", StringComparison.OrdinalIgnoreCase))
            {
                return false;
            }

            // Если введён путь — проверяем корректность (простая проверка)
            try
            {
                var dir = Path.GetDirectoryName(input);
                if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
                {
                    Console.Write($"Каталог '{dir}' не существует. Создать? [y/n]: ");
                    var create = Console.ReadLine()?.Trim();
                    if (string.Equals(create, "y", StringComparison.OrdinalIgnoreCase))
                    {
                        Directory.CreateDirectory(dir);
                        path = input;
                        return true;
                    }
                    else
                    {
                        Logger.Warn("Пользователь отказался создавать каталог. Отмена сохранения.");
                        return false;
                    }
                }
                // Если путь корректен — используем
                path = input;
                return true;
            }
            catch (Exception ex)
            {
                Logger.Error("Некорректный путь для сохранения", ex);
                return false;
            }
        }

        // Hook: спрашиваем отправлять ли по почте
        protected virtual bool CustomerWantsSend(out string emailTo)
        {
            emailTo = null;
            Console.Write("Отправить отчёт по e-mail? [y/n]: ");
            var input = Console.ReadLine()?.Trim();
            if (string.Equals(input, "y", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(input, "yes", StringComparison.OrdinalIgnoreCase))
            {
                Console.Write("Введите e-mail получателя: ");
                var em = Console.ReadLine()?.Trim();
                if (string.IsNullOrEmpty(em) || !em.Contains("@"))
                {
                    Logger.Warn("Некорректный e-mail — пропускаем отправку");
                    return false;
                }
                emailTo = em;
                return true;
            }
            return false;
        }
    }

    // Реализация PDF-отчёта (эмулируем генерацию PDF как байты)
    public class PdfReport : ReportGenerator
    {
        public PdfReport(ILogger logger, IEmailService emailService = null) : base(logger, emailService) { }

        protected override string GetReportTypeName() => "PDFReport";

        protected override object CollectData()
        {
            // В реальном коде — запрос к БД и т.д.
            return new { Items = new[] { ("Продукт A", 10), ("Продукт B", 5) } };
        }

        protected override string GenerateHeader()
        {
            return "PDF Отчёт\nСгенерирован: " + DateTime.Now;
        }

        protected override string GenerateBody(object data)
        {
            var sb = new StringBuilder();
            dynamic d = data;
            foreach (var row in d.Items)
            {
                sb.AppendLine($"{row.Item1}: {row.Item2}");
            }
            return sb.ToString();
        }

        protected override string FormatReport(string header, string body)
        {
            // Особое форматирование для PDF (эмуляция)
            var sb = new StringBuilder();
            sb.AppendLine("<<PDF START>>");
            sb.AppendLine(header);
            sb.AppendLine("=== CONTENT ===");
            sb.AppendLine(body);
            sb.AppendLine("<<PDF END>>");
            return sb.ToString();
        }

        protected override byte[] SaveReport(string formattedReport, string targetPath)
        {
            // Эмулируем PDF: сохраняем в текстовый файл с .pdf расширением
            if (string.IsNullOrWhiteSpace(targetPath))
                targetPath = $"report_{DateTime.Now:yyyyMMdd_HHmmss}.pdf";
            if (!Path.HasExtension(targetPath)) targetPath += ".pdf";
            var bytes = Encoding.UTF8.GetBytes(formattedReport);
            File.WriteAllBytes(targetPath, bytes);
            return bytes;
        }
    }

    // Реализация Excel-отчёта (упрощённо — CSV, но класс называется ExcelReport)
    public class ExcelReport : ReportGenerator
    {
        public ExcelReport(ILogger logger, IEmailService emailService = null) : base(logger, emailService) { }

        protected override string GetReportTypeName() => "ExcelReport";

        protected override object CollectData()
        {
            // Пример: таблица с заголовками и значениями
            return new List<(string, int)> { ("Яблоки", 50), ("Апельсины", 30), ("Бананы", 25) };
        }

        protected override string GenerateHeader()
        {
            return "Название;Количество";
        }

        protected override string GenerateBody(object data)
        {
            var sb = new StringBuilder();
            var list = data as List<(string, int)>;
            foreach (var (name, qty) in list)
            {
                sb.AppendLine($"{name};{qty}");
            }
            return sb.ToString();
        }

        protected override byte[] SaveReport(string formattedReport, string targetPath)
        {
            // Сохраняем как CSV (совместимо с Excel). Обеспечиваем .csv расширение.
            if (string.IsNullOrWhiteSpace(targetPath))
                targetPath = $"report_{DateTime.Now:yyyyMMdd_HHmmss}.csv";
            if (!Path.HasExtension(targetPath)) targetPath += ".csv";

            var bytes = Encoding.UTF8.GetBytes(formattedReport);
            File.WriteAllBytes(targetPath, bytes);
            return bytes;
        }
    }

    // Реализация HTML-отчёта
    public class HtmlReport : ReportGenerator
    {
        public HtmlReport(ILogger logger, IEmailService emailService = null) : base(logger, emailService) { }

        protected override string GetReportTypeName() => "HtmlReport";

        protected override object CollectData()
        {
            return new { Title = "Отчёт по продажам", Rows = new[] { ("A", 1), ("B", 2) } };
        }

        protected override string GenerateHeader()
        {
            return "<h1>Отчёт</h1>";
        }

        protected override string GenerateBody(object data)
        {
            dynamic d = data;
            var sb = new StringBuilder();
            sb.AppendLine("<table>");
            sb.AppendLine("<tr><th>Item</th><th>Qty</th></tr>");
            foreach (var r in d.Rows)
            {
                sb.AppendLine($"<tr><td>{r.Item1}</td><td>{r.Item2}</td></tr>");
            }
            sb.AppendLine("</table>");
            return sb.ToString();
        }

        protected override string FormatReport(string header, string body)
        {
            return $"<!doctype html><html><head><meta charset='utf-8'></head><body>{header}{body}</body></html>";
        }

        protected override byte[] SaveReport(string formattedReport, string targetPath)
        {
            if (string.IsNullOrWhiteSpace(targetPath))
                targetPath = $"report_{DateTime.Now:yyyyMMdd_HHmmss}.html";
            if (!Path.HasExtension(targetPath)) targetPath += ".html";

            var bytes = Encoding.UTF8.GetBytes(formattedReport);
            File.WriteAllBytes(targetPath, bytes);
            return bytes;
        }

        protected override void BeforeSaveHook()
        {
            // Пример hook: мини-minification (очень простой)
            Logger.Info("HTML: выполняем BeforeSaveHook (мини-удаление лишних переводов строк)");
        }
    }

    // Дополнительный тип: CSV-отчёт (расширение функционала)
    public class CsvReport : ReportGenerator
    {
        public CsvReport(ILogger logger, IEmailService emailService = null) : base(logger, emailService) { }

        protected override string GetReportTypeName() => "CSVReport";

        protected override object CollectData()
        {
            return new List<string[]> {
                new []{"Name","Score"},
                new []{"Ivan","95"},
                new []{"Maria","88"}
            };
        }

        protected override string GenerateHeader()
        {
            // Для CSV header — первая строка
            return null; // будем формировать вместе с телом
        }

        protected override string GenerateBody(object data)
        {
            var rows = data as List<string[]>;
            var sb = new StringBuilder();
            foreach (var row in rows)
            {
                sb.AppendLine(string.Join(",", row));
            }
            return sb.ToString();
        }

        protected override byte[] SaveReport(string formattedReport, string targetPath)
        {
            if (string.IsNullOrWhiteSpace(targetPath))
                targetPath = $"report_{DateTime.Now:yyyyMMdd_HHmmss}.csv";
            if (!Path.HasExtension(targetPath)) targetPath += ".csv";

            var bytes = Encoding.UTF8.GetBytes(formattedReport);
            File.WriteAllBytes(targetPath, bytes);
            return bytes;
        }
    }