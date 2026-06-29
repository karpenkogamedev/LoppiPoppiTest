namespace _Project.Code.BusinessLogic.Interfaces
{
    public interface IExpressionEvaluator
    {
        bool TryEvaluateSum(string raw, out long result);
    }
}
