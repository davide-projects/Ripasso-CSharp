using Enum_Record;

Console.WriteLine("Ordine e Stato");

string orderId = ReadInput("Inserisci l'Id: ");
decimal amount = ReadDecimal("Inserisci L'ammontare dell'ordine: ");
Order order = new Order(orderId, amount);

MenuOption selectedOption;

do
{
    selectedOption = ReadMenuOption("Scegli un'operazione: ");

    switch (selectedOption)
    {
        case MenuOption.ChangeOrderStatus:
            OrderStatus newStatus = ReadOrderStatus("Scegli il nuovo stato: ");
            var statusResult = order.ChangeStatus(newStatus);
            Console.WriteLine(statusResult.Message);
            break;

        case MenuOption.OrderSummary:
            Console.WriteLine(order.GetSummary());
            break;

        case MenuOption.OrderComparison:
            Console.WriteLine("\n--- CONFRONTO RECORD (BONUS) ---");
            Order firstCopy = new Order(order.OrderId, order.Amount);
            Order secondCopy = new Order(order.OrderId, order.Amount);

            Console.WriteLine($"Confronto con stessi dati" +
                $"(firstCopy == secondCopy):" +
                $"{firstCopy == secondCopy}");

            firstCopy.ChangeStatus(OrderStatus.Confirmed);
            Console.WriteLine($"Confronto dopo modifica stato" +
                $"(firstCopy == secondCopy):" +
                $"{firstCopy == secondCopy}");
            break;

        case MenuOption.Exit:
            Console.WriteLine("Uscita programma\nArriverci!");
            break;
    }
}
while (selectedOption != MenuOption.Exit);


Console.WriteLine("\n-- CASI LIMITE ---");
Console.WriteLine("\nTest: Id non inserito");
try
{
    new Order("", 100m);
}
catch (ArgumentException ex)
{
    Console.WriteLine(ex.Message);
}

Console.WriteLine("\nTest: Ammontare ordine inferiore a 0");
try
{
    new Order("Ordine fuori Range", -50m);
}
catch (ArgumentOutOfRangeException ex)
{
    Console.WriteLine(ex.Message);
}

Console.WriteLine("\nTest: Transizione non consentita");
var testOrder = new Order("Ordine con transizione rifiutata", 75m);
var result = testOrder.ChangeStatus(OrderStatus.Delivered);
Console.WriteLine(result.Message);

OrderStatus ReadOrderStatus(string prompt)
{
    Console.WriteLine("\n--- STATO ORDINI ---");
    Console.WriteLine($"{(int)OrderStatus.Pending}. In attesa");
    Console.WriteLine($"{(int)OrderStatus.Confirmed}. Confermato");
    Console.WriteLine($"{(int)OrderStatus.Shipped}. Inviato");
    Console.WriteLine($"{(int)OrderStatus.Delivered}. Consegnato");
    Console.WriteLine($"{(int)OrderStatus.Cancelled}. Cancellato");
    do
    {
        int value;
        string input = ReadInput(prompt);
        if (int.TryParse(input, out value) && Enum.IsDefined(typeof(OrderStatus), value))
        {
            return (OrderStatus)value;
        }
        Console.WriteLine("Errore: stato non valido. Riprova.");
    }
    while (true);
}

decimal ReadDecimal(string prompt)
{
    decimal value;
    do
    {
        string input = ReadInput(prompt);
        if (decimal.TryParse(input, out value) && value > 0)
        {
            return value;
        }
        else
        {
            Console.WriteLine($"Errore: Il numero deve essere maggiore di 0. Riprova!");
        }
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

MenuOption ReadMenuOption(string prompt)
{
    Console.WriteLine("\nQuale operazione vuoi eseguire?");
    Console.WriteLine($"{(int)MenuOption.ChangeOrderStatus}. Cambia stato ordine");
    Console.WriteLine($"{(int)MenuOption.OrderSummary}. Riepilogo ordine");
    Console.WriteLine($"{(int)MenuOption.OrderComparison}. Confronta due record");
    Console.WriteLine($"{(int)MenuOption.Exit}. Esci");
    do
    {
        string input = ReadInput(prompt);
        if (int.TryParse(input, out int value) && Enum.IsDefined(typeof(MenuOption), value))
        {
            return (MenuOption)value;
        }

        Console.WriteLine("Errore: scegli un'opzione valida dal menu.");
    }
    while (true);
}

enum MenuOption
{

    ChangeOrderStatus = 1,
    OrderSummary = 2,
    OrderComparison = 3,
    Exit = 0,
}