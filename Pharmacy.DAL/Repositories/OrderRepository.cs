
using System.Data;
using Microsoft.EntityFrameworkCore;
using Pharmacy.BLL.Entities;
using Pharmacy.BLL.Enums;
using Pharmacy.BLL.Interfaces;
using Pharmacy.BLL.DTOs;
using Pharmacy.DAL.Context;

namespace Pharmacy.DAL.Repositories
{
    public class OrderRepository : IOrderRepository
    {
        private readonly PharmacyDbContext _context;

        public OrderRepository(PharmacyDbContext context)
        {
            _context = context;
        }

        public async Task<int> GetTotalOrdersAsync()
        {
            return await _context.Orders.CountAsync();
        }

        public async Task<decimal> GetTotalSalesAsync()
        {
            return await _context.Orders
                .Where(o => o.PaymentStatus == PaymentStatus.Paid)
                .SumAsync(o => (decimal?)o.TotalAmount) ?? 0m;
        }

        public async Task<decimal> GetSalesByPeriodAsync(
            DateTime startDate,
            DateTime endDate)
        {
            return await _context.Orders
                .Where(o =>
                    o.PaymentStatus == PaymentStatus.Paid &&
                    o.CreatedAt >= startDate &&
                    o.CreatedAt < endDate)
                .SumAsync(o => (decimal?)o.TotalAmount) ?? 0m;
        }

        public async Task<List<BranchSalesDto>> GetBranchSalesByPeriodAsync(
            DateTime startDate,
            DateTime endDate)
        {
            return await _context.Orders
                .Where(o =>
                    o.PaymentStatus == PaymentStatus.Paid &&
                    o.CreatedAt >= startDate &&
                    o.CreatedAt < endDate)
                .GroupBy(o => new
                {
                    o.BranchId,
                    BranchName = o.Branch.Name
                })
                .Select(g => new BranchSalesDto
                {
                    BranchId = g.Key.BranchId,
                    BranchName = g.Key.BranchName,
                    TotalSales = g.Sum(o => o.TotalAmount)
                })
                .OrderByDescending(b => b.TotalSales)
                .ToListAsync();
        }

        public async Task<List<Order>> GetRecentOrdersAsync(int count)
        {
            return await _context.Orders
                .AsNoTracking()
                .Include(o => o.User)
                .Include(o => o.Branch)
                .OrderByDescending(o => o.CreatedAt)
                .Take(count)
                .ToListAsync();
        }

        public async Task<List<Order>> GetAllOrdersAsync()
        {
            return await _context.Orders
                .AsNoTracking()
                .Include(o => o.User)
                .Include(o => o.Branch)
                .OrderByDescending(o => o.CreatedAt)
                .ToListAsync();
        }

        public async Task<Order?> GetOrderByIdAsync(int id)
        {
            return await _context.Orders
                .AsNoTracking()
                .Include(o => o.User)
                .Include(o => o.Branch)
                .Include(o => o.Address)
                .Include(o => o.OrderItems)
                    .ThenInclude(item => item.Medicine)
                .Include(o => o.OrderItems)
                    .ThenInclude(item => item.OrderItemBatches)
                        .ThenInclude(itemBatch => itemBatch.MedicineBatch)
                .FirstOrDefaultAsync(o => o.Id == id);
        }

        public async Task<List<Order>> GetOrdersByUserIdAsync(string userId)
        {
            return await _context.Orders
                .AsNoTracking()
                .Where(o => o.UserId == userId)
                .Include(o => o.Branch)
                .Include(o => o.OrderItems)
                .OrderByDescending(o => o.CreatedAt)
                .ToListAsync();
        }

