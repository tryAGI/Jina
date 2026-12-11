
#nullable enable

namespace Jina
{
    /// <summary>
    ///
    /// </summary>
    public enum DecisionResponseAnswersDiscriminatorType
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
    public static class DecisionResponseAnswersDiscriminatorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this DecisionResponseAnswersDiscriminatorType value)
        {
            return value switch
            {
                DecisionResponseAnswersDiscriminatorType.Choice => "choice",
                DecisionResponseAnswersDiscriminatorType.Noul => "noul",
                DecisionResponseAnswersDiscriminatorType.Score => "score",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static DecisionResponseAnswersDiscriminatorType? ToEnum(string value)
        {
            return value switch
            {
                "choice" => DecisionResponseAnswersDiscriminatorType.Choice,
                "noul" => DecisionResponseAnswersDiscriminatorType.Noul,
                "score" => DecisionResponseAnswersDiscriminatorType.Score,
                _ => null,
            };
        }
    }
}