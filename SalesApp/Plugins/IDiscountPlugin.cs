using System;

namespace SalesApp
{
    /// <summary>
    /// Bước 1 (Tích hợp Plugin): Tạo một Interface (giao diện chuẩn).
    /// Đây đóng vai trò như một "lỗ cắm" (hole) trong sơ đồ kiến trúc Plugin.
    /// Bất kỳ plugin tính mã giảm giá nào cũng phải có hàm CalculateDiscount.
    /// </summary>
    public interface IDiscountPlugin
    {
        // Hàm tính toán giá sau khi giảm
        // Nhận vào giá gốc (originalPrice) và trả về giá sau chiết khấu
        decimal CalculateDiscount(decimal originalPrice);
    }
}