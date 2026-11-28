using System;
using System.Collections.Generic;
using System.Linq;
using NotiGlow.Models;

namespace NotiGlow.Core.Helpers
{
    /// <summary>
    /// Assigns supported GlowStyle animations randomly and evenly across newly detected applications
    /// while never altering existing or manually configured profiles.
    /// </summary>
    public static class GlowStyleDistributor
    {
        public static readonly IReadOnlyList<GlowStyle> SupportedStyles = new[]
        {
            GlowStyle.Pulse,
            GlowStyle.Sweep,
            GlowStyle.Ambient,
            GlowStyle.Comet,
            GlowStyle.Ripple
        };

        /// <summary>
        /// Assigns a balanced random style from <see cref="SupportedStyles"/> to each profile in
        /// <paramref name="newProfiles"/>, taking into account the current style distribution in
        /// <paramref name="existingProfiles"/> so styles remain evenly spread.
        /// </summary>
        public static void AssignBalancedStyles(
            IEnumerable<AppProfile> existingProfiles,
            IReadOnlyList<AppProfile> newProfiles,
            Random? random = null)
        {
            if (newProfiles == null || newProfiles.Count == 0)
            {
                return;
            }

            var rng = random ?? Random.Shared;
            var counts = new Dictionary<GlowStyle, int>(SupportedStyles.Count);
            foreach (var style in SupportedStyles)
            {
                counts[style] = 0;
            }

            if (existingProfiles != null)
            {
                foreach (var existing in existingProfiles)
                {
                    if (existing != null && counts.ContainsKey(existing.Style))
                    {
                        counts[existing.Style]++;
                    }
                }
            }

            var leastUsed = new List<GlowStyle>(SupportedStyles.Count);
            foreach (var profile in newProfiles)
            {
                if (profile == null) continue;

                int minCount = int.MaxValue;
                foreach (var kv in counts)
                {
                    if (kv.Value < minCount)
                    {
                        minCount = kv.Value;
                    }
                }

                leastUsed.Clear();
                foreach (var style in SupportedStyles)
                {
                    if (counts[style] == minCount)
                    {
                        leastUsed.Add(style);
                    }
                }

                GlowStyle chosen = leastUsed[rng.Next(leastUsed.Count)];
                profile.Style = chosen;
                counts[chosen]++;
            }
        }
    }
}
