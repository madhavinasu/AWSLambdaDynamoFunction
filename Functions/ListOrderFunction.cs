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
    public class ListOrderFunction
    {
        private readonly DynamoDBContext _context;

        public ListOrderFunction()
        {
            var client = new AmazonDynamoDBClient();
            _context = new DynamoDBContext(client);
        }

        public async Task<APIGatewayProxyResponse> FunctionHandler(
            APIGatewayProxyRequest request,
            ILambdaContext context)
        {
            context.Logger.LogInformation("Listing all orders");

            try
            {
                var conditions = new List<ScanCondition>();
                var search = _context.ScanAsync<Order>(conditions);
                var orders = await search.GetRemainingAsync();

                return new APIGatewayProxyResponse
                {
                    StatusCode = 200,
                    Headers = new Dictionary<string, string>
                {
                    { "Content-Type", "application/json" }
                },
                    Body = JsonSerializer.Serialize(new
                    {
                        count = orders.Count,
                        orders = orders
                    })
                };
            }
            catch (Exception ex)
            {
                context.Logger.LogError($"Error listing orders: {ex.Message}");
                return new APIGatewayProxyResponse
                {
                    StatusCode = 500,
                    Body = JsonSerializer.Serialize(new { message = "Internal server error" })
                };
            }
        }
    }
}
