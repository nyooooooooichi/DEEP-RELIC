using UnityEngine;

namespace DeepRelic
{
    // Two streaming voices allow the current song to continue until its replacement is ready.
    public sealed class RelicMusic : MonoBehaviour
    {
        private readonly AudioSource[] voices = new AudioSource[2];
        private int current;
        private string playing = "", loading = "";
        private ResourceRequest request;
        private float retryAt;
        private bool suspended;

        private void Awake()
        {
            for (int i = 0; i < voices.Length; i++)
            {
                voices[i] = gameObject.AddComponent<AudioSource>();
                voices[i].playOnAwake = false;
                voices[i].loop = true;
                voices[i].spatialBlend = 0;
                voices[i].volume = 0;
            }
        }

        public void Sync(Expedition game)
        {
            if (suspended) return;
            string wanted = game.MusicTrack();
            if (request != null && request.isDone)
            {
                AudioClip clip = request.asset as AudioClip;
                request = null;
                if (loading == wanted && wanted != playing && clip)
                {
                    current = 1 - current;
                    AudioSource next = voices[current];
                    next.Stop();
                    next.clip = clip;
                    next.volume = 0;
                    next.Play();
                    playing = wanted;
                }
                else if (!clip) retryAt = Time.unscaledTime + 8;
            }
            if (wanted.Length > 0 && wanted != playing && request == null && Time.unscaledTime >= retryAt)
            {
                loading = wanted;
                request = Resources.LoadAsync<AudioClip>("DeepRelic/Music/" + wanted);
            }
            if (wanted.Length == 0) playing = "";
            for (int i = 0; i < voices.Length; i++)
            {
                AudioSource voice = voices[i];
                bool audible = i == current && playing.Length > 0;
                float target = audible ? game.MusicVolume() : 0;
                voice.volume = Mathf.MoveTowards(voice.volume, target, Time.unscaledDeltaTime * (wanted.Length == 0 ? 2f : 0.36f));
                if (!audible && voice.volume == 0 && voice.clip)
                {
                    voice.Stop();
                    voice.clip = null;
                }
            }
        }

        private void OnApplicationPause(bool paused)
        {
            suspended = paused;
            foreach (AudioSource voice in voices)
            {
                if (!voice || !voice.clip) continue;
                if (paused) voice.Pause();
                else voice.UnPause();
            }
        }
    }
}
