using Amazon.DynamoDBv2.DataModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AWSLambdaDynamoFunction.Models
{
    [DynamoDBTable("Orders")]
    public class Order
    {
        [DynamoDBHashKey]
        public string OrderId { get; set; } = string.Empty;

        [DynamoDBProperty]
        public string CustomerName { get; set; } = string.Empty;

        [DynamoDBProperty]
        public decimal TotalAmount { get; set; }

        [DynamoDBProperty]
        public string Status { get; set; } = "Pending";

        [DynamoDBProperty]
        public DateTime OrderDate { get; set; }
    }
}
