using Interfacce.Model;
using Interfacce.Model.Interface;

Console.WriteLine("Interfacce");

List<IPrintable> printables = new List<IPrintable>();
List<IScannable> scannables = new List<IScannable>();

MenuOption selectedOption;

do
{
    selectedOption = ReadMenuOption("Scegli un'operazione: ");

    switch (selectedOption)
    {
        case MenuOption.AddLaserPrinter:
            var laserName = ReadInput("Inserisci il modello della stampante a laser: ");
            printables.Add(new LaserPrinter(laserName));
            Console.WriteLine("Stampante laser registrata con successo!");
            break;

        case MenuOption.AddPdfExporter:
            var pdfExporter = ReadInput("Inserisci il nome dell'esportatore PDF: ");
            var outputFolder = ReadInput("Inserisci la cartella di output per i PDF: ");
            printables.Add(new PdfExporter(pdfExporter, outputFolder));
            Console.WriteLine("Esportatore PDF registrato con successo!");
            break;

        case MenuOption.AddMultifunctionPrinter:
            var multifunctionName = ReadInput("Inserisci il modello della stampante multifunzione: ");
            var multifunctionPrinter = new MultifunctionPrinter(multifunctionName);
            printables.Add(multifunctionPrinter);
            scannables.Add(multifunctionPrinter);
            Console.WriteLine("Stampante multifunzione registrata con successo!");
            break;

        case MenuOption.PrintDocuments:
            if (printables.Count == 0)
            {
                Console.WriteLine("Nessun dispositivo di stampa registrato.");
                break;
            }
            string documentContent = ReadInput("Inserisci il contenuto del documento da stampare: ");
            foreach (IPrintable printable in printables)
            {
                Console.WriteLine(printable.Print(documentContent));
            }
            break;

        case MenuOption.ScanDocuments:
            if (scannables.Count == 0)
            {
                Console.WriteLine("Nessun dispositivo di scansione registrato.");
                break;
            }
            string scanDestination = ReadInput("Inserisci il documento da scansionare: ");
            foreach (IScannable scannable in scannables)
            {
                Console.WriteLine(scannable.Scan(scanDestination));
            }
            break;

        case MenuOption.RunTest:
            Interfacce.InterfaceTest.RunTest();
            break;

        case MenuOption.Exit:
            Console.WriteLine("Uscita dal programma.");
            break;
    }
}

while (selectedOption != MenuOption.Exit);


MenuOption ReadMenuOption(string prompt)
{
    Console.WriteLine("\nQuale operazione vuoi eseguire?");
    Console.WriteLine($"{(int)MenuOption.AddLaserPrinter}. Aggiungi Stampante a Laser");
    Console.WriteLine($"{(int)MenuOption.AddPdfExporter}. Aggiungi Esportatore PDF");
    Console.WriteLine($"{(int)MenuOption.AddMultifunctionPrinter}. Aggiungi Stampante Multifunzione");
    Console.WriteLine($"{(int)MenuOption.PrintDocuments}. Stampa Documenti");
    Console.WriteLine($"{(int)MenuOption.ScanDocuments}. Scansiona Documenti");
    Console.WriteLine($"{(int)MenuOption.RunTest}. Esegui i Test");
    Console.WriteLine($"{(int)MenuOption.Exit}. Esci");
    do
    {
        string input = ReadInput(prompt);
        if (int.TryParse(input, out int value) && Enum.IsDefined(typeof(MenuOption), value))
        {
            return (MenuOption)value;
        }

        Console.WriteLine("\nErrore: scegli un'opzione valida dal menu.");
    }
    while (true);
}

string ReadInput(string prompt)
{
    do
    {
        Console.WriteLine(prompt);
        string? input = Console.ReadLine();
        if (string.IsNullOrWhiteSpace(input))
        {
            Console.WriteLine("Errore: l'input non può essere vuoto. Riprova.");
        }
        else
        {
            return input.Trim();
        }
    }
    while (true);
}

enum MenuOption
{
    AddLaserPrinter = 1,
    AddPdfExporter = 2,
    AddMultifunctionPrinter = 3,
    PrintDocuments = 4,
    ScanDocuments = 5,
    RunTest = 6,
    Exit = 0
}