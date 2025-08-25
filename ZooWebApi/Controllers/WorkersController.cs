using Microsoft.AspNetCore.Mvc;
using ZooWebApi.Models;
using ZooWebApi.Repositories.Interfaces;

namespace ZooWebApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class WorkersController : ControllerBase
    {
        private readonly IWorkerRepository _workerRepository;

        public WorkersController(IWorkerRepository workerRepository)
        {
            _workerRepository = workerRepository;
        }
        
        [HttpGet]
        public async Task<ActionResult<List<WorkersModel>>> GetAllWorkers()
        {
            return await _workerRepository.GetAllWorkers();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<WorkersModel>> GetWorkerById(int id)
        {
            return await _workerRepository.GetWorkerById(id);
        }

        [HttpPost]
        public async Task<ActionResult<WorkersModel>> Create(WorkersModel workersModel)
        {
            return await _workerRepository.Create(workersModel);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<WorkersModel>> Update(WorkersModel workersModel, int id)
        {
            return await _workerRepository.Update(workersModel, id);
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<bool>> Delete(int id)
        {
            return await _workerRepository.Delete(id);
        }
    }
}