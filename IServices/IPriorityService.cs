using SPMSAPI.Dto.Priorities;
using SPMSAPI.GenericResponce;

namespace SPMSAPI.IServices
{
    public interface IPriorityService
    {
        Task<(int, string, ResPriorityDto?)> Add(ReqPriorityDto dto);
        Task<(int, string, ResPriorityDto?)> Get(int id);
        Task<(int, string, PageResponce<ResPriorityDto>)> GetAll(ReqPriorityPaginationDto dto);
        Task<(int, string, ResPriorityDto?)> Update(int id, ReqPriorityDto dto);
        Task<(int, string, ResPriorityDto?)> Delete(int id);
        Task<(int, string, ResPriorityDto?)> Restore(int id);
    }
}
