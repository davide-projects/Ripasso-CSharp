using Classi_Astratte.Model;

namespace Classi_Astratte
{
    public static class EmployeeTest
    {
        public static void RunTest()
        {
            Console.WriteLine("\n-- CASI VALIDI ---");

            List<Employee> employees = new List<Employee>()
            {
                new FullTimeEmployee("Mario", "Rossi", 1200.45m, 146.55m),
                new FullTimeEmployee("Anna", "Verdi", 1500m),
                new Contractor("Gino", "Bianchi", 15.65m, 34m)
            };

            decimal totalSalary = 0m;
            foreach (var employee in employees)
            {
                Console.WriteLine(employee.GetSummary());
                totalSalary += employee.CalculateSalary();
                Console.WriteLine("-----------");
            }
            Console.WriteLine($"Stipendi totali: {totalSalary:F2}");

            Console.WriteLine("\n-- CASI NON  VALIDI ---");

            ExpectException<ArgumentException>("Costruttore nome FullTymeEmployee vuoto", () => new FullTimeEmployee("", "Rossi", 0m));
            ExpectException<ArgumentException>("Costruttore cognome FullTymeEmployee vuoto", () => new FullTimeEmployee("Mario", " ", 0m));
            ExpectException<ArgumentOutOfRangeException>("Stipendio non valido", () => new FullTimeEmployee("Gino", "Bianchi", -1200m));
            ExpectException<ArgumentOutOfRangeException>("Bonus non valido", () => new FullTimeEmployee("Pino", "Verdi", 1200m, -100m));
            ExpectException<ArgumentOutOfRangeException>("Tariffa non valida", () => new Contractor("Luca", "Carboni", 5m ,10m));
            ExpectException<ArgumentOutOfRangeException>("Ore non valide", () => new Contractor("Fiorenzo", "Pesu", 23.54m, -10m));

        }

        private static void ExpectException<TException>(string testName, Action action)
            where TException : Exception
        {
            try
            {
                action();
                Console.WriteLine($"\nFALLITO ({testName}): nessuna eccezione sollevata.");
            }
            catch (TException ex)
            {
                Console.WriteLine($"\nOK ({testName}): {ex.Message}");
            }
        }
    }
}