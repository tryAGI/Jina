
#nullable enable

namespace Jina
{
    /// <summary>
    /// What each side means. A side left out keeps its plain yes or no meaning.
    /// </summary>
    public sealed partial class NoulCriteria
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("false")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Jina.JsonConverters.AnyOfJsonConverter<string, object, global::System.Collections.Generic.IList<object>>))]
        public global::Jina.AnyOf<string, object, global::System.Collections.Generic.IList<object>>? False { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("true")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Jina.JsonConverters.AnyOfJsonConverter<string, object, global::System.Collections.Generic.IList<object>>))]
        public global::Jina.AnyOf<string, object, global::System.Collections.Generic.IList<object>>? True { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="NoulCriteria" /> class.
        /// </summary>
        /// <param name="false"></param>
        /// <param name="true"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public NoulCriteria(
            global::Jina.AnyOf<string, object, global::System.Collections.Generic.IList<object>>? @false,
            global::Jina.AnyOf<string, object, global::System.Collections.Generic.IList<object>>? @true)
        {
            this.False = @false;
            this.True = @true;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NoulCriteria" /> class.
        /// </summary>
        public NoulCriteria()
        {
        }

    }
}