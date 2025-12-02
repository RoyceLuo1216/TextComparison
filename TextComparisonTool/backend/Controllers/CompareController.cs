using Microsoft.AspNetCore.Mvc;
using TextComparisonTool.Backend.Models;
using TextComparisonTool.Backend.Services;

namespace TextComparisonTool.Backend.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CompareController : ControllerBase
{
    private readonly IComparisonService _comparisonService;

    public CompareController(IComparisonService comparisonService)
    {
        _comparisonService = comparisonService;
    }

    [HttpPost]
    public IActionResult Compare([FromBody] ComparisonRequest request)
    {
        if (request == null)
            return BadRequest("Request body is missing.");

        var similarity = _comparisonService.CalculateSimilarity(request.Text1, request.Text2);
        var diff = _comparisonService.GenerateDiff(request.Text1, request.Text2);

        return Ok(new
        {
            SimilarityScore = similarity,
            Diff = diff
        });
    }
}
