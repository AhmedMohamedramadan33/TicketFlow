using System;
using System.Collections.Generic;
using System.Text;
using TicketFlow.Common.Dtos.BookingDto;
using TicketFlow.Common.ResultDto;

namespace TicketFlow.BLL.Services.Interfaces
{
    public interface IBookingService
    {
        Task<ResultDto<BookingGetDto>> CreateAsync(
               CreateBookingDto dto,
               string userId,
               CancellationToken cancellationToken = default);
        Task<ResultDto> CancelAsync(
   int bookingId,
   string userId,
   CancellationToken cancellationToken = default);
        Task<ResultDto> ExpireAsync(
    int bookingId,
    CancellationToken cancellationToken = default);
    
    Task<ResultDto<BookingGetDto>> GetByIdAsync(
    int bookingId,
    string userId,
    CancellationToken cancellationToken = default);
        Task<ResultDto<List<BookingGetDto>>> GetMyBookingsAsync(
        string userId,
        CancellationToken cancellationToken = default);
    }
}
   