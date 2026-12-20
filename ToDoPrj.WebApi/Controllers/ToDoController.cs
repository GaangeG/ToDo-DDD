using MediatR;
using Microsoft.AspNetCore.Mvc;
using ToDoPrj.Application.Commands;
using ToDoPrj.Application.DTOs;
using ToDoPrj.Application.Queries;

namespace ToDoPrj.WebApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]

    public class ToDoController : ControllerBase
    {
        private readonly IMediator _mediator;
        public ToDoController(IMediator mediator) => _mediator = mediator;




        [HttpPost]
        public async Task<IActionResult> CreateToDo([FromBody] CreateCommand command)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var result = await _mediator.Send(command);
            return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
        }


        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateToDo(Guid id, [FromBody] UpdateCommand command)
        {
            if (id != command.Id)
            {
                return BadRequest("ID mismatch");
            }
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                var result = await _mediator.Send(command);
                return Ok(result);
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteToDo(Guid id)
        {
            try
            {
                var command = new DeleteCommand { Id = id };
                var result = await _mediator.Send(command);
                return Ok(result);
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
        }

        [HttpPatch("{id}/complete")]
        public async Task<IActionResult> CompleteToDo(Guid id)
        {
            try
            {
                var command = new CompletedCommand(id);
                var result = await _mediator.Send(command);
                return Ok(result);
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
        }

        [HttpPatch("{id}/uncomplete")]
        public async Task<IActionResult> NotCompleteToDo(Guid id)
        {
            try
            {
                var command = new NotCompletedCommand(id);
                var result = await _mediator.Send(command);
                return Ok(result);
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] string? sortBy, [FromQuery] bool descending = false)
        {
            if (string.IsNullOrWhiteSpace(sortBy))
            {
                sortBy = "created";
            }

            var result = await _mediator.Send(new GetAllQuery { SortBy = sortBy, Descending = descending });
            return Ok(result ?? new List<ToDoDto>());
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            try
            {
                var result = await _mediator.Send(new GetByIdQuery(id));
                return Ok(result);
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
        }
    }
}