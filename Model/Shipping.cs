using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ShippingService.Model
{
    public class Shipping
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("shipping_id")]
        public int ShippingId { get; private set; }

        [Column("order_id")]
        public int OrderId { get; private set; }

        [Column("customer_id")]
        public int CustomerId { get; private set; }

        [Required]
        [MaxLength(255)]
        [Column("shipping_address")]
        public string ShippingAddress { get; private set; }

        [Column("shipping_date")]
        public DateTime? ShippingDate { get; private set; }

        [Column("delivery_date")]
        public DateTime? DeliveryDate { get; private set; }

        [MaxLength(100)]
        [Column("carrier")]
        public string Carrier { get; private set; }

        [MaxLength(100)]
        [Column("tracking_number")]
        public string TrackingNumber { get; private set; }

        [Required]
        [Column("status")]
        [EnumDataType(typeof(ShippingStatus))]
        public ShippingStatus Status { get; private set; } = ShippingStatus.INITIATED;

        public Shipping()
        {
            // You can initialize default values if needed
        }

        private Shipping(Builder builder)
        {
            ShippingId = builder.ShippingId;
            OrderId = builder.OrderId;
            CustomerId = builder.CustomerId;
            ShippingAddress = builder.ShippingAddress;
            ShippingDate = builder.ShippingDate;
            DeliveryDate = builder.DeliveryDate;
            Carrier = builder.Carrier;
            TrackingNumber = builder.TrackingNumber;
            Status = builder.Status;
        }

        public class Builder
        {
            public int ShippingId { get; set; }
            public int OrderId { get; set; }
            public int CustomerId { get; set; }
            public string ShippingAddress { get; set; }
            public DateTime? ShippingDate { get; set; }
            public DateTime? DeliveryDate { get; set; }
            public string Carrier { get; set; }
            public string TrackingNumber { get; set; }
            public ShippingStatus Status { get; set; } = ShippingStatus.INITIATED;

            public Builder WithOrderId(int orderId)
            {
                OrderId = orderId;
                return this;
            }

            public Builder WithCustomerId(int customerId)
            {
                CustomerId = customerId;
                return this;
            }

            public Builder WithShippingAddress(string shippingAddress)
            {
                ShippingAddress = shippingAddress;
                return this;
            }

            public Builder WithShippingDate(DateTime? shippingDate)
            {
                ShippingDate = shippingDate;
                return this;
            }

            public Builder WithDeliveryDate(DateTime? deliveryDate)
            {
                DeliveryDate = deliveryDate;
                return this;
            }

            public Builder WithCarrier(string carrier)
            {
                Carrier = carrier;
                return this;
            }

            public Builder WithTrackingNumber()
            {
                TrackingNumber = GenerateRandomTrackingNumber();
                return this;
            }

            public Builder WithStatus(ShippingStatus status)
            {
                Status = status;
                return this;
            }

            public Shipping Build()
            {
                return new Shipping(this);
            }
            private string GenerateRandomTrackingNumber()
            {
                const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
                var random = new Random();
                return new string(Enumerable.Repeat(chars, 20)
                    .Select(s => s[random.Next(s.Length)]).ToArray());
            }
        }
    }

    public enum ShippingStatus
    {
        INITIATED,
        PENDING,
        SHIPPED,
        DELIVERED
    }
}

