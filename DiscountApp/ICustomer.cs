namespace DiscountApp;

public interface ICustomer
{
    //contract for what methods a customer should have
    void SetDiscountAmount(decimal discount);
    void PrintName();
    void CalculateDiscountAmount();
}