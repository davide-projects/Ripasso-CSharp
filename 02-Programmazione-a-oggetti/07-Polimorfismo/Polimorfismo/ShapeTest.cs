using Polimorfismo.Model;
namespace Polimorfismo

{
    public static class ShapeTest
    {
        public static void RunTest()
        {

            Console.WriteLine("\n-- CASI VALIDI ---");

            List<Shape> shapes = new List<Shape>()
            {
                new Circle("Cerchio",5),
                new Rectangle("Rettangolo",4, 6),
                new Triangle("Triangolo",3, 4)
            };

            double totalArea = 0;
            foreach (var shape in shapes)
            {
                Console.WriteLine(shape.GetDescription());
                totalArea += shape.CalculateArea();
            }
            Console.WriteLine($"Area totale: {totalArea:F2}");

            Console.WriteLine("\n-- CASI NON  VALIDI ---");
            try
            {
                new Circle("", 5);
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine("\nTest: Nome vuoto  \n" + ex.Message);
            }

            try
            {
                new Circle("Cerchio", -5);
            }
            catch (ArgumentOutOfRangeException ex)
            {
                Console.WriteLine("\nTest: Raggio non valido  \n" + ex.Message);
            }

            try
            {
                new Circle("Cerchio", double.NaN);
            }
            catch (ArgumentOutOfRangeException ex)
            {
                Console.WriteLine("\nTest: Raggio non valido  \n" + ex.Message);
            }

            try
            {
                new Rectangle("Rettangolo", 4, -6);
            }
            catch (ArgumentOutOfRangeException ex)
            {
                Console.WriteLine("\nTest: Altezza non valida  \n" + ex.Message);
            }
        }
    }
}
