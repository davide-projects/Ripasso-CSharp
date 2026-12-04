using Gestione_Errori;
using Gestione_Errori.Exceptions;
using Gestione_Errori.Services;

Console.WriteLine("Servizio Prenotazioni");

BookingService bookingService = new BookingService("Sala Conferenze", 100);


MenuOption selectedOption;

do
{
    selectedOption = ReadMenuOption("Scegli un'operazione: ");

    switch (selectedOption)
    {
        case MenuOption.ReserveUnits:
            int quantity = ReadInt("Inserisci il numero di prenotazioni: ");
            bool isSessionOpen = false;
            try
            {
                isSessionOpen = true;
                string confirmation = bookingService.Reserve(quantity);
                Console.WriteLine("Prenotazione aggiunta");
                Console.WriteLine(confirmation);
            }
            catch (ArgumentOutOfRangeException ex)
            {
                Console.WriteLine(ex.Message);
            }
            catch (InsufficientAvailabilityException ex)
            {
                Console.WriteLine(ex.Message);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Errore imprevisto: {ex.Message}");
            }
            finally
            {
                if (isSessionOpen)
                {
                    isSessionOpen = false;
                    Console.WriteLine("[Pulizia] Sessione di prenotazione chiusa.");
                }
            }
            break;

        case MenuOption.ShowAvailability:
            Console.WriteLine("--- Disponibilità --- ");
            Console.WriteLine($"Servizio: {bookingService.ServiceName}");
            Console.WriteLine($"Disponibilità: {bookingService.AvailableQuantity}");
            Console.WriteLine($"Prenotati:{bookingService.BookedQuantity}");
            break;

        case MenuOption.RunTest:
            BookingTest.RunTest();
            break;

        case MenuOption.Exit:
            Console.WriteLine("Uscita dal programma");
            break;
    }
}

while (selectedOption != MenuOption.Exit);

MenuOption ReadMenuOption(string prompt)
{
    Console.WriteLine("\nQuale operazione vuoi eseguire?");
    Console.WriteLine($"{(int)MenuOption.ReserveUnits}. Prenota posti");
    Console.WriteLine($"{(int)MenuOption.ShowAvailability}. Mostra disponibilità attuale");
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

int ReadInt(string prompt)
{
    do
    {
        string input = ReadInput(prompt);
        if (int.TryParse(input, out int value))
        {
            return value;
        }
        Console.WriteLine("Errore: Inserisci un numero intero valido. Riprova.");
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
            Console.WriteLine("Errore: L'input non può essere vuoto. Riprova.");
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
    ReserveUnits = 1,
    ShowAvailability = 2,
    RunTest = 3,
    Exit = 0
}
