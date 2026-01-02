using System;
using ShippingService.Data;
using ShippingService.Model;
using Microsoft.EntityFrameworkCore;

namespace ShippingService.Services
{
    public class ShippingServiceCore    {
        private readonly ShippingContext _context;
        private readonly CustomerContext _customerContext;

        public ShippingServiceCore(ShippingContext context, CustomerContext customerContext)
        {
            _context = context;
            _customerContext = customerContext;
        }

        async public void ShipOrder(Order order)
        {
            Customers customer = await _customerContext.Customers.FindAsync(order.CustomerId);

            Shipping shipping = new Shipping.Builder()
                .WithOrderId(order.OrderId)
                .WithCustomerId(customer.CustomerId)
                .WithShippingAddress(customer.Address)
                .WithShippingDate(DateTime.Now)
                .WithDeliveryDate(DateTime.Now.AddDays(4))
                .WithCarrier("UPS")
                .WithTrackingNumber()
                .WithStatus(ShippingStatus.INITIATED)
                .Build();

            _context.Shippings.Add(shipping);

            await _context.SaveChangesAsync();

            Console.WriteLine("Order Shipping Initiated for order: " + order.OrderId + " on address: " + customer.Address);
        }

    }
}

