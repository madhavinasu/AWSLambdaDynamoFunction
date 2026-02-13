using Amazon.DynamoDBv2;
using Amazon.DynamoDBv2.DataModel;
using Amazon.Lambda.APIGatewayEvents;
using Amazon.Lambda.Core;
using AWSLambdaDynamoFunction.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
namespace AWSLambdaDynamoFunction.Functions
{
    public class CreateOrderFunction
    {
        private readonly DynamoDBContext _context;
        public CreateOrderFunction()
        {
            var client = new AmazonDynamoDBClient();
            _context = new DynamoDBContext(client);
        }
        public async Task<APIGatewayProxyResponse> FunctionHandler(
    APIGatewayProxyRequest request,
    ILambdaContext context)
        {
            context.Logger.LogInformation("Creating new order");

            try
            {
                var order = JsonSerializer.Deserialize<Order>(request.Body);

                if (order == null)
                {
                    return new APIGatewayProxyResponse
                    {
                        StatusCode = 400,
                        Body = JsonSerializer.Serialize(new { message = "Invalid order data" })
                    };
                }

                if (string.IsNullOrEmpty(order.OrderId))
                {
                    order.OrderId = $"ORD-{Guid.NewGuid().ToString().Substring(0, 8).ToUpper()}";
                }

                order.OrderDate = DateTime.UtcNow;

                await _context.SaveAsync(order);

                context.Logger.LogInformation($"Order created: {order.OrderId}");

                return new APIGatewayProxyResponse
                {
                    StatusCode = 201,
                    Headers = new Dictionary<string, string>
                {
                    { "Content-Type", "application/json" }
                },
                    Body = JsonSerializer.Serialize(new
                    {
                        message = "Order created successfully",
                        order = order
                    })
                };
            }
            catch (Exception ex)
            {
                context.Logger.LogError($"Error creating order: {ex.Message}");
                return new APIGatewayProxyResponse
                {
                    StatusCode = 500,
                    Body = JsonSerializer.Serialize(new { message = "Internal server error" })
                };
            }
        }
    }
}

