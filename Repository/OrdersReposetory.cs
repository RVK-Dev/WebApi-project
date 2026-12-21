using Entity;
using Entity.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;

namespace Repository
{
    public class OrdersReposetory : IOrdersReposetory
    {
        StoreExContext db;
        public OrdersReposetory(StoreExContext StoreExContext)
        {
            db = StoreExContext;
        }
        public async Task<Order> PostOrder(Order order)
        {
            await db.Orders.AddAsync(order);
            await db.SaveChangesAsync();
            return order;
        }

        public async Task<Order> GetOrderById(int id)
        {
            return await db.Orders
                .Include(order => order.OrderItems)
                .FirstOrDefaultAsync(order => order.Id == id);
        }
        public async Task<Dictionary<int,int>> SumOfOrdersValidation(Order order)
        {
            var productIds = order.OrderItems.Select(oi => oi.ProductId).Distinct().ToList();
            var prices = await db.Products
                .Where(p => productIds.Contains(p.Id))
                .ToDictionaryAsync(p => p.Id, p => p.Price ?? 0);


            return prices;

        }

    }
}
