namespace DiscountApp;

public class PremiumCustomer : Customer
{
    public PremiumCustomer(
        string first, 
        string last, 
        string type = "Premium") : base(first, last, type)
    {
        DiscountAmount = 0.1m;
    }

    public override void CalculateDiscountAmount()
    {
        //increment transaction counter
        NumOfTransactions++;
        
        Console.WriteLine("Performing a transaction");
    }
}