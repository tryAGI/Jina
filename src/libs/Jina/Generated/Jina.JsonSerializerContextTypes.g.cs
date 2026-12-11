
#nullable enable

#pragma warning disable CS0618 // Type or member is obsolete

namespace Jina
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class JsonSerializerContextTypes
    {
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.Dictionary<string, string>? StringStringDictionary { get; set; }

        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.Dictionary<string, object>? StringObjectDictionary { get; set; }

        /// <summary>
        /// Runtime object lists used by dynamic JSON payloads such as tool arguments.
        /// </summary>
        public global::System.Collections.Generic.List<object>? ObjectList { get; set; }

        /// <summary>
        /// String arrays used by dynamic JSON option values.
        /// </summary>
        public string[]? StringArray { get; set; }

        /// <summary>
        ///
        /// </summary>
        public global::System.Text.Json.JsonElement? JsonElement { get; set; }

        /// <summary>
        ///
        /// </summary>
        public global::Jina.AudioDoc? Type0 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public string? Type1 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Jina.BaseUsage? Type2 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public int? Type3 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Jina.BatchEmbeddingRequest? Type4 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public object? Type5 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<object>? Type6 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Jina.BatchEmbeddingRequestModel? Type7 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public bool? Type8 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Jina.BatchStats? Type9 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Jina.BatchStatus? Type10 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Jina.BatchStatusStatus? Type11 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Jina.ChatCompletionRequest? Type12 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public double? Type13 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.Dictionary<string, double>? Type14 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Jina.ChatMessage>? Type15 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Jina.ChatMessage? Type16 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Jina.ResponseFormatVariant1? Type17 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Jina.ResponseFormatText? Type18 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Jina.ResponseFormatJSONObject? Type19 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Jina.ResponseFormatJSONSchema? Type20 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Jina.ChatCompletionRequestResponseFormatVariant1Discriminator? Type21 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Jina.ChatCompletionRequestResponseFormatVariant1DiscriminatorType? Type22 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Jina.AnyOf<string, global::System.Collections.Generic.IList<string>>? Type23 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<string>? Type24 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Jina.StreamOptions? Type25 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Jina.AnyOf<string, global::System.Collections.Generic.IList<global::Jina.ContentVariant2Item>>? Type26 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Jina.ContentVariant2Item>? Type27 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Jina.ContentVariant2Item? Type28 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Jina.TextContentPart? Type29 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Jina.ImageContentPart? Type30 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Jina.ChatMessageContentVariant2ItemDiscriminator? Type31 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Jina.ChatMessageContentVariant2ItemDiscriminatorType? Type32 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Jina.ChatMessageRole? Type33 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Jina.ChoiceAnswer? Type34 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Jina.ChoiceQuestion? Type35 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Jina.AnyOf<string, object, global::System.Collections.Generic.IList<object>>? Type36 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Jina.ClipV1Request? Type37 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Jina.AnyOf<global::Jina.ClipV1RequestEmbeddingType?, global::System.Collections.Generic.IList<global::Jina.ClipV1RequestEmbeddingTypeItem>>? Type38 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Jina.ClipV1RequestEmbeddingType? Type39 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Jina.ClipV1RequestEmbeddingTypeItem>? Type40 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Jina.ClipV1RequestEmbeddingTypeItem? Type41 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Jina.AnyOf<string, global::Jina.TextDoc, global::Jina.ImageDoc, global::Jina.PDFDoc, global::System.Collections.Generic.IList<global::Jina.AnyOf<string, global::Jina.TextDoc, global::Jina.ImageDoc>>>? Type42 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Jina.TextDoc? Type43 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Jina.ImageDoc? Type44 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Jina.PDFDoc? Type45 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Jina.AnyOf<string, global::Jina.TextDoc, global::Jina.ImageDoc>>? Type46 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Jina.AnyOf<string, global::Jina.TextDoc, global::Jina.ImageDoc>? Type47 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Jina.ClipV2Request? Type48 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Jina.AnyOf<global::Jina.ClipV2RequestEmbeddingType?, global::System.Collections.Generic.IList<global::Jina.ClipV2RequestEmbeddingTypeItem>>? Type49 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Jina.ClipV2RequestEmbeddingType? Type50 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Jina.ClipV2RequestEmbeddingTypeItem>? Type51 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Jina.ClipV2RequestEmbeddingTypeItem? Type52 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Jina.CodeEmbeddings1500MRequest? Type53 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Jina.AnyOf<global::Jina.CodeEmbeddings1500MRequestEmbeddingType?, global::System.Collections.Generic.IList<global::Jina.CodeEmbeddings1500MRequestEmbeddingTypeItem>>? Type54 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Jina.CodeEmbeddings1500MRequestEmbeddingType? Type55 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Jina.CodeEmbeddings1500MRequestEmbeddingTypeItem>? Type56 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Jina.CodeEmbeddings1500MRequestEmbeddingTypeItem? Type57 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Jina.AnyOf<string, global::Jina.TextDoc, global::System.Collections.Generic.IList<global::Jina.AnyOf<string, global::Jina.TextDoc>>>? Type58 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Jina.AnyOf<string, global::Jina.TextDoc>>? Type59 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Jina.AnyOf<string, global::Jina.TextDoc>? Type60 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Jina.CodeEmbeddings1500MRequestTask? Type61 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Jina.CodeEmbeddings500MRequest? Type62 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Jina.AnyOf<global::Jina.CodeEmbeddings500MRequestEmbeddingType?, global::System.Collections.Generic.IList<global::Jina.CodeEmbeddings500MRequestEmbeddingTypeItem>>? Type63 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Jina.CodeEmbeddings500MRequestEmbeddingType? Type64 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Jina.CodeEmbeddings500MRequestEmbeddingTypeItem>? Type65 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Jina.CodeEmbeddings500MRequestEmbeddingTypeItem? Type66 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Jina.CodeEmbeddings500MRequestTask? Type67 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Jina.ColbertV1Request? Type68 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Jina.AnyOf<global::Jina.ColbertV1RequestEmbeddingType?, global::System.Collections.Generic.IList<global::Jina.ColbertV1RequestEmbeddingTypeItem>>? Type69 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Jina.ColbertV1RequestEmbeddingType? Type70 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Jina.ColbertV1RequestEmbeddingTypeItem>? Type71 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Jina.ColbertV1RequestEmbeddingTypeItem? Type72 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Jina.ColbertV1RequestInputType? Type73 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Jina.ColbertV2Request? Type74 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Jina.AnyOf<global::Jina.ColbertV2RequestEmbeddingType?, global::System.Collections.Generic.IList<global::Jina.ColbertV2RequestEmbeddingTypeItem>>? Type75 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Jina.ColbertV2RequestEmbeddingType? Type76 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Jina.ColbertV2RequestEmbeddingTypeItem>? Type77 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Jina.ColbertV2RequestEmbeddingTypeItem? Type78 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Jina.ColbertV2RequestInputType? Type79 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Jina.DecisionRequest? Type80 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Jina.Questions? Type81 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Jina.NoulQuestion? Type82 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Jina.ScoreQuestion? Type83 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Jina.DecisionRequestQuestionsDiscriminator? Type84 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Jina.DecisionRequestQuestionsDiscriminatorType? Type85 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Jina.DecisionResponse? Type86 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Jina.Answers? Type87 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Jina.NoulAnswer? Type88 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Jina.ScoreAnswer? Type89 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Jina.DecisionResponseAnswersDiscriminator? Type90 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Jina.DecisionResponseAnswersDiscriminatorType? Type91 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Jina.DecisionUsage? Type92 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Jina.ELSERV2EmbeddingUsage? Type93 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Jina.EmbeddingResponse? Type94 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Jina.AnyOf<global::System.Collections.Generic.IList<global::Jina.SingleEmbeddingData>, global::System.Collections.Generic.IList<global::Jina.MultiEmbeddingData>, global::System.Collections.Generic.IList<global::System.Collections.Generic.Dictionary<string, double>>>? Type95 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Jina.SingleEmbeddingData>? Type96 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Jina.SingleEmbeddingData? Type97 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Jina.MultiEmbeddingData>? Type98 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Jina.MultiEmbeddingData? Type99 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::System.Collections.Generic.Dictionary<string, double>>? Type100 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Jina.AnyOf<global::Jina.EmbeddingUsage, global::Jina.ELSERV2EmbeddingUsage, global::Jina.BaseUsage>? Type101 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Jina.EmbeddingUsage? Type102 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Jina.EmbeddingsV2Request? Type103 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Jina.AnyOf<global::Jina.EmbeddingsV2RequestEmbeddingType?, global::System.Collections.Generic.IList<global::Jina.EmbeddingsV2RequestEmbeddingTypeItem>>? Type104 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Jina.EmbeddingsV2RequestEmbeddingType? Type105 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Jina.EmbeddingsV2RequestEmbeddingTypeItem>? Type106 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Jina.EmbeddingsV2RequestEmbeddingTypeItem? Type107 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Jina.EmbeddingsV2RequestModel? Type108 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Jina.EmbeddingsV3Request? Type109 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Jina.AnyOf<global::Jina.EmbeddingsV3RequestEmbeddingType?, global::System.Collections.Generic.IList<global::Jina.EmbeddingsV3RequestEmbeddingTypeItem>>? Type110 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Jina.EmbeddingsV3RequestEmbeddingType? Type111 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Jina.EmbeddingsV3RequestEmbeddingTypeItem>? Type112 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Jina.EmbeddingsV3RequestEmbeddingTypeItem? Type113 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Jina.EmbeddingsV3RequestTask? Type114 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Jina.EmbeddingsV4Request? Type115 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Jina.AnyOf<global::Jina.EmbeddingsV4RequestEmbeddingType?, global::System.Collections.Generic.IList<global::Jina.EmbeddingsV4RequestEmbeddingTypeItem>>? Type116 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Jina.EmbeddingsV4RequestEmbeddingType? Type117 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Jina.EmbeddingsV4RequestEmbeddingTypeItem>? Type118 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Jina.EmbeddingsV4RequestEmbeddingTypeItem? Type119 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Jina.EmbeddingsV4RequestTask? Type120 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Jina.EmbeddingsV5Request? Type121 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Jina.AnyOf<global::Jina.EmbeddingsV5RequestEmbeddingType?, global::System.Collections.Generic.IList<global::Jina.EmbeddingsV5RequestEmbeddingTypeItem>>? Type122 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Jina.EmbeddingsV5RequestEmbeddingType? Type123 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Jina.EmbeddingsV5RequestEmbeddingTypeItem>? Type124 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Jina.EmbeddingsV5RequestEmbeddingTypeItem? Type125 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Jina.VideoDoc? Type126 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Jina.AnyOf<string, global::Jina.TextDoc, global::Jina.ImageDoc, global::Jina.VideoDoc, global::Jina.AudioDoc, global::Jina.MergedContentGroup>>? Type127 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Jina.AnyOf<string, global::Jina.TextDoc, global::Jina.ImageDoc, global::Jina.VideoDoc, global::Jina.AudioDoc, global::Jina.MergedContentGroup>? Type128 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Jina.MergedContentGroup? Type129 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Jina.EmbeddingsV5RequestModel? Type130 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Jina.EmbeddingsV5RequestTask? Type131 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Jina.ErrorResponse? Type132 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Jina.FieldError>? Type133 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Jina.FieldError? Type134 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Jina.ImageURL? Type135 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Jina.JSONSchemaSpec? Type136 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Jina.AnyOf<global::Jina.TextDoc, global::Jina.ImageDoc, global::Jina.VideoDoc, global::Jina.AudioDoc>>? Type137 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Jina.AnyOf<global::Jina.TextDoc, global::Jina.ImageDoc, global::Jina.VideoDoc, global::Jina.AudioDoc>? Type138 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Jina.ModelDatacenter? Type139 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Jina.ModelInfo? Type140 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.DateTimeOffset? Type141 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Jina.ModelDatacenter>? Type142 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Jina.ModelPricing? Type143 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Jina.ModelListResponse? Type144 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Jina.ModelInfo>? Type145 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Jina.AnyOf<global::System.Collections.Generic.IList<string>, global::System.Collections.Generic.IList<global::System.Collections.Generic.IList<double>>>? Type146 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::System.Collections.Generic.IList<double>>? Type147 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<double>? Type148 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Jina.NoulCriteria? Type149 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Jina.OpenAIError? Type150 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Jina.OpenAIErrorResponse? Type151 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Jina.RerankerM0Request? Type152 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Jina.AnyOf<string, global::Jina.ImageDoc>? Type153 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Jina.RerankerV3Request? Type154 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Jina.RerankerV3RequestModel? Type155 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Jina.RerankingResponse? Type156 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Jina.RerankingResult>? Type157 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Jina.RerankingResult? Type158 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Jina.AnyOf<string, object, global::System.Collections.Generic.IList<object>>>? Type159 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Jina.AnyOf<string, global::System.Collections.Generic.IList<double>, global::System.Collections.Generic.Dictionary<string, double>>? Type160 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Jina.TextRerankerRequest? Type161 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Jina.TextRerankerRequestModel? Type162 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Jina.EmbeddingsV1EmbeddingsPostRequest? Type163 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Jina.EmbeddingsV1EmbeddingsPostRequestDiscriminator? Type164 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Jina.EmbeddingsV1EmbeddingsPostRequestDiscriminatorModel? Type165 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Jina.RerankV1RerankPostRequest? Type166 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Jina.RerankV1RerankPostRequestDiscriminator? Type167 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Jina.RerankV1RerankPostRequestDiscriminatorModel? Type168 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Jina.BatchStatus>? Type169 { get; set; }

        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<object>? ListType0 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Jina.ChatMessage>? ListType1 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Jina.AnyOf<string, global::System.Collections.Generic.List<string>>? ListType2 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<string>? ListType3 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Jina.AnyOf<string, global::System.Collections.Generic.List<global::Jina.ContentVariant2Item>>? ListType4 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Jina.ContentVariant2Item>? ListType5 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Jina.AnyOf<string, object, global::System.Collections.Generic.List<object>>? ListType6 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Jina.AnyOf<global::Jina.ClipV1RequestEmbeddingType?, global::System.Collections.Generic.List<global::Jina.ClipV1RequestEmbeddingTypeItem>>? ListType7 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Jina.ClipV1RequestEmbeddingTypeItem>? ListType8 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Jina.AnyOf<string, global::Jina.TextDoc, global::Jina.ImageDoc, global::Jina.PDFDoc, global::System.Collections.Generic.List<global::Jina.AnyOf<string, global::Jina.TextDoc, global::Jina.ImageDoc>>>? ListType9 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Jina.AnyOf<string, global::Jina.TextDoc, global::Jina.ImageDoc>>? ListType10 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Jina.AnyOf<global::Jina.ClipV2RequestEmbeddingType?, global::System.Collections.Generic.List<global::Jina.ClipV2RequestEmbeddingTypeItem>>? ListType11 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Jina.ClipV2RequestEmbeddingTypeItem>? ListType12 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Jina.AnyOf<global::Jina.CodeEmbeddings1500MRequestEmbeddingType?, global::System.Collections.Generic.List<global::Jina.CodeEmbeddings1500MRequestEmbeddingTypeItem>>? ListType13 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Jina.CodeEmbeddings1500MRequestEmbeddingTypeItem>? ListType14 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Jina.AnyOf<string, global::Jina.TextDoc, global::System.Collections.Generic.List<global::Jina.AnyOf<string, global::Jina.TextDoc>>>? ListType15 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Jina.AnyOf<string, global::Jina.TextDoc>>? ListType16 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Jina.AnyOf<global::Jina.CodeEmbeddings500MRequestEmbeddingType?, global::System.Collections.Generic.List<global::Jina.CodeEmbeddings500MRequestEmbeddingTypeItem>>? ListType17 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Jina.CodeEmbeddings500MRequestEmbeddingTypeItem>? ListType18 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Jina.AnyOf<global::Jina.ColbertV1RequestEmbeddingType?, global::System.Collections.Generic.List<global::Jina.ColbertV1RequestEmbeddingTypeItem>>? ListType19 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Jina.ColbertV1RequestEmbeddingTypeItem>? ListType20 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Jina.AnyOf<global::Jina.ColbertV2RequestEmbeddingType?, global::System.Collections.Generic.List<global::Jina.ColbertV2RequestEmbeddingTypeItem>>? ListType21 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Jina.ColbertV2RequestEmbeddingTypeItem>? ListType22 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Jina.AnyOf<global::System.Collections.Generic.List<global::Jina.SingleEmbeddingData>, global::System.Collections.Generic.List<global::Jina.MultiEmbeddingData>, global::System.Collections.Generic.List<global::System.Collections.Generic.Dictionary<string, double>>>? ListType23 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Jina.SingleEmbeddingData>? ListType24 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Jina.MultiEmbeddingData>? ListType25 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::System.Collections.Generic.Dictionary<string, double>>? ListType26 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Jina.AnyOf<global::Jina.EmbeddingsV2RequestEmbeddingType?, global::System.Collections.Generic.List<global::Jina.EmbeddingsV2RequestEmbeddingTypeItem>>? ListType27 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Jina.EmbeddingsV2RequestEmbeddingTypeItem>? ListType28 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Jina.AnyOf<global::Jina.EmbeddingsV3RequestEmbeddingType?, global::System.Collections.Generic.List<global::Jina.EmbeddingsV3RequestEmbeddingTypeItem>>? ListType29 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Jina.EmbeddingsV3RequestEmbeddingTypeItem>? ListType30 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Jina.AnyOf<global::Jina.EmbeddingsV4RequestEmbeddingType?, global::System.Collections.Generic.List<global::Jina.EmbeddingsV4RequestEmbeddingTypeItem>>? ListType31 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Jina.EmbeddingsV4RequestEmbeddingTypeItem>? ListType32 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Jina.AnyOf<global::Jina.EmbeddingsV5RequestEmbeddingType?, global::System.Collections.Generic.List<global::Jina.EmbeddingsV5RequestEmbeddingTypeItem>>? ListType33 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Jina.EmbeddingsV5RequestEmbeddingTypeItem>? ListType34 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Jina.AnyOf<string, global::Jina.TextDoc, global::Jina.ImageDoc, global::Jina.VideoDoc, global::Jina.AudioDoc, global::Jina.PDFDoc, global::System.Collections.Generic.List<global::Jina.AnyOf<string, global::Jina.TextDoc, global::Jina.ImageDoc, global::Jina.VideoDoc, global::Jina.AudioDoc, global::Jina.MergedContentGroup>>>? ListType35 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Jina.AnyOf<string, global::Jina.TextDoc, global::Jina.ImageDoc, global::Jina.VideoDoc, global::Jina.AudioDoc, global::Jina.MergedContentGroup>>? ListType36 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Jina.FieldError>? ListType37 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Jina.AnyOf<global::Jina.TextDoc, global::Jina.ImageDoc, global::Jina.VideoDoc, global::Jina.AudioDoc>>? ListType38 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Jina.ModelDatacenter>? ListType39 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Jina.ModelInfo>? ListType40 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Jina.AnyOf<global::System.Collections.Generic.List<string>, global::System.Collections.Generic.List<global::System.Collections.Generic.List<double>>>? ListType41 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::System.Collections.Generic.List<double>>? ListType42 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<double>? ListType43 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Jina.RerankingResult>? ListType44 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Jina.AnyOf<string, object, global::System.Collections.Generic.List<object>>>? ListType45 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Jina.AnyOf<string, global::System.Collections.Generic.List<double>, global::System.Collections.Generic.Dictionary<string, double>>? ListType46 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Jina.BatchStatus>? ListType47 { get; set; }
    }
}