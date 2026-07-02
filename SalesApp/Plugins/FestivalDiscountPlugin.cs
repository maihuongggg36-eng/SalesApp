using System;

namespace SalesApp.Plugins
{
    public class FestivalDiscountPlugin : IDiscountPlugin
    {
        public string Name => "Giảm giá Lễ hội";

        public decimal CalculateDiscount(decimal totalAmount)
        {
            // Sử dụng hậu tố 'm' cho kiểu decimal
            decimal discountPercentage = 0.05m;
            return totalAmount * discountPercentage;
        }
    }
}