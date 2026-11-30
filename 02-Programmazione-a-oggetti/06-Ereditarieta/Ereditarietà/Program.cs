using Ereditarietà.Model;
using Ereditarietà.Tests;

Console.WriteLine("Concessionario Auto");

List<Vehicle> vehicles = new();
MenuOption selectedOption;

do
{
    selectedOption = ReadMenuOption("Scegli un'operazione: ");

    switch (selectedOption)
    {
        case MenuOption.AddCar:
            var autoData = ReadCommonVehicleData();
            int doorsCount = ReadIntRange("Numero porte (2-5): ", 2, 5);
            vehicles.Add(new Car
                (
                autoData.Brand,
                autoData.Model,
                autoData.Year,
                autoData.LicensePlate,
                doorsCount
                ));
            Console.WriteLine("Veicolo registrato con successo!");
            break;

        case MenuOption.AddMotorcycle:
            var motoData = ReadCommonVehicleData();
            int displacement = ReadIntRange("Cilindrata in cc (1-3000): ", 1, 3000);
            vehicles.Add(new Motorcycle
                (
                motoData.Brand,
                motoData.Model,
                motoData.Year,
                motoData.LicensePlate,
                displacement));
            Console.WriteLine("Veicolo registrato con successo!");
            break;

        case MenuOption.ListVehicles:
            if (vehicles.Count == 0)
            {
                Console.WriteLine("Nessun Veicolo Registrato!");
            }
            foreach (var vehicle in vehicles)
            {
                Console.WriteLine(vehicle.GetDescription());
            }
            break;

        case MenuOption.Exit:
            Console.WriteLine("Uscita programma\nArriverci!");
            break;
    }
}
while (selectedOption != MenuOption.Exit);

VehicleTests.RunAll();

(string Brand, string Model, int Year, string LicensePlate) ReadCommonVehicleData()
{
    string brand = ReadInput("Marca: ");
    string model = ReadInput("Modello: ");
    int year = ReadIntRange("Anno di immatricolazione: ", 1886, DateTime.Now.Year + 1);
    string licensePlate = ReadInput("Targa: ");
    return (brand, model, year, licensePlate);
}

MenuOption ReadMenuOption(string prompt)
{
    Console.WriteLine("\nQuale operazione vuoi eseguire?");
    Console.WriteLine($"{(int)MenuOption.AddCar}. Aggiungi Auto");
    Console.WriteLine($"{(int)MenuOption.AddMotorcycle}. Aggiungi Moto");
    Console.WriteLine($"{(int)MenuOption.ListVehicles}. Lista Veicoli");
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

int ReadIntRange(string prompt, int min, int max)
{
    int value;
    do
    {
        string input = ReadInput(prompt);
        if (int.TryParse(input, out value) && value >= min && value <= max)
        {
            return value;
        }
        else
        {
            Console.WriteLine($"Errore: Il numero deve essere tra {min} e {max}. Riprova!");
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

enum MenuOption
{

    AddCar = 1,
    AddMotorcycle = 2,
    ListVehicles = 3,
    Exit = 0,
}