using System.Net;
using System.Net.Http.Json;
using System.Text;
using DTO;
using WebApi.Tests.Fixtures;

namespace WebApi.Tests.Integration.Api;

[Trait("Category", "Integration")]
public class OrdersApiTests : IClassFixture<CustomWebApplicationFactory>
{
    private const string OrdersUrl = "/api/Orders";

    private readonly HttpClient client;
    private readonly SeededData seeded;

    public OrdersApiTests(CustomWebApplicationFactory factory)
    {
        seeded = factory.ResetAndSeed();
        client = factory.CreateClient();
    }

    private OrderReqDTO NewOrderRequest() => new(
        new DateOnly(2026, 12, 16),
        3050,
        seeded.Sara.Id,
        new List<OrderItemDTO>
        {
            new(seeded.Laptop.Id, 1),
            new(seeded.Novel.Id, 1)
        });

    [Fact]
    public async Task Post_ValidOrder_Returns201WithLocationOfNewOrder()
    {
        var response = await client.PostAsJsonAsync(OrdersUrl, NewOrderRequest());

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var created = await response.Content.ReadFromJsonAsync<OrderResDTO>();
        Assert.EndsWith($"{OrdersUrl}/{created!.Id}", response.Headers.Location!.ToString());
    }

    [Fact]
    public async Task PostThenGet_ExistingOrder_ReturnsOrderWithItsItems()
    {
        var postResponse = await client.PostAsJsonAsync(OrdersUrl, NewOrderRequest());

        var order = await client.GetFromJsonAsync<OrderResDTO>(postResponse.Headers.Location);

        Assert.Equal(2, order!.OrderItems.Count);
    }

    [Fact]
    public async Task Get_OrderDoesNotExist_Returns404()
    {
        var response = await client.GetAsync($"{OrdersUrl}/99999");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Post_InvalidJson_Returns400()
    {
        var notJson = new StringContent("this is not json", Encoding.UTF8, "application/json");

        var response = await client.PostAsync(OrdersUrl, notJson);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Post_ProductDoesNotExist_Returns400()
    {
        var order = NewOrderRequest() with { OrderItems = [new OrderItemDTO(ProductId: 99999, Quantity: 1)] };

        var response = await client.PostAsJsonAsync(OrdersUrl, order);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }
}
