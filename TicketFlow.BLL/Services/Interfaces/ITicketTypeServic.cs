using System;
using System.Collections.Generic;
using System.Text;
using TicketFlow.Common.Dtos.TicketTypeDto;
using TicketFlow.Common.ResultDto;

namespace TicketFlow.BLL.Services.Interfaces
{
    public interface ITicketTypeService
    {
        Task<ResultDto<List<TicketTypeGetDto>>> GetByEventIdAsync(
    int eventId,
    CancellationToken cancellationToken = default);

        Task<ResultDto<TicketTypeGetDto>> GetByIdAsync(
            int id,
            CancellationToken cancellationToken = default);

        Task<ResultDto<TicketTypeGetDto>> AddAsync(
            TicketTypeAddDto dto,
            CancellationToken cancellationToken = default);

        Task<ResultDto<TicketTypeGetDto>> UpdateAsync(
            int id,
            TicketTypeUpdateDto dto,
            CancellationToken cancellationToken = default);

        Task<ResultDto> DeleteAsync(
            int id,
            CancellationToken cancellationToken = default);
}
}
