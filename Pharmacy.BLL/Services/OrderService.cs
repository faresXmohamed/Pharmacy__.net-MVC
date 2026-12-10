using Pharmacy.BLL.Entities;
using Pharmacy.BLL.Enums;
using Pharmacy.BLL.Interfaces;
using Pharmacy.BLL.DTOs;

namespace Pharmacy.BLL.Services
{
    public class OrderService : IOrderService
    {
        private readonly IOrderRepository _orderRepository;

        public OrderService(IOrderRepository orderRepository)
        {
            _orderRepository = orderRepository;
        }

        public async Task<int> GetTotalOrdersAsync()
        {
            return await _orderRepository.GetTotalOrdersAsync();
        }

        public async Task<decimal> GetTotalSalesAsync()
        {
            return await _orderRepository.GetTotalSalesAsync();
        }

        public async Task<decimal> GetSalesByPeriodAsync(
            DateTime startDate,
            DateTime endDate)
        {
            return await _orderRepository.GetSalesByPeriodAsync(
                startDate,
                endDate);
        }

        public async Task<List<BranchSalesDto>> GetBranchSalesByPeriodAsync(
            DateTime startDate,
            DateTime endDate)
        {
            return await _orderRepository.GetBranchSalesByPeriodAsync(
                startDate,
                endDate);
        }

        public async Task<List<Order>> GetRecentOrdersAsync(int count)
        {
            return await _orderRepository.GetRecentOrdersAsync(count);
        }

        public async Task<List<Order>> GetAllOrdersAsync()
        {
            return await _orderRepository.GetAllOrdersAsync();
        }

        public async Task<Order?> GetOrderByIdAsync(int id)
        {
            return await _orderRepository.GetOrderByIdAsync(id);
        }

        public async Task<List<Order>> GetOrdersByUserIdAsync(string userId)
        {
            return await _orderRepository.GetOrdersByUserIdAsync(userId);
        }

        public async Task<bool> UpdateOrderStatusAsync(
            int id,
            OrderStatus status)
        {
            return await _orderRepository.UpdateOrderStatusAsync(id, status);
        }

        public async Task<int> CreateOrderFromCartAsync(
            Order order,
            string userId)
        {
            return await _orderRepository.CreateOrderFromCartAsync(
                order,
                userId);
        }
    }
}