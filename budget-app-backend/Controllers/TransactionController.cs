using Microsoft.AspNetCore.Mvc;
[ApiController]
[Route("api/[controller]")]
public class TransactionsController : ControllerBase
{
    [HttpGet("summary")]
    public IActionResult GetBudgetSummary()
    {
        var summary = new {
            income = 5000,
            expenses = 3200,
            savings = 1800,
            lastUpdated = DateTime.UtcNow
        };
        return Ok(summary);
    }
}