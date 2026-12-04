namespace Classi_Astratte.Model
{
    public abstract class Employee
    {
        public string FirstName { get; }
        public string LastName { get; }
        public string FullName => $"{FirstName} {LastName}";
        public int EmployeeId { get; }
        private static int _nextId = 0;
        public string FormattedId => EmployeeId.ToString("D4");

        public ContractType ContractType { get; }


        protected Employee(string firstName, string lastName, ContractType contractType)
        {
            if (string.IsNullOrWhiteSpace(firstName))
            {
                throw new ArgumentException("\nErrore: Nome richiesto", nameof(firstName));
            }
            if (string.IsNullOrWhiteSpace(lastName))
            {
                throw new ArgumentException("\nErrore: Cognome richiesto", nameof(lastName));
            }

            EmployeeId = _nextId++;
            FirstName = firstName.Trim();
            LastName = lastName.Trim();
            ContractType = contractType;
        }

        public abstract decimal CalculateSalary();
        public virtual string GetSummary()
        {
            return $"--- Dati Dipendente ---\n" +
                $"Id: {FormattedId}\n" +
                $"Nome Completo: {FullName}\n" +
                $"Stipendio: € {CalculateSalary():F2}\n" +
                $"Tipo Contratto: {ContractType}";
        }
    }

    public enum ContractType
    {
        FullTime,
        Contractor
    }
}
