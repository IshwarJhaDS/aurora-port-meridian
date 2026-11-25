using UnityEngine;

namespace PhewaValley
{
    public enum ValleyWeather { Clear, Cloudy, Rain, Fog }

    public class WeatherSystem
    {
        public float Rain { get; private set; }
        public float Wetness { get; private set; }
        public float Cloudiness { get; private set; }
        public float Fog { get; private set; }
        public float RainTarget { get; private set; }
        public float SecondsRemaining { get; private set; }
        public string Name => Fog > .35f ? "Mountain fog" : Rain > .25f ? "Rain" : Cloudiness > .55f ? "Cloudy" : "Clear skies";

        float targetCloudiness, targetFog, transitionRate = .02f;
        int cycle;

        public WeatherSystem(Progress progress)
        {
            Rain = Mathf.Clamp01(progress.rain);
            Wetness = Mathf.Clamp01(progress.wetness);
            RainTarget = Mathf.Clamp01(progress.rainTarget);
            targetCloudiness = RainTarget > .2f ? .82f : 0;
            SecondsRemaining = Mathf.Max(90, progress.weatherSeconds);
            RainTarget = 0;
        }

        public void SetWeather(ValleyWeather type, float transitionSeconds = 12f)
        {
            switch (type)
            {
                case ValleyWeather.Cloudy: RainTarget = 0; targetCloudiness = .76f; targetFog = .08f; break;
                case ValleyWeather.Rain: RainTarget = .9f; targetCloudiness = .92f; targetFog = .16f; break;
                case ValleyWeather.Fog: RainTarget = 0; targetCloudiness = .78f; targetFog = .85f; break;
                default: RainTarget = 0; targetCloudiness = .08f; targetFog = 0; break;
            }
            transitionRate = 1f / Mathf.Max(1f, transitionSeconds);
            SecondsRemaining = Mathf.Max(90f, transitionSeconds);
        }

        public void Tick(float dt, int day, float minutes)
        {
            SecondsRemaining -= dt;
            if (SecondsRemaining <= 0) ChooseNext(day, minutes);
            Rain = Mathf.MoveTowards(Rain, RainTarget, dt * transitionRate);
            Cloudiness = Mathf.MoveTowards(Cloudiness, targetCloudiness, dt * transitionRate);
            Fog = Mathf.MoveTowards(Fog, targetFog, dt * transitionRate);
            Wetness = Mathf.Clamp01(Wetness + (Rain * .3f - (1f - Rain) * .075f) * dt);
        }

        void ChooseNext(int day, float minutes)
        {
            var random = new SeededRandom(World.Hash(day, ++cycle, Mathf.FloorToInt(minutes)));
            float condition = random.Next();
            SetWeather(condition < .48f ? ValleyWeather.Clear
                : condition < .7f ? ValleyWeather.Cloudy
                : condition < .91f ? ValleyWeather.Rain
                : ValleyWeather.Fog, 24f);
            SecondsRemaining = random.Range(90f, 180f);
        }
    }
}
