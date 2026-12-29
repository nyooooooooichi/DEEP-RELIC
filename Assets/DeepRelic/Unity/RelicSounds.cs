using System;
using UnityEngine;

namespace DeepRelic
{
    // Independent SFX bus. RelicMusic owns the background score.
    public sealed class RelicSounds : MonoBehaviour
    {
        [Serializable] private sealed class Take { public int start, length; }
        [Serializable] private sealed class Entry
        {
            public int id, priority;
            public float gain, gap, pitch;
            public Take[] takes;
        }
        [Serializable] private sealed class Catalog { public int sampleRate; public Entry[] sounds; }
        private sealed class Voice
        {
            public AudioSource source;
            public int priority;
            public float started, level;
            public bool ducked;
        }
        private const int MaxSounds = 80;
        private float accentUntil;
        private float effects = 1;
        private readonly AudioClip[][] clips = new AudioClip[MaxSounds][];
        private readonly Entry[] entries = new Entry[MaxSounds];
        private readonly int[] lastTake = new int[MaxSounds];
        private readonly float[] next = new float[MaxSounds];
        private readonly Voice[] voices = new Voice[10];
        private readonly System.Random random = new System.Random();
        private readonly System.Collections.Generic.List<AudioClip> generated = new System.Collections.Generic.List<AudioClip>();

        private void Awake()
        {
            for (int i = 0; i < voices.Length; i++)
            {
                AudioSource source = gameObject.AddComponent<AudioSource>();
                source.playOnAwake = false;
                source.spatialBlend = 0;
                voices[i] = new Voice { source = source };
            }
            TextAsset json = Resources.Load<TextAsset>("DeepRelic/FX/Catalog");
            AudioClip bank = Resources.Load<AudioClip>("DeepRelic/FX/Bank");
            if (!json || !bank) { Debug.LogWarning("DEEP RELIC: SFX bank unavailable"); return; }
            Catalog catalog = JsonUtility.FromJson<Catalog>(json.text);
            if (catalog == null || catalog.sounds == null || bank.channels != 1 || bank.frequency != catalog.sampleRate)
            { Debug.LogWarning("DEEP RELIC: SFX bank format mismatch"); return; }
            foreach (Entry entry in catalog.sounds)
            {
                int id = entry.id;
                if (id <= 0 || id >= MaxSounds || entry.takes == null || entry.takes.Length == 0) continue;
                entries[id] = entry;
                lastTake[id] = -1;
                AudioClip replacement = Resources.Load<AudioClip>("DeepRelic/FX/" + id);
                if (replacement) { clips[id] = new[] { replacement }; continue; }
                clips[id] = new AudioClip[entry.takes.Length];
                for (int k = 0; k < entry.takes.Length; k++)
                {
                    Take take = entry.takes[k];
                    if (take.start < 0 || take.length < 1 || take.start > bank.samples - take.length) continue;
                    var samples = new float[take.length];
                    if (!bank.GetData(samples, take.start)) continue;
                    AudioClip clip = AudioClip.Create("Relic FX " + id + "." + k, take.length, 1, bank.frequency, false);
                    clip.SetData(samples, 0);
                    clips[id][k] = clip;
                    generated.Add(clip);
                }
            }
        }

        public void Drain(Expedition model)
        {
            float level = model.EffectsVolume();
            if (level != effects)
            {
                effects = level;
                foreach (Voice voice in voices)
                    if (voice.source.isPlaying) voice.source.volume = voice.level * effects;
            }
            if (!model.save.sound)
            {
                foreach (Voice voice in voices) if (voice.source.isPlaying) voice.source.Stop();
            }
            else
            {
                // Important feedback gets a voice before repetitive contact sounds.
                for (int priority = 7; priority >= 1; priority--)
                    for (int i = 0; i < model.soundCount; i++)
                    {
                        int id = model.soundQueue[i];
                        if (id > 0 && id < MaxSounds && entries[id] != null && entries[id].priority == priority) Play(id);
                    }
            }
            model.ClearSounds();
        }

        public void Play(int id)
        {
            if (id <= 0 || id >= MaxSounds || entries[id] == null || clips[id] == null) return;
            Entry entry = entries[id];
            float now = Time.realtimeSinceStartup;
            if (now < next[id]) return;
            Voice chosen = null;
            int active = 0;
            foreach (Voice voice in voices)
            {
                if (!voice.source.isPlaying) { if (chosen == null || chosen.source.isPlaying) chosen = voice; continue; }
                active++;
                if (voice.priority >= entry.priority) continue;
                if (chosen == null || (chosen.source.isPlaying && (voice.priority < chosen.priority ||
                    (voice.priority == chosen.priority && voice.started < chosen.started)))) chosen = voice;
            }
            if (chosen == null) return;
            if (active >= 6 && entry.priority <= 1) return;
            int n = clips[id].Length;
            int k = random.Next(n);
            if (n > 1 && k == lastTake[id]) k = (k + 1) % n;
            AudioClip effect = clips[id][k];
            if (!effect) return;
            lastTake[id] = k;
            next[id] = now + entry.gap;
            chosen.source.Stop();
            chosen.source.clip = effect;
            chosen.source.pitch = 1 + ((float)random.NextDouble() * 2 - 1) * entry.pitch;
            if (entry.priority >= 6)
            {
                accentUntil = now + .22f;
                foreach (Voice voice in voices)
                    if (voice.priority <= 3 && voice.source.isPlaying && !voice.ducked)
                    {
                        voice.ducked = true;
                        voice.level *= .40f;
                        voice.source.volume = voice.level * effects;
                    }
            }
            float bed = now < accentUntil && entry.priority <= 3 ? .40f : 1;
            float crowd = entry.priority >= 6 ? .085f : entry.priority >= 4 ? .17f : .31f;
            chosen.ducked = false;
            chosen.level = entry.gain * .73f * bed / Mathf.Sqrt(1 + active * crowd);
            chosen.source.volume = chosen.level * effects;
            chosen.source.panStereo = entry.priority <= 3 ? ((float)random.NextDouble() * 2 - 1) * 0.13f : 0;
            chosen.priority = entry.priority;
            chosen.started = now;
            chosen.source.Play();
        }

        private void OnDestroy()
        {
            foreach (AudioClip clip in generated) Destroy(clip);
        }
    }
}
