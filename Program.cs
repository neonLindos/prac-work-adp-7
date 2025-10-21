// See https://aka.ms/new-console-template for more information


void TestTask1()
{
    var remote = new RemoteControl(3);

    var light = new Light();
    var ac = new AirConditioner();
    var tv = new TV();

    // Настройка команд на кнопки
    remote.SetCommand(0, new LightOnCommand(light), new LightOffCommand(light));
    remote.SetCommand(1, new ACOnCommand(ac), new ACOffCommand(ac));
    remote.SetCommand(2, new TVOnCommand(tv), new TVOffCommand(tv));

    // Использование обычных команд
    remote.PressOnButton(0);
    remote.PressOffButton(0);
    remote.PressUndoButton();

    remote.PressOnButton(1);
    remote.PressOffButton(1);
    remote.PressUndoButton();

    // Макрокоманда: включаем свет, ТВ и кондиционер одновременно
    var partyOn = new MacroCommand(new List<ICommand> { new LightOnCommand(light), new TVOnCommand(tv), new ACOnCommand(ac) });
    var partyOff = new MacroCommand(new List<ICommand> { new LightOffCommand(light), new TVOffCommand(tv), new ACOffCommand(ac) });

    remote.SetCommand(0, partyOn, partyOff);

    Console.WriteLine("\n--- Макрокоманда: Вечеринка ---");
    remote.PressOnButton(0);
    remote.PressUndoButton();
}

void TestTask2()
{
    var logger = new ConsoleLogger();
    var emailService = new DummyEmailService(logger);

    // Пример 1: PDF
    logger.Info("=== Демонстрация: PDF отчёт ===");
    var pdf = new PdfReport(logger, emailService);
    pdf.GenerateReport();

    // Пример 2: Excel (CSV-совместимый)
    logger.Info("=== Демонстрация: Excel отчёт ===");
    var excel = new ExcelReport(logger, emailService);
    excel.GenerateReport();

    // Пример 3: HTML
    logger.Info("=== Демонстрация: HTML отчёт ===");
    var html = new HtmlReport(logger, emailService);
    html.GenerateReport();

    // Пример 4: CSV (расширение функционала)
    logger.Info("=== Демонстрация: CSV отчёт ===");
    var csv = new CsvReport(logger, emailService);
    csv.GenerateReport();

    logger.Info("Демонстрация завершена.");
}

void TestTask3()
{
    var mediator = new ChatMediator();

    mediator.CreateChannel("general");
    mediator.CreateChannel("random");

    var alice = new User("Alice", mediator);
    var bob = new User("Bob", mediator);
    var charlie = new User("Charlie", mediator);

    mediator.Register("general", alice);
    mediator.Register("general", bob);
    mediator.Register("general", charlie);


    alice.Send("general", "Hello everyone!");
    bob.Send("general", "Hi Alice!");
    charlie.Send("general", "Hey folks!");
}


TestTask1();
TestTask2();
TestTask3();