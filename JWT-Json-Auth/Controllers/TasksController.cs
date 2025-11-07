using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using JWT_Json_Auth.Models;
using JWT_Json_Auth.Services;

namespace JWT_Json_Auth.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TasksController : ControllerBase
    {
        private readonly ITaskService _tasks;

        public TasksController(ITaskService tasks)
        {
            _tasks = tasks;
        }

        [HttpGet]
        public IActionResult GetAll() => Ok(_tasks.GetAll());

        [HttpGet("{id:int}")]
        public IActionResult Get(int id)
        {
            var item = _tasks.Get(id);
            return item is null ? NotFound() : Ok(item);
        }

        [HttpPost]
        public IActionResult Create([FromBody] TaskItem item)
        {
            if (string.IsNullOrWhiteSpace(item.Title))
                return BadRequest("Title is required");

            var created = _tasks.Create(new TaskItem
            {
                Title = item.Title,
                Description = item.Description
            });

            return CreatedAtAction(nameof(Get), new { id = created.Id }, created);
        }

        [HttpPut("{id:int}")]
        [Authorize(Policy = "AdminOnly")]
        public IActionResult Update(int id, [FromBody] TaskItem item)
        {
            if (string.IsNullOrWhiteSpace(item.Title))
                return BadRequest("Title is required");

            return _tasks.Update(id, item) ? NoContent() : NotFound();
        }

        [HttpDelete("{id:int}")]
        [Authorize(Policy = "AdminOnly")]
        public IActionResult Delete(int id)
        {
            return _tasks.Delete(id) ? NoContent() : NotFound();
        }
    }
}
