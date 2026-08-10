using System;
using System.Collections.Generic;
using System.Text;
using TicketFlow.Common.Dtos.EventDto;
using TicketFlow.Common.ResultDto;

namespace TicketFlow.BLL.Services.Interfaces
{
    public interface IEventService
    {
        Task<ResultDto<EventGetDto>> GetByIdAsync(
            int id,
            CancellationToken cancellationToken = default);

        Task<ResultDto<List<EventGetDto>>> GetAllAsync(
            CancellationToken cancellationToken = default);

        Task<ResultDto<EventGetDto>> AddAsync(
            EventAddDto dto,
            CancellationToken cancellationToken = default);

        Task<ResultDto<EventGetDto>> UpdateAsync(
            int id,
            EventUpdateDto dto,
            CancellationToken cancellationToken = default);

        Task<ResultDto> ChangeStatusAsync(
            int id,
            EventStatusDto dto,
            CancellationToken cancellationToken = default);

        Task<ResultDto> DeleteAsync(
            int id,
            CancellationToken cancellationToken = default);
    }
}
