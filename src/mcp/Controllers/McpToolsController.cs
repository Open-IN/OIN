using Microsoft.AspNetCore.Mvc;

namespace McpServer.Controllers;

[ApiController]
[Route("mcp/tools")]
public class McpToolsController : ControllerBase
{
    [HttpPost("create-issue")]
    public IActionResult CreateIssue() => throw new NotImplementedException();

    [HttpPost("add-comment")]
    public IActionResult AddComment() => throw new NotImplementedException();

    [HttpPost("get-pr-diff")]
    public IActionResult GetPrDiff() => throw new NotImplementedException();

    [HttpPost("update-labels")]
    public IActionResult UpdateLabels() => throw new NotImplementedException();

    [HttpPost("close-issue")]
    public IActionResult CloseIssue() => throw new NotImplementedException();

    [HttpGet("/mcp/health")]
    public IActionResult Health() => Ok(new { status = "ok" });
}
