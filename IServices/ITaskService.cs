using SPMSAPI.Dto.Tasks;
using SPMSAPI.GenericResponce;

namespace SPMSAPI.IServices
{
    public interface ITaskService
    {
        Task<(int, string, ResTaskDto?)> Add(ReqTaskDto dto);
        Task<(int, string, ResTaskDto?)> Get(int id);
        Task<(int, string, PageResponce<ResTaskDto>)> GetAll(ReqTaskPaginationDto dto);
        Task<(int, string, ResTaskDto?)> Update(int id, ReqTaskDto dto);
        Task<(int, string, ResTaskDto?)> Delete(int id);
        Task<(int, string, ResTaskDto?)> Restore(int id);
    }
}
