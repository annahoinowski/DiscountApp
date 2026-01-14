namespace DiscountApp;

class Program
{
    static void Main(string[] args)
    {
        Customer anna = new TrialCustomer("Anna", "Hoinowski");
        Customer bilbo = new PremiumCustomer("Bilbo", "Baggins");
        Customer james = new ProCustomer("James", "Potter");
        
        DoPurchases(anna);
        DoPurchases(bilbo);
        DoPurchases(james);
        
    }

    static void DoPurchases(Customer customer)
    {
        Console.WriteLine("Starting purchases");
        customer.PrintName();
        Console.WriteLine();
        for (int i = 0; i < 10; i++)
        {
            //print the resulting amount
            Console.WriteLine($"Customer's discount is: {customer.DiscountAmount}");
            
            //do a purchase for the customer
            customer.CalculateDiscountAmount();
            
        }
    }
}