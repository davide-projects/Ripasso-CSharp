using Interfacce.Model;
using Interfacce.Model.Interface;

namespace Interfacce
{
    public static class InterfaceTest
    {
        public static void RunTest()
        {
            Console.WriteLine("--- CASI VALIDI ---");

            List<IPrintable> printers = new List<IPrintable>
            {
                new LaserPrinter("LaserJet Pro"),
                new PdfExporter("PDF Exporter", "C:\\Output"),
                new MultifunctionPrinter("HP LaserJet")
            };

            foreach (IPrintable printable in printers)
            {
                if (printable is IScannable scanner)
                {
                    Console.WriteLine(scanner.Scan("Fattura_01.pdf"));
                }
                Console.WriteLine(printable.Print("Contratto di lavoro"));
            }


            Console.WriteLine("\n--- CASI NON VALIDI ---");

            ExpectArgumentException("Costruttore LaserPrint vuoto", () => new LaserPrinter(""));
            ExpectArgumentException("Costruttore PdfExporter cartella vuota", () => new PdfExporter("PDF Exporter", "   "));
            ExpectArgumentException("Print con contenuto vuoto", () => printers[0].Print(""));
            ExpectArgumentException("Scan con documento vuoto", () => ((IScannable)printers[2]).Scan(""));
        }
        private static void ExpectArgumentException(string testName, Action action)
        {
            try
            {
                action();
                Console.WriteLine($"FALLITO: {testName} nessuna eccezione sollevata");
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"OK ({testName})\n{ex.Message}");
                Console.WriteLine();
                return;
            }
        }
    }
}