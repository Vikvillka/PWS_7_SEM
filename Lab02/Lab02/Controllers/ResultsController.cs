using BSTU.Results.Authenticate;
using BSTU.Results.Collection;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Lab02.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ResultsController : ControllerBase
{
    private readonly IResultService _service;
    private readonly IAuthenticateService _auth;

    public ResultsController(IResultService service, IAuthenticateService auth)
    {
        _service = service;
        _auth = auth;
    }

    [HttpPost("SignIn")]
    public IActionResult SignIn([FromBody] LoginRequest request)
    {
        var token = _auth.SignIn(request);
        if (token == null) return NotFound();
        return Ok(new { Token = token });
    }

    [HttpGet]
    [Authorize(Roles = "READER")]
    [ProducesResponseType(typeof(List<ResultItem>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public IActionResult GetAll()
    {
        var results = _service.GetAll();
        if (results.Count == 0)
            return NoContent();
        return Ok(results);
    }

    [HttpGet("{id:int}")]
    [Authorize(Roles = "READER")]
    [ProducesResponseType(typeof(ResultItem), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public IActionResult GetById(int id)
    {
        var result = _service.GetById(id);
        if (result == null)
            return NotFound();
        return Ok(result);
    }

    [HttpPost]
    [Authorize(Roles = "WRITER")]
    [ProducesResponseType(typeof(ResultItem), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public IActionResult Add([FromBody] string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return BadRequest("Value cannot be empty.");
        var result = _service.Add(value);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = "WRITER")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public IActionResult Update(int id, [FromBody] string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return BadRequest("Value cannot be empty.");
        var updated = _service.Update(id, value);
        if (!updated)
            return NotFound();
        return Ok();
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "WRITER")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public IActionResult Delete(int id)
    {
        var deleted = _service.Delete(id);
        if (!deleted)
            return NotFound();
        return Ok();
    }
}

