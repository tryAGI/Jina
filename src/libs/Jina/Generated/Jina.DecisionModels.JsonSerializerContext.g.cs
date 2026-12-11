
#nullable enable

namespace Jina
{
    /// <summary>
    ///
    /// </summary>
    [global::System.Text.Json.Serialization.JsonSourceGenerationOptions(
        DefaultIgnoreCondition = global::System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull
    )]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.Dictionary<string, string>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.Dictionary<string, object>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<object>), TypeInfoPropertyName = "SystemCollectionsGeneric_ObjectList")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(string[]))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Text.Json.JsonElement?))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(string))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(int))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(object))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<object>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(double))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.Dictionary<string, double>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Jina.ChoiceAnswer))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Jina.ChoiceQuestion))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Jina.AnyOf<string, object, global::System.Collections.Generic.IList<object>>), TypeInfoPropertyName = "AnyOfStringObjectIListObject2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Jina.DecisionRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Jina.Questions), TypeInfoPropertyName = "Questions2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Jina.NoulQuestion))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Jina.ScoreQuestion))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Jina.DecisionRequestQuestionsDiscriminator))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Jina.DecisionRequestQuestionsDiscriminatorType), TypeInfoPropertyName = "DecisionRequestQuestionsDiscriminatorType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Jina.DecisionResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Jina.Answers), TypeInfoPropertyName = "Answers2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Jina.NoulAnswer))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Jina.ScoreAnswer))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Jina.DecisionResponseAnswersDiscriminator))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Jina.DecisionResponseAnswersDiscriminatorType), TypeInfoPropertyName = "DecisionResponseAnswersDiscriminatorType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Jina.DecisionUsage))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Jina.ErrorResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Jina.FieldError>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Jina.FieldError))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Jina.NoulCriteria))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Jina.AnyOf<string, object, global::System.Collections.Generic.IList<object>>>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(int?))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(double?))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Jina.AnyOf<string, object, global::System.Collections.Generic.IList<object>>?), TypeInfoPropertyName = "NullableAnyOfStringObjectIListObject2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Jina.Questions?), TypeInfoPropertyName = "NullableQuestions2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Jina.DecisionRequestQuestionsDiscriminatorType?), TypeInfoPropertyName = "NullableDecisionRequestQuestionsDiscriminatorType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Jina.Answers?), TypeInfoPropertyName = "NullableAnswers2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Jina.DecisionResponseAnswersDiscriminatorType?), TypeInfoPropertyName = "NullableDecisionResponseAnswersDiscriminatorType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Jina.AnyOf<string, object, global::System.Collections.Generic.List<object>>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Jina.FieldError>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Jina.AnyOf<string, object, global::System.Collections.Generic.List<object>>>))]
    internal sealed partial class DecisionModelsSourceGenerationContextChunk0 : global::System.Text.Json.Serialization.JsonSerializerContext
    {
    }
    /// <summary>
    ///
    /// </summary>
    public sealed partial class DecisionModelsSourceGenerationContext : global::System.Text.Json.Serialization.JsonSerializerContext
    {
        private static readonly global::System.Text.Json.Serialization.Metadata.IJsonTypeInfoResolver Resolver = new LazyChunkResolver();

        [global::System.ComponentModel.EditorBrowsable(global::System.ComponentModel.EditorBrowsableState.Never)]
        internal static global::System.Text.Json.Serialization.Metadata.IJsonTypeInfoResolver TypeInfoResolver => Resolver;


        private static readonly global::System.Text.Json.JsonSerializerOptions DefaultOptions = CreateDefaultOptions();

        /// <summary>
        ///
        /// </summary>
        public static DecisionModelsSourceGenerationContext Default { get; } = new(DefaultOptions);

        private DecisionModelsSourceGenerationContext(global::System.Text.Json.JsonSerializerOptions options)
            : base(options)
        {
        }

        /// <inheritdoc />
        protected override global::System.Text.Json.JsonSerializerOptions? GeneratedSerializerOptions => DefaultOptions;

        /// <inheritdoc />
        public override global::System.Text.Json.Serialization.Metadata.JsonTypeInfo? GetTypeInfo(global::System.Type type)
        {
            return Resolver.GetTypeInfo(type, Options);
        }

        /// <summary>
        /// Adds this package's converters to <paramref name="options"/>.
        /// </summary>
        /// <remarks>
        /// A converter has to be on the options a chained resolver builds its JsonTypeInfo against,
        /// and a context resolves types from every package below it. Each package contributes only
        /// what it owns and calls down the chain for the rest, so the family's converter table is
        /// written once rather than copied into all of them.
        /// </remarks>
        [global::System.ComponentModel.EditorBrowsable(global::System.ComponentModel.EditorBrowsableState.Never)]
        public static void AddConverters(global::System.Text.Json.JsonSerializerOptions options)
        {
            options.Converters.Add(new global::Jina.JsonConverters.QuestionsJsonConverter());
            options.Converters.Add(new global::Jina.JsonConverters.AnswersJsonConverter());
            options.Converters.Add(new global::Jina.JsonConverters.AnyOfJsonConverter<string, global::System.Collections.Generic.IList<string>>());
            options.Converters.Add(new global::Jina.JsonConverters.AnyOfJsonConverter<string, object, global::System.Collections.Generic.IList<object>>());
            options.Converters.Add(new global::Jina.JsonConverters.AnyOfJsonConverter<string, object, global::System.Collections.Generic.IList<object>>());
            options.Converters.Add(new global::Jina.JsonConverters.AnyOfJsonConverter<string, object, global::System.Collections.Generic.IList<object>>());
            options.Converters.Add(new global::Jina.JsonConverters.AnyOfJsonConverter<global::System.Collections.Generic.IList<string>, global::System.Collections.Generic.IList<global::System.Collections.Generic.IList<double>>>());
            options.Converters.Add(new global::Jina.JsonConverters.AnyOfJsonConverter<string, object, global::System.Collections.Generic.IList<object>>());
            options.Converters.Add(new global::Jina.JsonConverters.AnyOfJsonConverter<string, object, global::System.Collections.Generic.IList<object>>());
            options.Converters.Add(new global::Jina.JsonConverters.AnyOfJsonConverter<string, object, global::System.Collections.Generic.IList<object>>());
            options.Converters.Add(new global::Jina.JsonConverters.AnyOfJsonConverter<string, object, global::System.Collections.Generic.IList<object>>());
            options.Converters.Add(new global::Jina.JsonConverters.AnyOfJsonConverter<string, object, global::System.Collections.Generic.IList<object>>());
            options.Converters.Add(new global::Jina.JsonConverters.AnyOfJsonConverter<string, object, global::System.Collections.Generic.IList<object>>());
            options.Converters.Add(new global::Jina.JsonConverters.AnyOfJsonConverter<string, global::System.Collections.Generic.IList<double>, global::System.Collections.Generic.Dictionary<string, double>>());
            options.Converters.Add(new global::Jina.JsonConverters.UnixTimestampJsonConverter());
            options.Converters.Add(new LazyEnumJsonConverterFactory());
        }

        private static global::System.Text.Json.JsonSerializerOptions CreateDefaultOptions()
        {
            var options = new global::System.Text.Json.JsonSerializerOptions
            {
                DefaultIgnoreCondition = global::System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull,
                TypeInfoResolver = Resolver,
            };
            AddConverters(options);

            return options;
        }


        private sealed class LazyEnumJsonConverterFactory : global::System.Text.Json.Serialization.JsonConverterFactory
        {
            public override bool CanConvert(global::System.Type typeToConvert)
            {
                return
                    typeToConvert == typeof(global::Jina.DecisionRequestQuestionsDiscriminatorType)

                    || typeToConvert == typeof(global::Jina.DecisionRequestQuestionsDiscriminatorType?)

                    || typeToConvert == typeof(global::Jina.DecisionResponseAnswersDiscriminatorType)

                    || typeToConvert == typeof(global::Jina.DecisionResponseAnswersDiscriminatorType?);
            }

            public override global::System.Text.Json.Serialization.JsonConverter CreateConverter(
                global::System.Type typeToConvert,
                global::System.Text.Json.JsonSerializerOptions options)
            {
                if (typeToConvert == typeof(global::Jina.DecisionRequestQuestionsDiscriminatorType))
                {
                    return new global::Jina.JsonConverters.DecisionRequestQuestionsDiscriminatorTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::Jina.DecisionRequestQuestionsDiscriminatorType?))
                {
                    return new global::Jina.JsonConverters.DecisionRequestQuestionsDiscriminatorTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Jina.DecisionResponseAnswersDiscriminatorType))
                {
                    return new global::Jina.JsonConverters.DecisionResponseAnswersDiscriminatorTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::Jina.DecisionResponseAnswersDiscriminatorType?))
                {
                    return new global::Jina.JsonConverters.DecisionResponseAnswersDiscriminatorTypeNullableJsonConverter();
                }
                throw new global::System.NotSupportedException($"No generated enum converter is registered for '{typeToConvert}'.");
            }
        }

        private sealed class LazyChunkResolver : global::System.Text.Json.Serialization.Metadata.IJsonTypeInfoResolver
        {
            private readonly object _gate = new();
            private readonly global::System.Text.Json.Serialization.Metadata.IJsonTypeInfoResolver?[] _resolvers = new global::System.Text.Json.Serialization.Metadata.IJsonTypeInfoResolver?[1];

            public global::System.Text.Json.Serialization.Metadata.JsonTypeInfo? GetTypeInfo(
                global::System.Type type,
                global::System.Text.Json.JsonSerializerOptions options)
            {
                for (var index = 0; index < _resolvers.Length; index++)
                {
                    var typeInfo = GetResolver(index).GetTypeInfo(type, options);
                    if (typeInfo is not null)
                    {
                        return typeInfo;
                    }
                }

                return null;
            }

            private global::System.Text.Json.Serialization.Metadata.IJsonTypeInfoResolver GetResolver(int index)
            {
                var resolver = global::System.Threading.Volatile.Read(ref _resolvers[index]);
                if (resolver is not null)
                {
                    return resolver;
                }

                lock (_gate)
                {
                    return _resolvers[index] ??= CreateResolver(index);
                }
            }

            private static global::System.Text.Json.Serialization.Metadata.IJsonTypeInfoResolver CreateResolver(int index)
            {
                return index switch
                {
                    0 => new DecisionModelsSourceGenerationContextChunk0(new global::System.Text.Json.JsonSerializerOptions()),
                    _ => throw new global::System.ArgumentOutOfRangeException(nameof(index)),
                };
            }
        }
    }
}