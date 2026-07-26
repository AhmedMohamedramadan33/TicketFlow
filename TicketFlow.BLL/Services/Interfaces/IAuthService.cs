using System;
using System.Collections.Generic;
using System.Text;
using TicketFlow.Common.Dtos.Auth;

namespace TicketFlow.BLL.Services.Interfaces
{
    public interface IAuthService
    {
        Task<ResultDto<AuthResponseDto>> RegisterAsync(RegisterDto dto);
        Task<ResultDto<AuthResponseDto>> LoginAsync(LoginDto dto);
    }
}
