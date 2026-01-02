using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ShippingService.Model
{
    [Table("Notification")]
    public class Notification
	{	
        [Key]
        [Column("notification_id")]
        public int NotificationId { get; set; }

        [Required]
        [Column("customer_id")]
        public int CustomerId { get; set; }

        [Required]
        [StringLength(255)]
        [Column("message")]
        public string Message { get; set; }

        [Column("is_read")]
        public bool IsRead { get; set; } = false;

        [Column("created_at")]
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        [Required]
        [StringLength(100)]
        [EmailAddress]
        [Column("email")]
        public string Email { get; set; }

        public Notification()
        {
            // You can initialize default values if needed
        }

        private Notification(Builder builder)
        {
            NotificationId = builder.NotificationId;
            CustomerId = builder.CustomerId;
            Message = builder.Message;
            IsRead = builder.IsRead;
            CreatedAt = builder.CreatedAt;
            Email = builder.Email;
        }

        public class Builder
        {
            public int NotificationId { get; private set; }
            public int CustomerId { get; private set; }
            public string Message { get; private set; }
            public bool IsRead { get; private set; } = false;
            public DateTime CreatedAt { get; private set; } = DateTime.Now;
            public string Email { get; private set; }

            public Builder SetNotificationId(int notificationId)
            {
                NotificationId = notificationId;
                return this;
            }

            public Builder SetCustomerId(int customerId)
            {
                CustomerId = customerId;
                return this;
            }

            public Builder SetMessage(string message)
            {
                Message = message;
                return this;
            }

            public Builder SetIsRead(bool isRead)
            {
                IsRead = isRead;
                return this;
            }

            public Builder SetCreatedAt(DateTime createdAt)
            {
                CreatedAt = createdAt;
                return this;
            }

            public Builder SetEmail(string email)
            {
                Email = email;
                return this;
            }

            public Notification Build()
            {
                return new Notification(this);
            }
        }
    }
}

