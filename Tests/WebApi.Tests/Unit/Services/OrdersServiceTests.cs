using Entity.Models;
using Moq;
using Repository;
using Service;

namespace WebApi.Tests.Unit.Services;

[Trait("Category", "Unit")]
public class OrdersServiceTests
{
    private readonly Mock<IOrdersReposetory> repository = new(MockBehavior.Strict);
    private readonly OrdersService service;

    private readonly Order order = new()
    {
        Id = 10,
        OrderDate = new DateOnly(2026, 12, 16),
        OrderSum = 3050,
        UserId = 5,
        OrderItems = new List<OrderItem>
        {
            new() { ProductId = 1, Quantity = 1 },
            new() { ProductId = 3, Quantity = 1 }
        }
    };

    public OrdersServiceTests()
    {
        service = new OrdersService(repository.Object);
    }

    [Fact]
    public async Task GetOrderById_OrderExists_ReturnsOrderFromRepository()
    {
        repository.Setup(r => r.GetOrderById(10)).ReturnsAsync(order);

        var result = await service.GetOrderById(10);

        Assert.Same(order, result);
    }

    [Fact]
    public async Task GetOrderById_OrderDoesNotExist_ReturnsNull()
    {
        repository.Setup(r => r.GetOrderById(999)).ReturnsAsync((Order)null!);

        var result = await service.GetOrderById(999);

        Assert.Null(result);
    }

    [Fact]
    public async Task PostOrder_ValidOrder_ReturnsOrderSavedByRepository()
    {
        repository.Setup(r => r.PostOrder(order)).ReturnsAsync(order);

        var result = await service.PostOrder(order);

        Assert.Same(order, result);
    }

    [Fact]
    public async Task PostOrder_RepositoryThrows_ExceptionPropagates()
    {
        repository.Setup(r => r.PostOrder(It.IsAny<Order>()))
            .ThrowsAsync(new InvalidOperationException("Product does not exist"));

        await Assert.ThrowsAsync<InvalidOperationException>(() => service.PostOrder(order));
    }
}
