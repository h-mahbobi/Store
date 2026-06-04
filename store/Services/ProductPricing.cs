namespace store.Services
{
    public static class ProductPricing
    {
        public static int CalculatePriceAfterDiscount(int price, string discount)
        {
            if (string.IsNullOrWhiteSpace(discount) || discount == "0")
                return price;

            if (discount.Contains("%"))
            {
                var percent = int.Parse(discount.Replace("%", ""));
                return price - ((price * percent) / 100);
            }

            return price - int.Parse(discount.Replace("%", ""));
        }

        public static int CalculatePriceAfterTax(int priceAfterDiscount, int tax)
        {
            return priceAfterDiscount + (priceAfterDiscount * tax / 100);
        }
    }
}
