string bankRecords =""" 
                    DEPOSIT, 1000, InitialBalance
                    DEPOSIT, 500, regularDeposit 
                    WITHDRAWAL, 1000, Rent
                    DEPOSIT, 700, Gift
                    WITHDRAWAL, 300, Groceries
                    """;


double currentBalance = 0.0;

var reader = new StringReader(bankRecords);
string? line;
while((line = reader.ReadLine()) is not null   )
{
    if (string.IsNullOrWhiteSpace(line)) continue;
    
    string[] parts = line.Split(',');

    string? transactionType = parts[0]?.Trim();
    
    if (double.TryParse(parts[1].Trim(), out double amount))
    {

        if (transactionType.ToUpper() is "DEPOSIT")
        {
            currentBalance += amount;
        }
        else if (transactionType.ToUpper() is "WITHDRAWAL")
        {
            currentBalance -= amount;
        }
    }

    Console.WriteLine($"{line.Trim()} => Parsed Amount: {amount}, New Balance: {currentBalance}");

}

static IEnumerable<(TransactionType type, double amount)> TransactionRecords(string inputText)
{
    var reader = new StringReader(inputText);
    string? line;
    while((line = reader.ReadLine()) is not null   )
    {
        if (string.IsNullOrWhiteSpace(line)) continue;
        
        string[] parts = line.Split(',');

        string? transactionType = parts[0]?.Trim();
   
        if (double.TryParse(parts[1].Trim(), out double amount))
        {
            if(transactionType?.ToUpper() is "DEPOSIT")
            yield return (TransactionType.Deposit, amount);
            else if(transactionType?.ToUpper() is "WITHDRAWAL")
            yield return(TransactionType.Withdrawal, amount);
            
        }
        else
        {
            yield return(TransactionType.Invalid, 0.0);
        }  
    }
}

currentBalance = 0.0;
foreach(var transaction in TransactionRecords(bankRecords))
{
    currentBalance += transaction switch
    {
        (TransactionType.Deposit, var amount) => amount,
        (TransactionType.Withdrawal, var amount) => -amount, _ =>0.0,
    };
    Console.WriteLine($"{transaction.type} => Parsed Amount: {transaction.amount},  New Balance: {currentBalance}");
}

currentBalance = 0.0;
foreach(var transaction in TransactionRecordsType(bankRecords))
{
    currentBalance += transaction switch
    {
        Deposit d => d.Amount,
        Withdrawal w => -w.amount, _ => 0.0, 
    };
    Console.WriteLine($"{transaction} => New Balance: {currentBalance}");

}

static IEnumerable<object> TransactionRecordsType(string inputText)
{
    var reader = new StringReader(inputText);
    string? line;
    while((line = reader.ReadLine()) is not null   )
    {
       // if (string.IsNullOrWhiteSpace(line)) continue;
        
        string[] parts = line.Split(',');

        string? transactionType = parts[0]?.Trim();
   
        if (double.TryParse(parts[1].Trim(), out double amount))
        {
            if(transactionType?.ToUpper() is "DEPOSIT")
            yield return new Deposit(amount, parts[2]);
            else if(transactionType?.ToUpper() is "WITHDRAWAL")
            yield return new Withdrawal(amount, parts[2]);
            
        }
        else
        {
            yield return TransactionType.Invalid;
        }  
    }
}
//Define enumerations for transaction types
public enum TransactionType
{
    Deposit,
    Withdrawal,
    Invalid
}

public record Deposit(double Amount, string Description);
public record Withdrawal(double amount, string description);
