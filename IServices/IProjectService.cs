using SPMSAPI.Dto.Projects;
using SPMSAPI.GenericResponce;

namespace SPMSAPI.IServices
{
    public interface IProjectService
    {
        Task<(int, string, ResProjectDto?)> Add(ReqProjectDto dto);
        Task<(int, string, ResProjectDto?)> Get(int id);
        Task<(int, string, PageResponce<ResProjectDto>)> GetAll(ReqProjectPaginationDto dto);
        Task<(int, string, ResProjectDto?)> Update(int id, ReqProjectDto dto);
        Task<(int, string, ResProjectDto?)> Delete(int id);
        Task<(int, string, ResProjectDto?)> Restore(int id);
    }
}
