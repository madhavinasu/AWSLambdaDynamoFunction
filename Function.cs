using Amazon.Lambda.Core;
using Amazon.Lambda.DynamoDBEvents;
using AWSLambdaDynamoFunction.Models;
using System.Threading.Tasks;
using static Amazon.Lambda.DynamoDBEvents.DynamoDBEvent;

// Assembly attribute to enable the Lambda function's JSON input to be converted into a .NET class.
[assembly: LambdaSerializer(typeof(Amazon.Lambda.Serialization.SystemTextJson.DefaultLambdaJsonSerializer))]

namespace AWSLambdaDynamoFunction;

public class Function
{
    /// <summary>
    /// This function is triggered automatically when items in DynamoDB change
    /// </summary>
    /// <param name="dynamoEvent"></param>
    /// <param name="context"></param>
    public async Task FunctionHandler(DynamoDBEvent dynamoEvent, ILambdaContext context)
    {
        context.Logger.LogInformation($"Beginning to process {dynamoEvent.Records.Count} records...");

        foreach (var record in dynamoEvent.Records)
        {
            context.Logger.LogInformation($"Event ID: {record.EventID}");
            context.Logger.LogInformation($"Event Name: {record.EventName}");
            
            // TODO: Add business logic processing the record.Dynamodb object.
            switch(record.EventName)
            {
                case "INSERT":
                    context.Logger.LogInformation("Processing INSERT event.");
                    // Add insert handling logic here
                    await HandleNewOrder(record, context);
                    break;
                case "MODIFY":
                    context.Logger.LogInformation("Processing MODIFY event.");
                    // Add modify handling logic here
                    await HandleOrderUpdate(record,context);
                    break;
                case "REMOVE":
                    context.Logger.LogInformation("Processing REMOVE event.");
                    // Add remove handling logic here
                    await HandleOrderDelete(record, context);
                    break;
                default:
                    context.Logger.LogWarning($"Unknown event type: {record.EventName}");
                    break;
            }
        }

        context.Logger.LogInformation("Stream processing complete.");
    }


   private async Task HandleNewOrder(DynamoDBEvent.DynamodbStreamRecord record, ILambdaContext context)
    {
        var order = ParseOrder(record.Dynamodb.NewImage);

        context.Logger.LogInformation($"NEW ORDER CREATED!");
        context.Logger.LogInformation($"   Order ID: {order.OrderId}");
        context.Logger.LogInformation($"   Customer: {order.CustomerName}");
        context.Logger.LogInformation($"   Amount: ${order.TotalAmount}");

        await Task.CompletedTask;
    }

    private async Task HandleOrderUpdate(DynamoDBEvent.DynamodbStreamRecord record, ILambdaContext context)
    {
        var oldOrder = ParseOrder(record.Dynamodb.OldImage);
        var newOrder = ParseOrder(record.Dynamodb.NewImage);

        context.Logger.LogInformation($"ORDER UPDATED!");
        context.Logger.LogInformation($"   Order ID: {newOrder.OrderId}");

        if (oldOrder.Status != newOrder.Status)
        {
            context.Logger.LogInformation($"   Status changed: {oldOrder.Status} → {newOrder.Status}");

            if (newOrder.Status == "Shipped")
            {
                context.Logger.LogInformation($"Order shipped! Notify customer.");
            }
        }

        await Task.CompletedTask;
    }

    private async Task HandleOrderDelete(DynamoDBEvent.DynamodbStreamRecord record, ILambdaContext context)
    {
        var order = ParseOrder(record.Dynamodb.OldImage);

        context.Logger.LogInformation($"ORDER DELETED!");
        context.Logger.LogInformation($"   Order ID: {order.OrderId}");

        await Task.CompletedTask;
    }

    private Order ParseOrder(Dictionary<string, AttributeValue> image)
    {
        return new Order
        {
            OrderId = GetString(image, "OrderId"),
            CustomerName = GetString(image, "CustomerName"),
            TotalAmount = GetDecimal(image, "TotalAmount"),
            Status = GetString(image, "Status"),
            OrderDate = GetDateTime(image, "OrderDate")
        };
    }

    private string GetString(Dictionary<string, AttributeValue> image, string key)
    {
        return image.ContainsKey(key) ? image[key].S : string.Empty;
    }

    private decimal GetDecimal(Dictionary<string, AttributeValue> image, string key)
    {
        if (image.ContainsKey(key) && decimal.TryParse(image[key].N, out var value))
            return value;
        return 0;
    }

    private DateTime GetDateTime(Dictionary<string, AttributeValue> image, string key)
    {
        if (image.ContainsKey(key) && DateTime.TryParse(image[key].S, out var value))
            return value;
        return DateTime.MinValue;
    }



}