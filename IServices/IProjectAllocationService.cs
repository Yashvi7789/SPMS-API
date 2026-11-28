using SPMSAPI.Dto.ProjectAllocations;
using SPMSAPI.GenericResponce;

namespace SPMSAPI.IServices
{
    public interface IProjectAllocationService
    {
        Task<(int, string, ResProjectAllocationDto?)> Add(ReqProjectAllocationDto dto);
        Task<(int, string, ResProjectAllocationDto?)> Get(int id);
        Task<(int, string, PageResponce<ResProjectAllocationDto>)> GetAll(
            ReqProjectAllocationPaginationDto dto
        );
        Task<(int, string, ResProjectAllocationDto?)> Update(int id, ReqProjectAllocationDto dto);
        Task<(int, string, ResProjectAllocationDto?)> Delete(int id);
        Task<(int, string, ResProjectAllocationDto?)> Restore(int id);
    }
}
