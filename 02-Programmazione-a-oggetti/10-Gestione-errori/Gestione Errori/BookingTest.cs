using Gestione_Errori.Exceptions;
using Gestione_Errori.Services;

namespace Gestione_Errori
{
    public static class BookingTest
    {
        public static void RunTest()
        {
            Console.WriteLine("\n-- CASI VALIDI ---");

            BookingService bookingService1 = new BookingService("Prenotazione Standard", 50);

            BookingService bookingService2 = new BookingService("Aula Magna", 25);

            string resultStandard = bookingService1.Reserve(6, BookingType.Standard);
            Console.WriteLine(resultStandard);

            string resultGroup = bookingService1.Reserve(8, BookingType.Group);
            Console.WriteLine(resultGroup);

            string resultVip = bookingService2.Reserve(25, BookingType.Vip);
            Console.WriteLine(resultVip);

            if (bookingService1.AvailableQuantity == 36 && bookingService2.AvailableQuantity == 0)
            {
                Console.WriteLine("OK (Contatori aggiornati correttamente)");
            }
            else
            {
                Console.WriteLine($"FALLITO (Contatori errati: {bookingService1.AvailableQuantity}, {bookingService2.AvailableQuantity})");
            }

            Console.WriteLine("\n-- CASI NON  VALIDI ---");

            ExpectException<ArgumentException>("Nome servizio vuoto", () => new BookingService("   ", 10));
            ExpectException<ArgumentOutOfRangeException>("Capacità zero o negativa", () => new BookingService("Sala", 0));
            ExpectException<ArgumentOutOfRangeException>("Quantità prenotazione zero", () => bookingService1.Reserve(0));
            ExpectException<ArgumentOutOfRangeException>("Quantità prenotazione negativa", () => bookingService1.Reserve(-3));
            ExpectException<InsufficientAvailabilityException>("Prenotazioni esaurite", () => bookingService2.Reserve(1));
            ExpectException<ArgumentException>("Gruppo con meno di 5 unità", () => bookingService1.Reserve(4, BookingType.Group));
            ExpectException<ArgumentException>("Tipo prenotazione non valido", () => bookingService1.Reserve(2, (BookingType)99));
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