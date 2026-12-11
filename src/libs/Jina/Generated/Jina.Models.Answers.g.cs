#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace Jina
{
    /// <summary>
    ///
    /// </summary>
    public readonly partial struct Answers : global::System.IEquatable<Answers>
    {
        /// <summary>
        ///
        /// </summary>
        public global::Jina.DecisionResponseAnswersDiscriminatorType? Type { get; }

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Jina.ChoiceAnswer? Choice { get; init; }
#else
        public global::Jina.ChoiceAnswer? Choice { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Choice))]
#endif
        public bool IsChoice => Choice != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickChoice(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Jina.ChoiceAnswer? value)
        {
            value = Choice;
            return IsChoice;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Jina.ChoiceAnswer PickChoice() => Choice is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Choice' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Jina.NoulAnswer? Noul { get; init; }
#else
        public global::Jina.NoulAnswer? Noul { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Noul))]
#endif
        public bool IsNoul => Noul != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickNoul(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Jina.NoulAnswer? value)
        {
            value = Noul;
            return IsNoul;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Jina.NoulAnswer PickNoul() => Noul is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Noul' but the value was {ToString()}.");

        /// <summary>
        /// `score` is the expected level; `legend` and `probabilities` are keyed by level.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Jina.ScoreAnswer? Score { get; init; }
#else
        public global::Jina.ScoreAnswer? Score { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Score))]
#endif
        public bool IsScore => Score != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickScore(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Jina.ScoreAnswer? value)
        {
            value = Score;
            return IsScore;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Jina.ScoreAnswer PickScore() => Score is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Score' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator Answers(global::Jina.ChoiceAnswer value) => new Answers((global::Jina.ChoiceAnswer?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Jina.ChoiceAnswer?(Answers @this) => @this.Choice;

        /// <summary>
        ///
        /// </summary>
        public Answers(global::Jina.ChoiceAnswer? value)
        {
            Choice = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Answers FromChoice(global::Jina.ChoiceAnswer? value) => new Answers(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Answers(global::Jina.NoulAnswer value) => new Answers((global::Jina.NoulAnswer?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Jina.NoulAnswer?(Answers @this) => @this.Noul;

        /// <summary>
        ///
        /// </summary>
        public Answers(global::Jina.NoulAnswer? value)
        {
            Noul = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Answers FromNoul(global::Jina.NoulAnswer? value) => new Answers(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Answers(global::Jina.ScoreAnswer value) => new Answers((global::Jina.ScoreAnswer?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Jina.ScoreAnswer?(Answers @this) => @this.Score;

        /// <summary>
        ///
        /// </summary>
        public Answers(global::Jina.ScoreAnswer? value)
        {
            Score = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Answers FromScore(global::Jina.ScoreAnswer? value) => new Answers(value);

        /// <summary>
        ///
        /// </summary>
        public Answers(
            global::Jina.DecisionResponseAnswersDiscriminatorType? type,
            global::Jina.ChoiceAnswer? choice,
            global::Jina.NoulAnswer? noul,
            global::Jina.ScoreAnswer? score
            )
        {
            Type = type;

            Choice = choice;
            Noul = noul;
            Score = score;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            Score as object ??
            Noul as object ??
            Choice as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            Choice?.ToString() ??
            Noul?.ToString() ??
            Score?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsChoice && !IsNoul && !IsScore || !IsChoice && IsNoul && !IsScore || !IsChoice && !IsNoul && IsScore;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::Jina.ChoiceAnswer, TResult>? choice = null,
            global::System.Func<global::Jina.NoulAnswer, TResult>? noul = null,
            global::System.Func<global::Jina.ScoreAnswer, TResult>? score = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Choice is { } __value0 && choice != null)
            {
                return choice(__value0);
            }
            else if (Noul is { } __value1 && noul != null)
            {
                return noul(__value1);
            }
            else if (Score is { } __value2 && score != null)
            {
                return score(__value2);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::Jina.ChoiceAnswer>? choice = null,

            global::System.Action<global::Jina.NoulAnswer>? noul = null,

            global::System.Action<global::Jina.ScoreAnswer>? score = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Choice is { } __value0)
            {
                choice?.Invoke(__value0);
            }
            else if (Noul is { } __value1)
            {
                noul?.Invoke(__value1);
            }
            else if (Score is { } __value2)
            {
                score?.Invoke(__value2);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::Jina.ChoiceAnswer>? choice = null,
            global::System.Action<global::Jina.NoulAnswer>? noul = null,
            global::System.Action<global::Jina.ScoreAnswer>? score = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Choice is { } __value0)
            {
                choice?.Invoke(__value0);
            }
            else if (Noul is { } __value1)
            {
                noul?.Invoke(__value1);
            }
            else if (Score is { } __value2)
            {
                score?.Invoke(__value2);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public override int GetHashCode()
        {
            var fields = new object?[]
            {
                Choice,
                typeof(global::Jina.ChoiceAnswer),
                Noul,
                typeof(global::Jina.NoulAnswer),
                Score,
                typeof(global::Jina.ScoreAnswer),
            };
            const int offset = unchecked((int)2166136261);
            const int prime = 16777619;
            static int HashCodeAggregator(int hashCode, object? value) => value == null
                ? (hashCode ^ 0) * prime
                : (hashCode ^ value.GetHashCode()) * prime;

            return global::System.Linq.Enumerable.Aggregate(fields, offset, HashCodeAggregator);
        }

        /// <summary>
        ///
        /// </summary>
        public bool Equals(Answers other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::Jina.ChoiceAnswer?>.Default.Equals(Choice, other.Choice) &&
                global::System.Collections.Generic.EqualityComparer<global::Jina.NoulAnswer?>.Default.Equals(Noul, other.Noul) &&
                global::System.Collections.Generic.EqualityComparer<global::Jina.ScoreAnswer?>.Default.Equals(Score, other.Score)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(Answers obj1, Answers obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<Answers>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(Answers obj1, Answers obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is Answers o && Equals(o);
        }
    }
}
