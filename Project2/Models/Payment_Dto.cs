using System;

namespace Project2.Models
{
    public class Payment_Dto
    {
        public int PaymentId { get; set; }

        public int BookingId { get; set; }

        public string? PaymentMethod { get; set; }

        public string? PaymentGateway { get; set; }

        public string? TransactionId { get; set; }

        public decimal Amount { get; set; }

        public string? Currency { get; set; }

        public string? PaymentStatus { get; set; }

        public DateTime? PaidAt { get; set; }

        public DateTime CreatedAt { get; set; }
    }

    public class CreatePaymentRequest
    {
        public int BookingId { get; set; }

        public string? PaymentMethod { get; set; }

        public decimal Amount { get; set; }
    }

    public class CompletePaymentRequest
    {
        public int BookingId { get; set; }

        public string? TransactionId { get; set; }

        public string? PaymentGateway { get; set; }
    }

    public class PaymentReceiptModel
    {
        public int BookingId { get; set; }

        public string ServiceName { get; set; } = "";

        public string WorkerName { get; set; } = "";

        public string WorkerPhone { get; set; } = "";

        public string BookingDate { get; set; } = "";

        public string TimeSlot { get; set; } = "";

        public decimal Amount { get; set; }

        public string PaymentMethod { get; set; } = "";

        public string TransactionId { get; set; } = "";

        public string PaidAt { get; set; } = "";

        public string PaymentStatus { get; set; } = "";
    }

}