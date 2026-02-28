using System;
using System.ComponentModel.DataAnnotations;

namespace B2BReturns.Models
{
    public class ReturnInitiation
    {
        [Required]
        public string OrderId { get; set; }

        [Required]
        public string Reason { get; set; }
    }

    public enum ReturnStatus
    {
        Initiated,
        InProgress,
        Completed,
        Rejected
    }

    public class ReturnResponse
    {
        public ReturnStatus Status { get; set; }
        public string Message { get; set; }
    }
}