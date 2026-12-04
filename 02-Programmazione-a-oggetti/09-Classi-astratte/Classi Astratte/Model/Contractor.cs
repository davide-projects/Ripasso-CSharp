namespace Classi_Astratte.Model
{
    public class Contractor : Employee
    {
        public decimal HourlyRate { get; }
        public decimal WorkedHours { get; }

        public const decimal MinHourlyRate = 10m;
        public const decimal MinWorkedHours = 15m;

        public Contractor(string firstName, string lastName, decimal hourlyRate, decimal workedHours)
            : base(firstName, lastName, ContractType.Contractor)
        {
            if (hourlyRate < MinHourlyRate)
            {
                throw new ArgumentOutOfRangeException(nameof(hourlyRate), $"\nErrore: Devi inserire almeno {MinHourlyRate}");
            }
            if (workedHours < MinWorkedHours)
            {
                throw new ArgumentOutOfRangeException(nameof(workedHours), $"\nErrore: Devi inserire almeno {MinWorkedHours}");
            }
            HourlyRate = hourlyRate;
            WorkedHours = workedHours;
        }

        public override decimal CalculateSalary() => HourlyRate * WorkedHours;
    }
}
