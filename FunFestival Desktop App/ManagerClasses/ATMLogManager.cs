using System.Globalization;
using System.Text;

namespace ManagerClasses
{
    public class ATMLogManager
    {
        public string OrganizationBankAccount { get; set; }

        public ATMLogManager(string organizationBankAccount)
        {
            if (string.IsNullOrWhiteSpace(organizationBankAccount))
            {
                throw new ArgumentException("Organization bank account cannot be null or empty.");
            }

            OrganizationBankAccount = organizationBankAccount;
        }
        public string GenerateLog(DateTime startDate, DateTime endDate, List<(string UserAccount, decimal Amount)> transactions)
        {
            if (startDate >= endDate)
            {
                throw new ArgumentException("Start date must be earlier than end date.");
            }

            if (transactions == null || transactions.Count == 0)
            {
                throw new ArgumentException("Transactions cannot be null or empty.");
            }

            StringBuilder logBuilder = new StringBuilder();

            logBuilder.AppendLine(OrganizationBankAccount);
            logBuilder.AppendLine(startDate.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture));
            logBuilder.AppendLine(endDate.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture));

            decimal totalDeposits = 0;
            foreach (var transaction in transactions)
            {
                totalDeposits += transaction.Amount;
            }
            logBuilder.AppendLine(totalDeposits.ToString("F2", CultureInfo.InvariantCulture));

            foreach (var transaction in transactions)
            {
                logBuilder.AppendLine($"{transaction.UserAccount} {transaction.Amount:F2}");
            }

            return logBuilder.ToString();
        }
        public void SaveLogToFile(string logContent, string filePath)
        {
            if (string.IsNullOrWhiteSpace(logContent))
            {
                throw new ArgumentException("Log content cannot be null or empty.");
            }

            if (string.IsNullOrWhiteSpace(filePath))
            {
                throw new ArgumentException("File path cannot be null or empty.");
            }

            File.WriteAllText(filePath, logContent);
        }
    }
}
