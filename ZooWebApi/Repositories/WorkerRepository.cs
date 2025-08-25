using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.EntityFrameworkCore;
using ZooWebApi.Data;
using ZooWebApi.Models;
using ZooWebApi.Repositories.Interfaces;

namespace ZooWebApi.Repositories
{
    public class WorkerRepository : IWorkerRepository
    {
        private readonly AppDbContext _db;

        public WorkerRepository(AppDbContext appDbContext)
        {
            _db = appDbContext;
        }

        public async Task<WorkersModel> Create(WorkersModel worker)
        {
            if (worker == null)
            {
                throw new Exception("Não foi possível criar esse funcionário");
            }

            _db.WorkersModel.Add(worker);
            _db.SaveChanges();

            return worker;
        }

        public async Task<List<WorkersModel>> GetAllWorkers()
        {
            List<WorkersModel> workersModels = await _db.WorkersModel.ToListAsync();

            if (workersModels.Count == 0)
            {
                throw new Exception("Esta tabela não possui nenhum funcionário");
            }

            return workersModels;
        }

        public async Task<WorkersModel> GetWorkerById(int id)
        {
            WorkersModel workersModel = await _db.WorkersModel.FirstOrDefaultAsync(x => x.Id == id);

            if (workersModel == null)
            {
                throw new Exception("Não existe nenhum funcionário com esse ID");
            }

            return workersModel;
        }

        public async Task<WorkersModel> Update(WorkersModel worker, int id)
        {
            WorkersModel workerModel = await GetWorkerById(id);

            if (workerModel == null)
            {
                throw new Exception("Não existe um funcionário com esse ID");
            }

            workerModel.Name = worker.Name;
            workerModel.Email = worker.Email;
            workerModel.Role = worker.Role;
            workerModel.TelephoneNumber = worker.TelephoneNumber;

            _db.WorkersModel.Update(workerModel);
            await _db.SaveChangesAsync();

            return workerModel;
        }

        public async Task<bool> Delete(int id)
        {
            WorkersModel workersModel = await GetWorkerById(id);

            if (workersModel == null)
            {
                throw new Exception("Não existe um funcionário com esse ID");
            }

            _db.WorkersModel.Remove(workersModel);
            await _db.SaveChangesAsync();

            return true;
        }
    }
}
