using Scanner.Rollback;

namespace Scanner.Result;

public struct QuestionResult
{
    public static readonly QuestionResult Placeholder = new(0, -1, 0, 0, 0, 0);
    
    public Rollback<int> Points;
    public readonly long TaskIndex;
    public readonly int BestFilledAnswer;
    public readonly double DeltaConfidence;
    public readonly double FillConfidence;
    public readonly double Confidence;
    
    internal QuestionResult(int points, long taskIndex, int bestFilledAnswer, double deltaConfidence, double fillConfidence, double confidence)
    {
        Points = new Rollback<int>(points);
        TaskIndex = taskIndex;
        BestFilledAnswer = bestFilledAnswer;
        DeltaConfidence = deltaConfidence;
        FillConfidence = fillConfidence;
        Confidence = confidence;
    }
}