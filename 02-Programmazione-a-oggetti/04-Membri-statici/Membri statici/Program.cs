using Membri_statici;
Console.WriteLine("Contatore sessione");

Console.WriteLine("Numero di sessione attive: " + Session.GetTotalSessions());

List<Session> sessions = new();
bool addAnother;

do
{
    string username = ReadInput("Inserisci lo username: ");
    try
    {
        Session session = new Session(username);
        sessions.Add(session);
        Console.WriteLine($"\nSessione Creata\n" +
            $"Id assegnato: {session.SessionId}\n" +
            $"Sessioni totali: {Session.GetTotalSessions()}");

    }
    catch (ArgumentException ex)
    {
        Console.WriteLine(ex.Message);
    }
    addAnother = ReadConfirmation("\nVuoi creare un'altra sessione? (S/N): ");
}
while (addAnother);


PrintSessions(sessions);

Console.WriteLine();

Console.WriteLine("Test Casi NON Validi");

try
{
    new Session(" ");
}
catch (ArgumentException ex)
{
    Console.WriteLine($"Test OK (bloccato): {ex.Message}");
}
Console.WriteLine($"\nSessioni totali dopo il tentativo fallito: {Session.GetTotalSessions()}");


void PrintSessions(List<Session> sessions)
{
    if (sessions.Count == 0)
    {
        Console.WriteLine("Nessuna Sessione registrata");
        return;
    }
    Console.WriteLine("\n--- Riepilogo Sessioni --- ");
    foreach (var session in sessions)
    {
        Console.WriteLine(session.GetInfo());
        Console.WriteLine();
    }
    Console.WriteLine();
    Console.WriteLine($"Sessioni Totali: {Session.GetTotalSessions()}");
}


bool ReadConfirmation(string prompt)
{
    while (true)
    {
        string input = ReadInput(prompt);
        if (input.Equals("S", StringComparison.OrdinalIgnoreCase))
        {
            return true;
        }
        if (input.Equals("N", StringComparison.OrdinalIgnoreCase))
        {
            return false;
        }
        Console.WriteLine("Errore: inserisci 'S' per Sì o 'N' per No.");
    }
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