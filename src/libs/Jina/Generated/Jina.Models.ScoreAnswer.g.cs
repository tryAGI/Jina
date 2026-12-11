
#nullable enable

namespace Jina
{
    /// <summary>
    /// `score` is the expected level; `legend` and `probabilities` are keyed by level.
    /// </summary>
    public sealed partial class ScoreAnswer
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("confidence")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required double Confidence { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("legend")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required object Legend { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("probabilities")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.Dictionary<string, double> Probabilities { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("score")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required double Score { get; set; }

        /// <summary>
        /// Default Value: score
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string? Type { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ScoreAnswer" /> class.
        /// </summary>
        /// <param name="confidence"></param>
        /// <param name="legend"></param>
        /// <param name="probabilities"></param>
        /// <param name="score"></param>
        /// <param name="type">
        /// Default Value: score
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ScoreAnswer(
            double confidence,
            object legend,
            global::System.Collections.Generic.Dictionary<string, double> probabilities,
            double score,
            string? type)
        {
            this.Confidence = confidence;
            this.Legend = legend ?? throw new global::System.ArgumentNullException(nameof(legend));
            this.Probabilities = probabilities ?? throw new global::System.ArgumentNullException(nameof(probabilities));
            this.Score = score;
            this.Type = type;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ScoreAnswer" /> class.
        /// </summary>
        public ScoreAnswer()
        {
        }

    }
}