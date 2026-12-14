using System;
using System.Collections.Generic;
using UnityEngine;

namespace DotyArcade.Games.PizzaPier
{
    // The Arcade owns the two playback buses, mixer settings and pause handling.
    internal sealed class PierMusic : IDisposable
    {
        const string Folder = "PizzaPier/Audio/";
        readonly Dictionary<string, AudioClip> effects = new Dictionary<string, AudioClip>(StringComparer.Ordinal);

        public AudioClip Score { get; private set; }

        public PierMusic()
        {
            Score = Resources.Load<AudioClip>(Folder + "Quayside");
            foreach (var name in new[] { "bake", "serve", "combo", "build", "boost", "win", "dash", "collect", "miss" })
                effects.Add(name, Resources.Load<AudioClip>(Folder + name));
        }

        public AudioClip Effect(string name) =>
            name != null && effects.TryGetValue(name, out var clip) ? clip : null;

        public void Dispose()
        {
            // Imported clips are shared resources. The shell releases them after its scene handoff.
            Score = null;
            effects.Clear();
        }
    }
}
