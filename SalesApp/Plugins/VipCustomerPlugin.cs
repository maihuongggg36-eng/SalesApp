using System;

namespace SalesApp
{
    /// <summary>
    /// Bước 2 (Tích hợp Plugin): Tạo class thực thi Interface.
    /// Đây đóng vai trò như một "phích cắm" (peg). Gắn vào hệ thống để mở rộng tính năng
    /// mà không cần sửa code cũ.
    /// </summary>
    public class VipCustomerPlugin : IDiscountPlugin
    {
        /// <summary>
        /// Thực thi logic giảm giá cho khách VIP (Ví dụ: Giảm 10%)
        /// </summary>
        public decimal CalculateDiscount(decimal originalPrice)
        {
            // Logic: Khách VIP được giảm 10% (tức là nhân với 0.9)
            return originalPrice * 0.9m;
        }
    }
}