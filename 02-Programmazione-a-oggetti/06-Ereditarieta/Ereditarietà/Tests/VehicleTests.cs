using Ereditarietà.Model;

namespace Ereditarietà.Tests
{
    public class VehicleTests
    {
        public static void RunAll()
        {
            Console.WriteLine("\n-- CASI LIMITE ---");

            Console.WriteLine("\nTest: Brand Non inserito");
            try
            {
                new Car("", "A4", 2010, "AB394JL", 5);
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine(ex.Message);
            }

            Console.WriteLine("\nTest: Anno Non Valido");
            try
            {
                new Motorcycle("Benelli", "M3", 1800, "AB394JL", 2);
            }
            catch (ArgumentOutOfRangeException ex)
            {
                Console.WriteLine(ex.Message);
            }

            Console.WriteLine("\nTest: Porte Non Valide");
            try
            {
                new Car("Audi", "A4", 2010, "AB394JL", 7);
            }
            catch (ArgumentOutOfRangeException ex)
            {
                Console.WriteLine(ex.Message);
            }

            Console.WriteLine("\nTest: Cilindrata Non Valida");
            try
            {
                new Motorcycle("Audi", "A4", 2010, "AB394JL", -100);
            }
            catch (ArgumentOutOfRangeException ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
    }
}
