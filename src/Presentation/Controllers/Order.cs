using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Presentation
{
  [Route("api/order")]
  [ApiController]
  public class Order : ControllerBase
  {
    [HttpGet]
    public IActionResult Get()
    {
      return Ok();
    }

    [HttpGet("{id}")]
    public IActionResult GetById(int id)
    {
      return Ok();
    }

    [HttpPost]
    public IActionResult Post([FromBody] CreateOrderModel createOrder)
    {
      // return BadRequest();
      return CreatedAtAction(nameof(GetById), new { id = createdOrder.Id }, createOrder);
    }

    [HttpPut({"id"})]
    public IActionResult Put([FromBody] UpdateOrderModel updateOrder)
  {

    if (updateOrder.Description.Length > 2)
    {
      return BadRequest();
    }

    return NoContent();
  }

  [HttpDelete("{id}")]
  public IActionResult Delete(int id)
  {
    return NoContent();
  }
}
}
