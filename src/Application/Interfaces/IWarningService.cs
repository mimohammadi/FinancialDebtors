using Application.Dtos.Warnings;

namespace Application.Interfaces
{
    public interface IWarningService
    {
        Task AddWarning(CreateWarningDto warning);
        Task UpdateWarning(UpdateWarningDto warning);
        Task DeleteWarning(long Id);
        Task<List<WarningDto>> WarningsList(GetWarningsDto dto);
        Task<WarningDto> GetById(long id);
    }
}
