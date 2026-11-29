using UnityEngine;
using UnityEngine.Sprites;
using UnityEngine.UI;

namespace MoodieLand
{
    internal sealed class CloudyCoveWeather
    {
        static readonly int StormAmount = Shader.PropertyToID("_StormAmount");
        static readonly int RainAmount = Shader.PropertyToID("_RainAmount");
        static readonly int StormAge = Shader.PropertyToID("_StormAge");
        static readonly int Clearing = Shader.PropertyToID("_Clearing");
        static readonly int DistantGlow = Shader.PropertyToID("_DistantGlow");
        static readonly int SpriteBounds = Shader.PropertyToID("_SpriteBounds");

        readonly GameObject owner;
        readonly Image background;
        Material originalMaterial;
        Material weatherMaterial;
        AudioSource thunder;
        AudioSource rain;
        float startedAt;
        float thunderStartedAt;
        float nextThunderAt;
        float amount;
        bool active;
        bool clearing;

        float Age => Time.unscaledTime - startedAt;
        public bool HasRumbled => Age >= 2.15f;
        public bool HasCleared => !active;

        public CloudyCoveWeather(GameObject owner, Image background)
        {
            this.owner = owner;
            this.background = background;
        }

        public void Begin()
        {
            var shader = Resources.Load<Shader>("CloudyCoveWeather");
            if (background != null && background.sprite != null && shader != null && shader.isSupported)
            {
                originalMaterial = background.material;
                weatherMaterial = new Material(shader);
                weatherMaterial.SetVector(SpriteBounds, DataUtility.GetOuterUV(background.sprite));
                background.material = weatherMaterial;
            }

            thunder = StartAmbience("cloudy cove thunder", false);
            rain = StartAmbience("cloudy cove light rain", true);
            startedAt = Time.unscaledTime;
            thunderStartedAt = 0f;
            nextThunderAt = Random.Range(7f, 10f);
            active = true;
        }

        AudioSource StartAmbience(string clipName, bool loop)
        {
            var clip = Resources.Load<AudioClip>("Audio/" + clipName);
            if (clip == null) return null;

            var source = owner.AddComponent<AudioSource>();
            source.clip = clip;
            source.playOnAwake = false;
            source.loop = loop;
            source.spatialBlend = 0f;
            source.volume = 0f;
            source.Play();
            return source;
        }

        public void Clear() => clearing = true;

        public void Tick()
        {
            if (!active) return;

            amount = Mathf.MoveTowards(amount, clearing ? 0f : 1f,
                Time.unscaledDeltaTime / (clearing ? 2.25f : 1.55f));
            float cloudStrength = Mathf.SmoothStep(0f, 1f, amount);
            float rainStrength = EaseBetween(0.24f, 0.93f, amount);
            float age = Age;

            if (weatherMaterial != null)
            {
                float glow = clearing ? 0f :
                    EaseBetween(0.94f, 1.18f, age) * (1f - EaseBetween(1.22f, 1.58f, age));
                weatherMaterial.SetFloat(StormAmount, cloudStrength);
                weatherMaterial.SetFloat(RainAmount, rainStrength * EaseBetween(0.65f, 1.8f, age));
                weatherMaterial.SetFloat(StormAge, age);
                weatherMaterial.SetFloat(Clearing, clearing ? 1f : 0f);
                weatherMaterial.SetFloat(DistantGlow, glow);
            }

            var audio = AudioManager.I;
            float musicVolume = audio != null ? audio.musicVolume : 0.35f;
            audio?.SetBackgroundMusicGain(1f - (clearing ? rainStrength : EaseBetween(0f, 0.92f, age)));
            TickThunder(age, musicVolume, clearing ? rainStrength : 1f);
            if (rain != null)
                rain.volume = musicVolume * 0.78f * rainStrength * EaseBetween(1.9f, 4.0f, age);

            if (clearing && amount == 0f) End();
        }

        void TickThunder(float age, float musicVolume, float weatherGain)
        {
            if (thunder == null) return;

            if (!clearing && age >= nextThunderAt)
            {
                thunderStartedAt = age;
                nextThunderAt = age + Random.Range(7f, 10f);
                thunder.volume = 0f;
                thunder.Play();
            }

            float thunderAge = age - thunderStartedAt;
            if (thunderAge >= 4.4f)
            {
                if (thunder.isPlaying) thunder.Stop();
                return;
            }

            thunder.volume = musicVolume * 0.4f * weatherGain
                * EaseBetween(0f, 0.85f, thunderAge) * (1f - EaseBetween(2.65f, 4.4f, thunderAge));
        }

        static float EaseBetween(float start, float end, float value) =>
            Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(start, end, value));

        public void End()
        {
            if (!active) return;

            active = false;
            AudioManager.I?.SetBackgroundMusicGain(1f);
            if (thunder != null) thunder.Stop();
            if (rain != null) rain.Stop();
            if (background != null && weatherMaterial != null) background.material = originalMaterial;
            if (weatherMaterial != null) Object.Destroy(weatherMaterial);
        }
    }
}
