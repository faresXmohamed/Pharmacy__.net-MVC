using Pharmacy.BLL.Entities;
using Pharmacy.BLL.Enums;
using Pharmacy.BLL.DTOs;

namespace Pharmacy.BLL.Interfaces
{
    public interface IOrderRepository
    {
        Task<int> GetTotalOrdersAsync();

        Task<decimal> GetTotalSalesAsync();

        Task<decimal> GetSalesByPeriodAsync(
            DateTime startDate,
            DateTime endDate);

        Task<List<BranchSalesDto>> GetBranchSalesByPeriodAsync(
            DateTime startDate,
            DateTime endDate);

        Task<List<Order>> GetRecentOrdersAsync(int count);

        Task<List<Order>> GetAllOrdersAsync();

        Task<Order?> GetOrderByIdAsync(int id);

        Task<List<Order>> GetOrdersByUserIdAsync(string userId);

        Task<bool> UpdateOrderStatusAsync(int id, OrderStatus status);

        Task<int> CreateOrderFromCartAsync(Order order, string userId);
    }
}