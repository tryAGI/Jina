
#nullable enable

namespace Jina
{
    /// <summary>
    /// Pick one option. Each key is an option, each value its description; a null description is the key itself.
    /// </summary>
    public sealed partial class ChoiceQuestion
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("criteria")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required object Criteria { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("instructions")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Jina.JsonConverters.AnyOfJsonConverter<string, object, global::System.Collections.Generic.IList<object>>))]
        public global::Jina.AnyOf<string, object, global::System.Collections.Generic.IList<object>>? Instructions { get; set; }

        /// <summary>
        ///
        /// </summary>
        /// <default>"choice"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string Type { get; set; } = "choice";

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ChoiceQuestion" /> class.
        /// </summary>
        /// <param name="criteria"></param>
        /// <param name="instructions"></param>
        /// <param name="type"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ChoiceQuestion(
            object criteria,
            global::Jina.AnyOf<string, object, global::System.Collections.Generic.IList<object>>? instructions,
            string type = "choice")
        {
            this.Criteria = criteria ?? throw new global::System.ArgumentNullException(nameof(criteria));
            this.Instructions = instructions;
            this.Type = type;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ChoiceQuestion" /> class.
        /// </summary>
        public ChoiceQuestion()
        {
        }

        /// <summary>
        /// Creates a new <see cref="ChoiceQuestion"/> from its single non-const required field,
        /// hardcoding any const discriminator fields.
        /// </summary>
        public static ChoiceQuestion FromCriteria(object criteria)
        {
            return new ChoiceQuestion
            {
                Criteria = criteria,
            };
        }

    }
}