namespace Classi_Astratte.Model
{
    public class FullTimeEmployee : Employee
    {
        public decimal MonthlySalary { get; }
        public decimal MonthlyBonus { get; }

        public const decimal MinMonthlySalary = 600m;
        public const decimal MinMonthlyBonus = 0m;

        public FullTimeEmployee(string firstName, string lastName, decimal monthlySalary, decimal monthlyBonus = 0m)
            : base(firstName, lastName, ContractType.FullTime)
        {
            if (monthlySalary < MinMonthlySalary)
            {
                throw new ArgumentOutOfRangeException(nameof(monthlySalary), $"\nErrore: Devi inserire almeno il valore {MinMonthlySalary}");
            }
            if (monthlyBonus < MinMonthlyBonus)
            {
                throw new ArgumentOutOfRangeException(nameof(monthlyBonus), $"\nErrore: Devi inserire almeno il valore di {MinMonthlyBonus}");
            }

            MonthlySalary = monthlySalary;
            MonthlyBonus = monthlyBonus;
        }

        public override decimal CalculateSalary() => MonthlySalary + MonthlyBonus;
    }
}
