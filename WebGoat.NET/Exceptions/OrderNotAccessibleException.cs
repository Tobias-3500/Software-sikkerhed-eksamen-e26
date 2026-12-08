using System;
using System.Runtime.Serialization;

namespace WebGoatCore.Exceptions
{
    public class OrderNotAccessibleException : AbstractWebGoatException
    {
        public int? OrderId { get; }
        public string? CustomerId { get; }

        public OrderNotAccessibleException()
        {
        }

        public OrderNotAccessibleException(string? message) : base(message)
        {
        }

        public OrderNotAccessibleException(int orderId, string customerId)
            : base($"Order {orderId} is not accessible for customer '{customerId}'.")
        {
            OrderId = orderId;
            CustomerId = customerId;
        }

        public OrderNotAccessibleException(SerializationInfo info, StreamingContext context) : base(info, context)
        {
        }

        public OrderNotAccessibleException(string? message, Exception? innerException) : base(message, innerException)
        {
        }
    }
}