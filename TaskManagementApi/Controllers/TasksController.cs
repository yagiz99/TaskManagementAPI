using Microsoft.AspNetCore.Mvc;
using TaskManagementApi.Models;
using TaskManagementApi.Services;

namespace TaskManagementApi.Controllers
{
    // API Controller ayarları: Rota ve davranışları tanımlar
    [Route("api/[controller]")] // Varsayılan Rota: /api/tasks
    [ApiController]
    public class TasksController : ControllerBase
    {
        private readonly ITaskService _taskService;

        // Bağımlılık Enjeksiyonu (Dependency Injection)
        public TasksController(ITaskService taskService)
        {
            _taskService = taskService;
        }

        // -------------------------------------------------------------------
        // 1. GET ALL TASKS
        // Rota: GET /api/tasks
        // -------------------------------------------------------------------
        [HttpGet]
        public IActionResult Get()
        {
            // 200 OK durum kodu ve tüm Task listesini döndürür.
            return Ok(_taskService.GetAll());
        }

        // -------------------------------------------------------------------
        // 2. GET TASK BY ID
        // Rota: GET /api/tasks/5
        // -------------------------------------------------------------------
        [HttpGet("{id}")]
        public IActionResult Get(int id)
        {
            var task = _taskService.GetById(id);

            if (task == null)
            {
                return NotFound(); // 404 Not Found
            }

            return Ok(task); // 200 OK
        }

        // -------------------------------------------------------------------
        // 3. CREATE TASK
        // Rota: POST /api/tasks
        // -------------------------------------------------------------------
        [HttpPost]
        public IActionResult Post([FromBody] TaskManagementApi.Models.Task task)

        {
            // Title zorunluluğu kontrolü
            if (string.IsNullOrWhiteSpace(task.Title))
            {
                ModelState.AddModelError("Title", "Task başlığı zorunludur.");
                return BadRequest(ModelState); // 400 Bad Request
            }

            var createdTask = _taskService.Create(task);

            // Başarılı oluşturma: 201 Created
            // CreatedAtAction, oluşturulan kaynağın URI'sini otomatik olarak döndürür.
            return CreatedAtAction(nameof(Get), new { id = createdTask.Id }, createdTask);
        }

        // -------------------------------------------------------------------
        // 4. UPDATE TASK
        // Rota: PUT /api/tasks/5
        // -------------------------------------------------------------------
        [HttpPut("{id}")]
        public IActionResult Put(int id, [FromBody] TaskManagementApi.Models.Task task)
        {
            if (id != task.Id)
            {
                return BadRequest("Rota ID'si ile Task nesnesi ID'si uyuşmuyor."); // 400 Bad Request
            }

            // Title zorunluluğu kontrolü
            if (string.IsNullOrWhiteSpace(task.Title))
            {
                ModelState.AddModelError("Title", "Task başlığı zorunludur.");
                return BadRequest(ModelState); // 400 Bad Request
            }

            var success = _taskService.Update(task);

            if (!success)
            {
                return NotFound(); // 404 Not Found
            }

            // Başarılı güncelleme: 204 No Content
            return NoContent();
        }

        // -------------------------------------------------------------------
        // 5. DELETE TASK
        // Rota: DELETE /api/tasks/5
        // -------------------------------------------------------------------
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var success = _taskService.Delete(id);

            if (!success)
            {
                return NotFound(); // 404 Not Found
            }

            // Başarılı silme: 204 No Content
            return NoContent();
        }
    }
}