using System;

namespace WebGoatCore.Domain

{
    public readonly record struct OrderId
    {
        public int Value { get; }

        public OrderId(int value)
        {
            if (value <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(value), "Order ID must be greater than zero.");
            }

            Value = value;
        }

        public override string ToString() => Value.ToString();
    }
}