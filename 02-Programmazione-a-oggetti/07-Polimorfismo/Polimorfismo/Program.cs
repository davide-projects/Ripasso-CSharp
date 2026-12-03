using Polimorfismo;
using Polimorfismo.Model;

Console.WriteLine("Polimorfismo");

List<Shape> shapes = new List<Shape>();
MenuOption selectedOption;


do
{
    selectedOption = ReadMenuOption("Scegli un'operazione: ");

    switch (selectedOption)
    {
        case MenuOption.AddCircle:
            var radius = ReadDoublePositive("\nInserisci il raggio del cerchio: ");
            shapes.Add(new Circle(radius));
            Console.WriteLine($"Cerchio registrato con successo!");
            break;

        case MenuOption.AddRectangle:
            var width = ReadDoublePositive("\nInserisci la larghezza del rettangolo: ");
            var height = ReadDoublePositive("\nInserisci l'altezza del rettangolo: ");
            shapes.Add(new Rectangle(width, height));
            Console.WriteLine($"Rettangolo registrato con successo!");
            break;

        case MenuOption.AddTriangle:
            var baseLength = ReadDoublePositive("\nInserisci la base del triangolo: ");
            var triangleHeight = ReadDoublePositive("\nInserisci l'altezza del triangolo: ");
            shapes.Add(new Triangle(baseLength, triangleHeight));
            Console.WriteLine("Triangolo registrato con successo!");
            break;

        case MenuOption.ShowShapesAndTotalArea:
            Console.WriteLine($"{(int)MenuOption.ShowShapesAndTotalArea}." +
                $"Mostra forme e area totale");

            if (shapes.Count == 0)
            {
                Console.WriteLine("\nNessuna forma registrata.");
                break;
            }

            double totalArea = 0;
            foreach (var shape in shapes)
            {
                Console.WriteLine($"- {shape.GetDescription()}");
                totalArea += shape.CalculateArea();
            }
            Console.WriteLine($"Area totale: {totalArea:F2}");
            break;

        case MenuOption.Exit:
            Console.WriteLine("Uscita dal programma.");
            break;
    }
}

while (selectedOption != MenuOption.Exit);

ShapeTest.RunTest();
double ReadDoublePositive(string prompt)
{
    double value;
    do
    {
        string input = ReadInput(prompt);
        if (double.TryParse(input, out value) && double.IsFinite(value) && value > 0)
        {
            return value;
        }
        else
        {
            Console.WriteLine("Errore: Il numero deve essere maggiore di zero. Riprova!");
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
    Console.WriteLine($"{(int)MenuOption.AddCircle}. Aggiungi Cerchio");
    Console.WriteLine($"{(int)MenuOption.AddRectangle}. Aggiungi Rettangolo");
    Console.WriteLine($"{(int)MenuOption.AddTriangle}. Aggiungi Triangolo");
    Console.WriteLine($"{(int)MenuOption.ShowShapesAndTotalArea}. Mostra lista forme e area totale");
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

enum MenuOption
{
    AddCircle = 1,
    AddRectangle = 2,
    AddTriangle = 3,
    ShowShapesAndTotalArea = 4,
    Exit = 0
}