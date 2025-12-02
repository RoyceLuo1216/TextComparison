using DiffPlex.DiffBuilder.Model;

namespace TextComparisonTool.Backend.Services;

public interface IComparisonService
{
    double CalculateSimilarity(string text1, string text2);
    SideBySideDiffModel GenerateDiff(string text1, string text2);
}
