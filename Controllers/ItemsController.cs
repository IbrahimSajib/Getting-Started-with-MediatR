using MediatR;
using MediatRDemo.Features.Items.Commands;
using MediatRDemo.Features.Items.Queries;
using MediatRDemo.Models;
using Microsoft.AspNetCore.Mvc;

namespace MediatRDemo.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ItemsController(IMediator mediator) : ControllerBase
    {

        [HttpGet]
        public async Task<ActionResult<List<Item>>> GetAll()
        {
            return Ok(await mediator.Send(new GetAllItemsQuery()));
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<Item>> GetById(int id)
        {
            var item = await mediator.Send(new GetItemByIdQuery(id));
            return item is not null ? Ok(item) : NotFound();
        }

        [HttpPost]
        public async Task<ActionResult<Item>> Create(CreateItemCommand cmd)
        {
            var created = await mediator.Send(cmd);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        [HttpPut("{id:int}")]
        public async Task<ActionResult<Item>> Update(int id, UpdateItemCommand cmd)
        {
            if (id != cmd.Id) return BadRequest();
            var updated = await mediator.Send(cmd);
            return updated is not null ? Ok(updated) : NotFound();
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            return await mediator.Send(new DeleteItemCommand(id)) ? NoContent(): NotFound();
        }


    }
}