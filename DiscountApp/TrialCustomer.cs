namespace DiscountApp;

public class TrialCustomer : Customer
{
    private int DiscountUpperLimit = 3;
    public TrialCustomer(
        string first, 
        string last, 
        string type = "Trial") : base(first, last, type)
    {
        DiscountAmount = 0.1m;
    }

    public void DoStuff()
    {
        Console.WriteLine($"Doing stuff");
    }

    public override void CalculateDiscountAmount()
    {
        //increment transaction counter
        NumOfTransactions++;
        if (NumOfTransactions >= DiscountUpperLimit)
        {
            SetDiscountAmount(0);
        }
        
        Console.WriteLine($"Performing a transaction");
    }
}