# Complete Order System

This project implements a simple Orders REST API backed by DynamoDB and a DynamoDB stream processor. It is deployed with AWS SAM using `template.yaml`.

## Prerequisites

- .NET 8 SDK
- AWS CLI configured with credentials and region
- AWS SAM CLI (for build and deploy)
- (Optional) Visual Studio 2022 with AWS Toolkit for .NET for local testing

## Project structure

- `Functions/` — per-route Lambda function handlers (Create, Get, List, Update, Delete)
- `Function.cs` — DynamoDB stream processor (OrderNotifier)
- `Models/Order.cs` — Order model used across handlers
- `template.yaml` — AWS SAM template defining DynamoDB table, API, and Lambda functions

## API Usage

The API exposes the following routes. Each route is mapped to its own Lambda function in `template.yaml`.

- `POST /orders` — Create a new order
  - Handler: `CreateOrderFunction` (`AWSLambdaDynamoFunction::AWSLambdaDynamoFunction.Functions.CreateOrderFunction::FunctionHandler`)
  - Body (JSON): `{ "CustomerName": "Alice", "TotalAmount": 12.50, "Status": "Pending" }`

- `GET /orders` — List orders
  - Handler: `ListOrdersFunction` (`AWSLambdaDynamoFunction::AWSLambdaDynamoFunction.Functions.ListOrdersFunction::FunctionHandler`)

- `GET /orders/{orderId}` — Get an order by id
  - Handler: `GetOrderFunction` (`AWSLambdaDynamoFunction::AWSLambdaDynamoFunction.Functions.GetOrderFunction::FunctionHandler`)

- `PUT /orders/{orderId}` — Update an existing order
  - Handler: `UpdateOrderFunction` (`AWSLambdaDynamoFunction::AWSLambdaDynamoFunction.Functions.UpdateOrderFunction::FunctionHandler`)
  - Body (JSON): partial or full order object; path param `orderId` will be used when provided.

- `DELETE /orders/{orderId}` — Delete an order
  - Handler: `DeleteOrderFunction` (`AWSLambdaDynamoFunction::AWSLambdaDynamoFunction.Functions.DeleteOrderFunction::FunctionHandler`)

## DynamoDB Stream Processing

- Table: `Orders` (logical resource `OrdersTable` in `template.yaml`). The table is created with stream enabled (NEW_AND_OLD_IMAGES).
- Stream processor: `OrderNotifierFunction` uses the existing `Function::FunctionHandler` in `Function.cs` to react to inserts, updates and removes.


