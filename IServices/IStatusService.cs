using SPMSAPI.Dto.Statuses;
using SPMSAPI.GenericResponce;

namespace SPMSAPI.IServices
{
    public interface IStatusService
    {
        Task<(int, string, ResStatusDto?)> Add(ReqStatusDto dto);
        Task<(int, string, ResStatusDto?)> Get(int id);
        Task<(int, string, PageResponce<ResStatusDto>)> GetAll(ReqStatusPaginationDto dto);
        Task<(int, string, ResStatusDto?)> Update(int id, ReqStatusDto dto);
        Task<(int, string, ResStatusDto?)> Delete(int id);
        Task<(int, string, ResStatusDto?)> Restore(int id);
    }
}