        public async Task<int> CreateOrderFromCartAsync(Order order, string userId)
        {
            await using var transaction =
                await _context.Database.BeginTransactionAsync(
                    IsolationLevel.Serializable);

            try
            {
                var cart = await _context.Carts
                    .Include(c => c.CartItems)
                        .ThenInclude(ci => ci.Medicine)
                    .FirstOrDefaultAsync(c => c.UserId == userId);

                if (cart == null || !cart.CartItems.Any())
                    throw new InvalidOperationException("Your cart is empty.");

                var branch = await _context.Branches
                    .FirstOrDefaultAsync(b =>
                        b.Id == order.BranchId &&
                        b.IsActive &&
                        b.DeliveryAvailable);

                if (branch == null)
                    throw new InvalidOperationException(
                        "The selected branch is unavailable.");

                order.UserId = userId;
                order.Branch = branch;
                order.DeliveryFee = branch.DeliveryFee;
                order.CreatedAt = DateTime.UtcNow;
                order.Status = OrderStatus.Pending;
                order.PaymentStatus = PaymentStatus.Pending;
                order.PaymentMethod = PaymentMethod.CashOnDelivery;

                decimal subtotal = 0;

                foreach (var cartItem in cart.CartItems)
                {
                    var medicine = cartItem.Medicine;

                    if (medicine == null || !medicine.IsActive)
                        throw new InvalidOperationException(
                            "One of the medicines in your cart is unavailable.");

                    var remainingQuantity = cartItem.Quantity;

                    if (remainingQuantity <= 0)
                        throw new InvalidOperationException(
                            "Invalid medicine quantity.");

                    var allMedicineBatches = await _context.MedicineBatches
                        .AsNoTracking()
                        .Where(b =>
                            b.BranchInventory.MedicineId == medicine.Id)
                        .Select(b => new
                        {
                            BranchId = b.BranchInventory.BranchId,
                            MedicineId = b.BranchInventory.MedicineId,
                            b.BatchNumber,
                            b.ExpiryDate,
                            b.Quantity,
                            b.ReservedQuantity
                        })
                        .ToListAsync();

                    var batches = await _context.MedicineBatches
                        .Include(b => b.BranchInventory)
                        .Where(b =>
                            b.BranchInventory.BranchId == order.BranchId &&
                            b.BranchInventory.MedicineId == medicine.Id &&
                            b.ExpiryDate.Date > DateTime.UtcNow.Date &&
                            b.Quantity > b.ReservedQuantity)
                        .OrderBy(b => b.ExpiryDate)
                        .ToListAsync();

                    var availableQuantity = batches.Sum(
                        b => b.Quantity - b.ReservedQuantity);

                    if (availableQuantity < remainingQuantity)
                    {
                        var details = string.Join(
                            " | ",
                            allMedicineBatches.Select(b =>
                                $"Branch: {b.BranchId}, " +
                                $"Medicine: {b.MedicineId}, " +
                                $"Batch: {b.BatchNumber}, " +
                                $"Expiry: {b.ExpiryDate:yyyy-MM-dd}, " +
                                $"Quantity: {b.Quantity}, " +
                                $"Reserved: {b.ReservedQuantity}, " +
                                $"Available: {b.Quantity - b.ReservedQuantity}"));

                        throw new InvalidOperationException(
                            $"Stock diagnostic - " +
                            $"Selected Branch: {order.BranchId}, " +
                            $"Medicine: {medicine.Id} ({medicine.Name}), " +
                            $"Requested: {remainingQuantity}, " +
                            $"Found Available: {availableQuantity}. " +
                            $"All batches: {details}");
                    }

                    var orderItem = new OrderItem
                    {
                        MedicineId = medicine.Id,
                        MedicineName = medicine.Name,
                        Quantity = cartItem.Quantity,
                        UnitPrice = medicine.Price
                    };

                    foreach (var batch in batches)
                    {
                        if (remainingQuantity == 0)
                            break;

                        var available =
                            batch.Quantity - batch.ReservedQuantity;

                        var reserved = Math.Min(
                            available,
                            remainingQuantity);

                        batch.ReservedQuantity += reserved;

                        orderItem.OrderItemBatches.Add(
                            new OrderItemBatch
                            {
                                MedicineBatch = batch,
                                Quantity = reserved
                            });

                        remainingQuantity -= reserved;
                    }

                    subtotal += medicine.Price * cartItem.Quantity;

                    order.OrderItems.Add(orderItem);
                }

                order.SubTotal = subtotal;
                order.TotalAmount = subtotal + order.DeliveryFee;

                _context.Orders.Add(order);

                await _context.SaveChangesAsync();

                _context.CartItems.RemoveRange(cart.CartItems);

                await _context.SaveChangesAsync();

                await transaction.CommitAsync();

                return order.Id;
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task<bool> UpdateOrderStatusAsync(
            int id,
            OrderStatus status)
        {
            var order = await _context.Orders
                .Include(o => o.OrderItems)
                    .ThenInclude(i => i.OrderItemBatches)
                        .ThenInclude(b => b.MedicineBatch)
                .FirstOrDefaultAsync(o => o.Id == id);

            if (order == null)
                return false;

            if (order.Status == OrderStatus.Cancelled)
                return false;

            if (order.Status == OrderStatus.Delivered)
            {
                if (status != OrderStatus.Delivered)
                    return false;

                if (order.PaymentStatus != PaymentStatus.Paid)
                {
                    order.PaymentStatus = PaymentStatus.Paid;
                    await _context.SaveChangesAsync();
                }

                return true;
            }

            if (order.Status == status)
                return true;

            if (status == OrderStatus.Cancelled)
            {
                foreach (var item in order.OrderItems)
                {
                    foreach (var allocation in item.OrderItemBatches)
                    {
                        allocation.MedicineBatch.ReservedQuantity -=
                            allocation.Quantity;

                        if (allocation.MedicineBatch.ReservedQuantity < 0)
                            allocation.MedicineBatch.ReservedQuantity = 0;
                    }
                }
            }

            if (status == OrderStatus.Delivered)
            {
                foreach (var item in order.OrderItems)
                {
                    foreach (var allocation in item.OrderItemBatches)
                    {
                        var batch = allocation.MedicineBatch;

                        if (batch.Quantity < allocation.Quantity ||
                            batch.ReservedQuantity < allocation.Quantity)
                        {
                            throw new InvalidOperationException(
                                "The reserved stock is no longer available.");
                        }

                        batch.Quantity -= allocation.Quantity;
                        batch.ReservedQuantity -= allocation.Quantity;
                    }
                }

                order.PaymentStatus = PaymentStatus.Paid;
            }

            order.Status = status;

            await _context.SaveChangesAsync();

            return true;
        }
    }
}
