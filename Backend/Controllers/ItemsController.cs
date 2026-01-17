using InventoryHub.Backend.Models;
using InventoryHub.Backend.Services;
using Microsoft.AspNetCore.Mvc;

namespace InventoryHub.Backend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ItemsController : ControllerBase
    {
        private readonly IItemService _service;

        public ItemsController(IItemService service)
        {
            _service = service;
        }

        [HttpGet]
        public ActionResult<IEnumerable<Item>> Get()
        {
            var items = _service.GetAll();
            // Structured JSON: wrap in envelope for future metadata
            return Ok(new { data = items, count = items.Count() });
        }

        [HttpGet("{id}")]
        public ActionResult<Item> Get(int id)
        {
            var item = _service.Get(id);
            if (item == null) return NotFound(new { error = "Item not found" });
            return Ok(new { data = item });
        }

        [HttpPost]
        public ActionResult<Item> Post([FromBody] Item item)
        {
            if (!ModelState.IsValid) return BadRequest(new { errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage) });
            var created = _service.Create(item);
            return CreatedAtAction(nameof(Get), new { id = created.Id }, new { data = created });
        }

        [HttpPut("{id}")]
        public IActionResult Put(int id, [FromBody] Item item)
        {
            if (!ModelState.IsValid) return BadRequest(new { errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage) });
            var updated = _service.Update(id, item);
            if (updated == null) return NotFound(new { error = "Item not found" });
            return NoContent();
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var removed = _service.Delete(id);
            if (!removed) return NotFound(new { error = "Item not found" });
            return NoContent();
        }
    }
}
