using AutoMapper;
using DTO;
using Entity.Models;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Service;
using WebApi.Controllers;
using WebApi.Tests.Fixtures;

namespace WebApi.Tests.Unit.Controllers;

[Trait("Category", "Unit")]
public class OrdersControllerTests : IClassFixture<MapperFixture>
{
    private readonly Mock<IOrdersService> ordersService = new();
    private readonly OrdersController controller;

    private readonly OrderReqDTO newOrderRequest = new(
        new DateOnly(2026, 12, 16),
        3050,
        5,
        new List<OrderItemDTO> { new(ProductId: 1, Quantity: 1), new(ProductId: 3, Quantity: 1) });

    public OrdersControllerTests(MapperFixture mapperFixture)
    {
        IMapper mapper = mapperFixture.Mapper;
        controller = new OrdersController(ordersService.Object, mapper);
    }

    private static Order CreateExistingOrder(int id) => new()
    {
        Id = id,
        OrderDate = new DateOnly(2026, 12, 16),
        OrderSum = 3050,
        UserId = 5,
        OrderItems = new List<OrderItem>
        {
            new() { ProductId = 1, Quantity = 1 },
            new() { ProductId = 3, Quantity = 1 }
        }
    };

    [Fact]
    public async Task Get_OrderExists_ReturnsOrderDtoWithItems()
    {
        ordersService.Setup(s => s.GetOrderById(10)).ReturnsAsync(CreateExistingOrder(10));

        var result = await controller.Get(10);

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        var dto = Assert.IsType<OrderResDTO>(ok.Value);
        Assert.Equal(10, dto.Id);
        Assert.Equal(2, dto.OrderItems.Count);
    }

    [Fact]
    public async Task Get_OrderDoesNotExist_ReturnsNotFound()
    {
        ordersService.Setup(s => s.GetOrderById(999)).ReturnsAsync((Order)null!);

        var result = await controller.Get(999);

        Assert.IsType<NotFoundResult>(result.Result);
    }

    [Fact]
    public async Task Post_ValidOrder_ReturnsCreatedAtGetWithNewId()
    {
        ordersService.Setup(s => s.PostOrder(It.IsAny<Order>()))
            .Callback<Order>(order => order.Id = 42)
            .ReturnsAsync((Order order) => order);

        var result = await controller.Post(newOrderRequest);

        var created = Assert.IsType<CreatedAtActionResult>(result.Result);
        Assert.Equal(nameof(OrdersController.Get), created.ActionName);
        Assert.Equal(42, created.RouteValues!["id"]);
    }

    [Fact]
    public async Task Post_ValidOrder_PassesMappedItemsToService()
    {
        await controller.Post(newOrderRequest);

        ordersService.Verify(s => s.PostOrder(It.Is<Order>(o =>
                o.UserId == 5 &&
                o.OrderSum == 3050 &&
                o.OrderItems.Count == 2)),
            Times.Once);
    }

    [Fact]
    public async Task Post_ServiceThrows_ExceptionPropagates()
    {
        ordersService.Setup(s => s.PostOrder(It.IsAny<Order>()))
            .ThrowsAsync(new InvalidOperationException("Database is down"));

        await Assert.ThrowsAsync<InvalidOperationException>(() => controller.Post(newOrderRequest));
    }
}
