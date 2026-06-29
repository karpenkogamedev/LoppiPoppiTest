using System;
using _Project.Code.BusinessLogic.Interfaces;

namespace _Project.Code.BusinessLogic.Services
{
    public class ExpressionEvaluator : IExpressionEvaluator
    {
        public bool TryEvaluateSum(string raw, out long result)
        {
            result = 0;

            if (string.IsNullOrWhiteSpace(raw))
            {
                return false;
            }

            if (raw.Length > CalculatorDomainLimits.MaxInputLength)
            {
                return false;
            }

            long current = 0;
            var hasDigit = false;
            var hasPlus = false;

            try
            {
                checked
                {

                    for (var i = 0; i < raw.Length; i++)
                    {
                        var character = raw[i];

                        if (character == '+')
                        {
                            if (!hasDigit)
                            {
                                return false;
                            }

                            hasPlus = true;
                            result += current;
                            current = 0;
                            hasDigit = false;
                            continue;
                        }

                        if (character < '0' || character > '9')
                        {
                            return false;
                        }

                        current = current * 10 + (character - '0');
                        hasDigit = true;
                    }

                    if (!hasDigit)
                    {
                        return false;
                    }

                    if (!hasPlus)
                    {
                        // A single number is not accepted: the app evaluates addition expressions, not raw number input.
                        return false;
                    }

                    result += current;
                    return true;
                }
            }
            catch (OverflowException)
            {
                result = 0;
                return false;
            }
        }
    }
}
