using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;

namespace CsBases.Fundamentals
{
    public class Product : IProduct
    {
        public int Id { get; set; }
        [UpperCase]
        public string? Name { get; set; }
        [UpperCase]
        public string? Description { get; set; }
        public decimal Price { get; set; }
        public bool IsAvailable { get; set; }
        public DateTime CreatedAt { get; set; }
        public Guid UniqueCode { get; set; }

        public Product(string name, decimal price)
        {
            Name = name;
            Price = price;
            CreatedAt = DateTime.Now;
            UniqueCode = Guid.NewGuid();
        }

        public void ApplyDiscount(decimal percentage)
        {
            if (percentage < 0 || percentage > 100)
            {
                throw new ArgumentOutOfRangeException(nameof(percentage), "Percentage must be between 0 and 100.");
            }
            Price -= Price * (percentage / 100);
        }

        public virtual string GetDescription()
        {
            return $"Product: {Name}, Price: {Price:C}";
        }

    }

    public class ServiceProduct : Product
    {
        public int DurationInDays { get; set; }
        public ServiceProduct(string name, decimal price, int durationInDays)
            : base(name, price)
        {
            DurationInDays = durationInDays;
        }
        public override string GetDescription()
        {
            return base.GetDescription() + $", Duration: {DurationInDays} hours";
        }
    }
}
