using Entity.Models;
using Repository;
using System;
using System.Collections.Generic;
using System.Text;

namespace Service
{
    public class OrdersService : IOrdersService
    {

        IOrdersReposetory ordersReposetory;
        public OrdersService(IOrdersReposetory ordersReposetory)
        {
            this.ordersReposetory = ordersReposetory;
        }

        public async Task<Order> PostOrder(Order order)
        {
            return await ordersReposetory.PostOrder(order);
        }

        public async Task<Order> GetOrderById(int id)
        {
            return await ordersReposetory.GetOrderById(id);
        }

        public async Task<bool> SumOfOrdersValidation(Order order)
        {
            var prices = await ordersReposetory.SumOfOrdersValidation(order);

            if (order.OrderItems.Any(oi => oi.ProductId == null || !prices.ContainsKey(oi.ProductId.Value)))
                return false;

            var realSum = order.OrderItems.Sum(oi => prices[oi.ProductId.Value] * (oi.Quantity ?? 0));

            return realSum == order.OrderSum;


        }
    }
}