using ZooWebApi.Models;

namespace ZooWebApi.Repositories.Interfaces
{
    public interface IWorkerRepository
    {
        Task<List<WorkersModel>> GetAllWorkers();
        Task<WorkersModel> GetWorkerById(int id);
        Task<WorkersModel> Create(WorkersModel worker);
        Task<WorkersModel> Update(WorkersModel worker, int id);
        Task<bool> Delete(int id);
    }
}
