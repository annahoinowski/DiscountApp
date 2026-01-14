namespace DiscountApp;

public class ProCustomer : Customer
{
    private int DiscountUpperLimit = 5;
    public ProCustomer(string first, string last, string type = "Pro") : base(first, last, type)
    {
        DiscountAmount = 0.25m;
    }

    public override void CalculateDiscountAmount()
    {
        //increment transaction counter
        NumOfTransactions++;
        if (NumOfTransactions >= DiscountUpperLimit)
        {
            SetDiscountAmount(0.10m);
        }
        
        Console.WriteLine($"Performing a transaction");
        Console.WriteLine("Sending a thank you note");
    }
}