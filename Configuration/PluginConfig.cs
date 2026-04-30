using IPA.Config.Stores.Attributes;
using System.Collections.Generic;

namespace RememberJumpDistance.Configuration;

public class PluginConfig
{
    public virtual float DefaultOffset { get; set; } = 0.0f;

    [UseConverter]
    public virtual Dictionary<string, float> BeatmapOffsets { get; set; } = new Dictionary<string, float>();

    public void SetOffset(string beatmapKey, float offset)
    {
        Dictionary<string, float> offsets = new Dictionary<string, float>(BeatmapOffsets);

        if (System.Math.Abs(offset - DefaultOffset) < 0.001f)
        {
            offsets.Remove(beatmapKey);
        }
        else
        {
            offsets[beatmapKey] = offset;
        }

        BeatmapOffsets = offsets;
    }

    public float GetOffset(string beatmapKey)
    {
        return BeatmapOffsets != null && BeatmapOffsets.TryGetValue(beatmapKey, out float offset) ? offset : DefaultOffset;
    }
}
