using Classi_Astratte;
using Classi_Astratte.Model;

Console.WriteLine("Classi Astratte");

List<Employee> employees = new List<Employee>();

MenuOption selectedOption;

do
{
    selectedOption = ReadMenuOption("Scegli un'operazione: ");

    switch (selectedOption)
    {
        case MenuOption.AddFullTimeEmployee:
            string employeeFirstName = ReadInput("Inserisci il nome del dipendente: ");
            string employeeLastName = ReadInput("Inserisci il cognome del dipendente: ");
            decimal fullTimeEmployeeSalary = ReadDecimal("Inserisci lo stipendio mensile: ", FullTimeEmployee.MinMonthlySalary);
            decimal fullTimeEmployeeBonus = ReadDecimal("Inserisci il bonus del dipendente: ", FullTimeEmployee.MinMonthlyBonus);
            FullTimeEmployee fullTimeEmployee = new FullTimeEmployee(employeeFirstName, employeeLastName, fullTimeEmployeeSalary, fullTimeEmployeeBonus);
            employees.Add(fullTimeEmployee);
            Console.WriteLine("Dipendente a tempo pieno aggiunto");
            break;

        case MenuOption.AddContractor:
            string contractorFirstName = ReadInput("Inserisci il nome del collaboratore: ");
            string contractorLastName = ReadInput("Inserisci il cognome del collaboratore: ");
            decimal contractorHoursRate = ReadDecimal("Inserisci la tariffa oraria: ", Contractor.MinHourlyRate);
            decimal contractorWorkedHours = ReadDecimal("Inserisci le ore lavorate: ", Contractor.MinWorkedHours);
            Contractor contractor = new Contractor(contractorFirstName, contractorLastName, contractorHoursRate, contractorWorkedHours);
            employees.Add(contractor);
            Console.WriteLine("Collaboratore aggiunto");
            break;

        case MenuOption.CalculateAndShowSalaries:
            if (employees.Count == 0)
            {
                Console.WriteLine("Nessun dipendente in lista");
                break;
            }

            decimal totalSalary = 0m;
            foreach (var employee in employees)
            {
                Console.WriteLine($" - {employee.GetSummary()}");
                Console.WriteLine("--------------------");
                totalSalary += employee.CalculateSalary();
            }
            Console.WriteLine($"Stipendi totali: € {totalSalary:F2}");
            break;

        case MenuOption.RunTest:
            EmployeeTest.RunTest();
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
    Console.WriteLine($"{(int)MenuOption.AddFullTimeEmployee}. Aggiungi Dipendente a tempo pieno");
    Console.WriteLine($"{(int)MenuOption.AddContractor}. Aggiungi Collaboratore");
    Console.WriteLine($"{(int)MenuOption.CalculateAndShowSalaries}. Calcola e mostra gli stipendi");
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


decimal ReadDecimal(string prompt, decimal minValue)
{
    do
    {
        string input = ReadInput(prompt);
        if (decimal.TryParse(input, out decimal value) && value >= minValue)
        {
            return value;
        }
        else
        {
            Console.WriteLine($"Errore: Il numero deve essere almeno di {minValue}. Riprova!");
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
    AddFullTimeEmployee = 1,
    AddContractor = 2,
    CalculateAndShowSalaries = 3,
    RunTest = 4,
    Exit = 0
}