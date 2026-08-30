namespace ElBruno.QwenTTS.Pipeline;

/// <summary>
/// Optional sampling configuration for speech synthesis. Assigned to
/// <see cref="TtsPipeline.SamplingOptions"/> to override the model defaults
/// (temperature 0.9, top-k 50, top-p 1.0, repetition penalty 1.05).
/// A non-null <see cref="Seed"/> makes the prosody deterministic: the same text always
/// produces the same audio, so an episode keeps a stable, reproducible voice instead of
/// re-rolling the emotional contour on every run.
/// </summary>
public sealed class QwenSamplingOptions
{
    /// <summary>Sampling temperature for the talker LM and the code predictor.
    /// Lower values favor the most probable (calmer, more neutral) prosody.</summary>
    public float Temperature { get; init; } = 0.9f;

    /// <summary>Top-k for the talker LM (model default 50).</summary>
    public int TopK { get; init; } = 50;

    /// <summary>Top-p (nucleus) for the talker LM (model default 1.0).</summary>
    public float TopP { get; init; } = 1.0f;

    /// <summary>Repetition penalty (model default 1.05).</summary>
    public float RepetitionPenalty { get; init; } = 1.05f;

    /// <summary>When set, seeds the sampler per synthesis (combined with the text hash)
    /// so the prosody is deterministic and reproducible across runs.</summary>
    public int? Seed { get; init; }
}
