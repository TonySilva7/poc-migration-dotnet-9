using Microsoft.AspNetCore.Mvc;
using MyStudyMigration.Models.MultiDb;
using MyStudyMigration.Services;

namespace MyStudyMigration.Controllers;

/// <summary>
/// Endpoints didáticos mostrando múltiplos bancos na mesma requisição.
/// </summary>
[ApiController]
[Route("api/multi-db")]
public class MultiDbDemoController : ControllerBase
{
    private readonly MultiDbOrchestrator _orchestrator;

    public MultiDbDemoController(MultiDbOrchestrator orchestrator) => _orchestrator = orchestrator;

    [HttpGet("aggregate")]
    public async Task<ActionResult<AggregatedInfo>> GetAggregated([FromQuery] string email)
    {
        var info = await _orchestrator.FetchAggregatedInfoAsync(email);
        return Ok(info);
    }

    [HttpPost("purchase")]
    public async Task<IActionResult> PurchaseBook([FromBody] PurchaseRequest request)
    {
        var book = new BookCatalog
        {
            Id = request.BookId,
            Title = request.BookTitle,
            Isbn = request.Isbn,
            Price = request.Price,
        };

        await _orchestrator.RecordBookPurchaseAsync(book, request.Email);
        return Accepted();
    }
}

public record PurchaseRequest(
    int BookId,
    string BookTitle,
    string? Isbn,
    decimal Price,
    string Email
);
