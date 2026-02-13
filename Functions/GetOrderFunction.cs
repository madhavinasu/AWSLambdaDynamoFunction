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
    public class GetOrderFunction
    {
        private readonly DynamoDBContext _context;

        public GetOrderFunction()
        {
            var client = new AmazonDynamoDBClient();
            _context = new DynamoDBContext(client);
        }

        public async Task<APIGatewayProxyResponse> FunctionHandler(APIGatewayProxyRequest request, ILambdaContext context)
        {
            var orderId = request.PathParameters?["orderId"];
            context.Logger.LogInformation($"Getting order: {orderId}");

            try
            {
                if (string.IsNullOrEmpty(orderId))
                {
                    return new APIGatewayProxyResponse
                    {
                        StatusCode = 400,
                        Body = JsonSerializer.Serialize(new { message = "OrderId is required" })
                    };
                }

                var order = await _context.LoadAsync<Order>(orderId);
                if (order == null)
                {
                    return new APIGatewayProxyResponse
                    {
                        StatusCode = 404,
                        Body = JsonSerializer.Serialize(new { message = "Order not found" })
                    };
                }

                return new APIGatewayProxyResponse
                {
                    StatusCode = 200,
                    Headers = new Dictionary<string, string>
                {
                    { "Content-Type", "application/json" }
                },
                    Body = JsonSerializer.Serialize(new
                    {
                        order = order
                    })
                };
            }
            catch (Exception ex)
            {
                context.Logger.LogError($"Error getting order: {ex.Message}");
                return new APIGatewayProxyResponse
                {
                    StatusCode = 500,
                    Body = JsonSerializer.Serialize(new { message = "Internal server error" })
                };
            }
        }
    }
}
