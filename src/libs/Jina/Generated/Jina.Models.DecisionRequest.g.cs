
#nullable enable

namespace Jina
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class DecisionRequest
    {
        /// <summary>
        /// The model to use.
        /// </summary>
        /// <default>"jina-decision-v1"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("model")]
        public string Model { get; set; } = "jina-decision-v1";

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("questions")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required object Questions { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("state")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Jina.JsonConverters.AnyOfJsonConverter<string, object, global::System.Collections.Generic.IList<object>>))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Jina.AnyOf<string, object, global::System.Collections.Generic.IList<object>> State { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="DecisionRequest" /> class.
        /// </summary>
        /// <param name="questions"></param>
        /// <param name="state"></param>
        /// <param name="model">
        /// The model to use.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public DecisionRequest(
            object questions,
            global::Jina.AnyOf<string, object, global::System.Collections.Generic.IList<object>> state,
            string model = "jina-decision-v1")
        {
            this.Model = model;
            this.Questions = questions ?? throw new global::System.ArgumentNullException(nameof(questions));
            this.State = state;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DecisionRequest" /> class.
        /// </summary>
        public DecisionRequest()
        {
        }

    }
}