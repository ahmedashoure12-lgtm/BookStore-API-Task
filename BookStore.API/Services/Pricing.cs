namespace BookStore.API.Services;

// مكان واحد لحساب الأسعار، نفس معادلة BookService (السعر × (100 - الخصم) / 100) بتقريب لأقرب سنت
public static class Pricing
{
    public static decimal Round2(decimal value) => Math.Round(value, 2, MidpointRounding.AwayFromZero);

    public static decimal FinalPrice(decimal price, int? discountPercentage)
        => Round2(price * (100 - (discountPercentage ?? 0)) / 100m);
}
