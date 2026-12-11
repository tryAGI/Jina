#nullable enable

namespace Jina
{
    public partial interface IDecisionModelsClient
    {
        /// <summary>
        /// Decisions<br/>
        /// Answer named `choice`, `noul` (yes/no) and `score` questions about one state, with a probability for every option.
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Jina.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Jina.DecisionResponse> DecisionsAsync(

            global::Jina.DecisionRequest request,
            global::Jina.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Decisions<br/>
        /// Answer named `choice`, `noul` (yes/no) and `score` questions about one state, with a probability for every option.
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Jina.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Jina.AutoSDKHttpResponse<global::Jina.DecisionResponse>> DecisionsAsResponseAsync(

            global::Jina.DecisionRequest request,
            global::Jina.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Decisions<br/>
        /// Answer named `choice`, `noul` (yes/no) and `score` questions about one state, with a probability for every option.
        /// </summary>
        /// <param name="model">
        /// The model to use.
        /// </param>
        /// <param name="questions"></param>
        /// <param name="state"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::Jina.DecisionResponse> DecisionsAsync(
            object questions,
            global::Jina.AnyOf<string, object, global::System.Collections.Generic.IList<object>> state,
            string model = "jina-decision-v1",
            global::Jina.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}