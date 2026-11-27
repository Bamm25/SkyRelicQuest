using System;
using System.Collections;
using UnityEngine;

namespace SkyRelicQuest
{
    /// <summary>
    /// Easing functions and burst particle/scale feedback helpers (no external dependencies).
    /// </summary>
    public static class SimpleJuice
    {
        public static float EaseOutCubic(float t)
        {
            float u = 1f - Mathf.Clamp01(t);
            return 1f - u * u * u;
        }

        public static float EaseOutBack(float t)
        {
            const float c1 = 1.70158f;
            const float c3 = c1 + 1f;
            float x = Mathf.Clamp01(t) - 1f;
            return 1f + c3 * x * x * x + c1 * x * x;
        }

        public static IEnumerator Tween(float duration, Action<float> apply, Func<float, float> ease, bool unscaled = true)
        {
            if (duration <= 0.0001f)
            {
                apply?.Invoke(1f);
                yield break;
            }

            float t = 0f;
            while (t < 1f)
            {
                float dt = unscaled ? Time.unscaledDeltaTime : Time.deltaTime;
                t += dt / duration;
                apply?.Invoke(ease(Mathf.Clamp01(t)));
                yield return null;
            }

            apply?.Invoke(1f);
        }

        public static IEnumerator PunchScale(Transform target, Vector3 baselineScale, float peakMultiplier = 1.24f, float duration = 0.18f)
        {
            if (target == null) yield break;

            float half = duration * 0.45f;
            yield return Tween(half, v =>
            {
                if (target != null) target.localScale = Vector3.LerpUnclamped(baselineScale, baselineScale * peakMultiplier, v);
            }, EaseOutBack, false);

            yield return Tween(duration - half, v =>
            {
                if (target != null) target.localScale = Vector3.LerpUnclamped(baselineScale * peakMultiplier, baselineScale, v);
            }, EaseOutCubic, false);

            if (target != null) target.localScale = baselineScale;
        }

        public static void SpawnBurst(Vector3 position, Color color, int count = 14, float speed = 4.5f, float size = 0.16f)
        {
            var go = new GameObject("VFX_Burst");
            go.transform.position = position;

            var ps = go.AddComponent<ParticleSystem>();
            ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            var main = ps.main;
            main.playOnAwake = false;
            main.duration = 0.5f;
            main.loop = false;
            main.startLifetime = new ParticleSystem.MinMaxCurve(0.35f, 0.65f);
            main.startSpeed = new ParticleSystem.MinMaxCurve(speed * 0.5f, speed);
            main.startSize = new ParticleSystem.MinMaxCurve(size * 0.6f, size * 1.3f);
            main.startColor = color;
            main.gravityModifier = 0.8f;
            main.stopAction = ParticleSystemStopAction.Destroy;

            var emission = ps.emission;
            emission.enabled = true;
            emission.rateOverTime = 0f;
            emission.SetBursts(new[] { new ParticleSystem.Burst(0f, (short)count) });

            var shape = ps.shape;
            shape.enabled = true;
            shape.shapeType = ParticleSystemShapeType.Sphere;
            shape.radius = 0.25f;

            var renderer = go.GetComponent<ParticleSystemRenderer>();
            if (renderer != null)
            {
                Shader urpParticle = Shader.Find("Universal Render Pipeline/Particles/Unlit");
                if (urpParticle == null) urpParticle = Shader.Find("Universal Render Pipeline/Unlit");
                if (urpParticle != null)
                {
                    var mat = new Material(urpParticle);
                    mat.SetColor("_BaseColor", color);
                    renderer.sharedMaterial = mat;
                }
            }

            ps.Play();
            UnityEngine.Object.Destroy(go, 1.5f);
        }
    }
}
