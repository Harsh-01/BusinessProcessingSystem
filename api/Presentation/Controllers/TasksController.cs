using System.Web.Http;
using Bps.Api.Application.Tasks;

namespace Bps.Api.Presentation.Controllers
{
    [RoutePrefix("api/tasks")]
    public class TasksController : ApiController
    {
        private readonly TaskService _service;

        public TasksController(TaskService service)
        {
            _service = service;
        }

        [HttpGet]
        [Route("")]
        public IHttpActionResult GetAll()
        {
            return Ok(_service.GetAll());
        }

        [HttpGet]
        [Route("{id:int}")]
        public IHttpActionResult Get(int id)
        {
            var task = _service.Get(id);
            return task == null ? (IHttpActionResult)NotFound() : Ok(task);
        }

        [HttpPost]
        [Route("")]
        public IHttpActionResult Create(TaskInput input)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            return Ok(_service.Create(input));
        }

        [HttpPut]
        [Route("{id:int}")]
        public IHttpActionResult Update(int id, TaskInput input)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            var task = _service.Update(id, input);
            return task == null ? (IHttpActionResult)NotFound() : Ok(task);
        }

        [HttpDelete]
        [Route("{id:int}")]
        public IHttpActionResult Delete(int id)
        {
            return _service.Delete(id) ? (IHttpActionResult)Ok() : NotFound();
        }
    }
}
