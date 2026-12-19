
using UnityEngine;

// Defines a common contract for discount implementations.
public interface IDiscount
{
    float CalculateDiscount(float amount);
}

public class StandardDiscount : IDiscount
{
    private float discountRate = 0.10f;

    public float CalculateDiscount(float amount)
    {
        float discountAmount = amount * discountRate;
        float payableAmount = amount - discountAmount;

        return payableAmount;
    }
}

public class PremiumDiscount : IDiscount
{
    private float discountRate = 0.20f;

    public float CalculateDiscount(float amount)
    {
        float discountAmount = amount * discountRate;
        float payableAmount = amount - discountAmount;

        return payableAmount;
    }
}

// Supports new discount types without modification.
public class DiscountSystem
{
    public void ApplyDiscount(IDiscount discount, float amount)
    {
        Debug.Log(discount.CalculateDiscount(amount));
    }
}

// Extends the system with a new discount type.
public class HolidayDiscount : IDiscount
{
    private float discountRate = 0.30f;

    public float CalculateDiscount(float amount)
    {
        float discountAmount = amount * discountRate;
        float payableAmount = amount - discountAmount;

        return payableAmount;
    }
}

public class OCPDemo : MonoBehaviour
{
    [ContextMenu("Run OCP Tests")]
    private void RunOCPTests()
    {
        DiscountSystem discountSystem = new DiscountSystem();

        StandardDiscount standard = new StandardDiscount();
        PremiumDiscount premium = new PremiumDiscount();
        HolidayDiscount holiday = new HolidayDiscount();

        // Tests 1-3: Discounts applied to 1000.
        discountSystem.ApplyDiscount(standard, 1000);
        discountSystem.ApplyDiscount(premium, 1000);
        discountSystem.ApplyDiscount(holiday, 1000);

        // Tests 4-6: Discounts applied to 2000.
        discountSystem.ApplyDiscount(standard, 2000);
        discountSystem.ApplyDiscount(premium, 2000);
        discountSystem.ApplyDiscount(holiday, 2000);
    }
}
