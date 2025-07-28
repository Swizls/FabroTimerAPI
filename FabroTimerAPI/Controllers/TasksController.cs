using FabroTimerAPI.Data;
using Microsoft.AspNetCore.Mvc;

namespace FabroTimerAPI.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class TasksController : Controller
    {
        private readonly ApplicationDbContext _dbContext;

        public TasksController(ApplicationDbContext dbContext) 
        { 
            _dbContext = dbContext;
        }

        [HttpPost]
        public async Task<ActionResult> Create([FromBody] CreateTaskRequest request)
        {
            var task = new Task()
            { 
                Description = request.Description,
                TaskStartTime = DateTime.UtcNow,
                TaskEndTime = DateTime.UtcNow
            };

            if (request.Id == 0)
                return BadRequest("task ID cannot be 0");

            if(_dbContext.Tasks.Where(task => task.Id == request.Id).Any()) 
                return BadRequest($"task with id({request.Id}) already exist");

            await _dbContext.AddAsync(task);
            await _dbContext.SaveChangesAsync();

            return Ok();
        }

        [HttpGet]
        public IActionResult Get()
        {
            var tasks = _dbContext.Tasks;

            return Ok(tasks.ToList());
        }
    }
}
