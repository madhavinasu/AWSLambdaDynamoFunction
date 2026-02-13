using Amazon.DynamoDBv2;
using Amazon.DynamoDBv2.DataModel;
using Amazon.Lambda.APIGatewayEvents;
using Amazon.Lambda.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AWSLambdaDynamoFunction.Functions
{
    public class UpdateOrderFunction
    {
        private readonly DynamoDBContext _context;
        public UpdateOrderFunction()
        {
            var client = new AmazonDynamoDBClient();
            _context = new DynamoDBContext(client);

        }


        public async Task<APIGatewayProxyResponse> FunctionHandler(
        APIGatewayProxyRequest request,
        ILambdaContext context)
        {
            var orderId = request.PathParameters["orderId"];
            context.Logger.LogInformation($"Updating order: {orderId}");
            try
            {
                if (string.IsNullOrEmpty(orderId))
                {
                    return new APIGatewayProxyResponse
                    {
                        StatusCode = 400,
                        Body = "OrderId is required in the path parameters."
                    };
                }

                // Further implementation for updating the order would go here
                //Check if order exists, update fields, save back to DynamoDB, etc.
                var existingOrder = await _context.LoadAsync<AWSLambdaDynamoFunction.Models.Order>(orderId);
                if (existingOrder == null)
                {
                    return new APIGatewayProxyResponse
                    {
                        StatusCode = 404,
                        Body = $"Order with ID {orderId} not found."
                    };
                }

                //Parse update data
                var updateData = System.Text.Json.JsonSerializer.Deserialize<AWSLambdaDynamoFunction.Models.Order>(request.Body);
                if (updateData == null)
                {
                    return new APIGatewayProxyResponse
                    {
                        StatusCode = 400,
                        Body = "Invalid order data in request body."
                    };
                }

                existingOrder.CustomerName = updateData.CustomerName ?? existingOrder.CustomerName;
                existingOrder.TotalAmount = updateData.TotalAmount != 0 ? updateData.TotalAmount : existingOrder.TotalAmount;
                existingOrder.Status = updateData.Status ?? existingOrder.Status;

                await _context.SaveAsync(existingOrder);

                context.Logger.LogInformation($"Order {orderId} updated successfully.");

                return new APIGatewayProxyResponse
                {
                    StatusCode = 200,
                    Body = $"Order {orderId} updated successfully."
                };

            }
            catch (Exception ex)
            {
                context.Logger.LogError($"Error retrieving orderId from path parameters: {ex.Message}");
                return new APIGatewayProxyResponse
                {
                    StatusCode = 500,
                    Body = "Internal server error."
                };
            }
            
        }
    }
}
