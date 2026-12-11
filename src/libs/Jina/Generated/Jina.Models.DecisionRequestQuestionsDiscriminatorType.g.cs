
#nullable enable

namespace Jina
{
    /// <summary>
    ///
    /// </summary>
    public enum DecisionRequestQuestionsDiscriminatorType
    {
        /// <summary>
        ///
        /// </summary>
        Choice,
        /// <summary>
        ///
        /// </summary>
        Noul,
        /// <summary>
        ///
        /// </summary>
        Score,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class DecisionRequestQuestionsDiscriminatorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this DecisionRequestQuestionsDiscriminatorType value)
        {
            return value switch
            {
                DecisionRequestQuestionsDiscriminatorType.Choice => "choice",
                DecisionRequestQuestionsDiscriminatorType.Noul => "noul",
                DecisionRequestQuestionsDiscriminatorType.Score => "score",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static DecisionRequestQuestionsDiscriminatorType? ToEnum(string value)
        {
            return value switch
            {
                "choice" => DecisionRequestQuestionsDiscriminatorType.Choice,
                "noul" => DecisionRequestQuestionsDiscriminatorType.Noul,
                "score" => DecisionRequestQuestionsDiscriminatorType.Score,
                _ => null,
            };
        }
    }
}