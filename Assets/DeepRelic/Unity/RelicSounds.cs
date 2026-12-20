using UnityEngine;

namespace DeepRelic
{
    // Stock effects are original short sounds. Music is silent unless supplied by the project owner.
    public sealed class RelicSounds : MonoBehaviour
    {
        private readonly AudioClip[] clips = new AudioClip[10];
        private readonly bool[] generated = new bool[10];
        private AudioSource source;

        private void Awake()
        {
            source = gameObject.AddComponent<AudioSource>();
            source.playOnAwake = false;
            source.spatialBlend = 0;
            AudioClip supplied = Resources.Load<AudioClip>("DeepRelic/Music/Theme");
            if (supplied)
            {
                AudioSource music = gameObject.AddComponent<AudioSource>();
                music.clip = supplied;
                music.loop = true;
                music.volume = 0.4f;
                music.Play();
            }
            for (int i = 1; i < clips.Length; i++)
            {
                clips[i] = Resources.Load<AudioClip>("DeepRelic/FX/" + i);
                if (clips[i]) continue;
                generated[i] = true;
                clips[i] = CreateEffect(i);
            }
        }

        public void Play(int id)
        {
            if (id > 0 && id < clips.Length) source.PlayOneShot(clips[id], id == 3 ? 0.24f : 0.43f);
        }

        private static AudioClip CreateEffect(int id)
        {
            const int rate = 22050;
            int length = id == 6 ? 8600 : id == 3 ? 1750 : 4150;
            float[] samples = new float[length];
            float phase = 0, filtered = 0;
            System.Random random = new System.Random(id);
            for (int i = 0; i < length; i++)
            {
                float t = i / (float)length;
                float decay = (1 - t) * (1 - t);
                float attack = Mathf.Min(1, i / 55f);
                float hz = id == 1 ? 470 : id == 2 ? 670 : id == 3 ? 805 : id == 4 ? 125 :
                    id == 5 ? 880 : id == 6 ? 1200 : id == 7 ? 270 : id == 8 ? 109 : 1570;
                bool bright = id == 5 || id == 6 || id == 9;
                float air = bright ? 0.07f : id == 2 || id == 3 ? 0.22f : id == 4 ? 0.48f : 0.82f;
                filtered += (0.19f + decay * 0.5f) * ((float)random.NextDouble() * 2 - 1 - filtered);
                phase += 6.283185f * hz / rate * (bright ? 1 + t * 0.21f : 0.35f + decay);
                float core = 0.62f * Mathf.Sin(phase) + 0.28f * Mathf.Sin(phase * 2.08f);
                samples[i] = attack * decay * (air * filtered + (1 - air) * core);
            }
            AudioClip clip = AudioClip.Create("Relic FX " + id, length, 1, rate, false);
            clip.SetData(samples, 0);
            return clip;
        }

        private void OnDestroy()
        {
            for (int i = 1; i < clips.Length; i++) if (generated[i]) Destroy(clips[i]);
        }
    }
}
