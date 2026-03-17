using System;

namespace Domain.DTOS.BookingDTOs;

public class BookingStatistics
{
    public int TotalBookings { get; set; }
    public decimal TotalAmount { get; set; }
    public int TotalCompanies { get; set; }
}
