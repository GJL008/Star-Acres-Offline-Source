using UnityEngine;

public sealed class LegacyParticleAnimator : MonoBehaviour
{
    private ParticleSystem System => GetComponent<LegacyParticleEmitter>().System;
    public Vector3 force { get => Center; set => SetForce(value, rndForce); }
    public Vector3 rndForce
    {
        get
        {
            var f = System.forceOverLifetime;
            return new Vector3(f.x.constantMax - f.x.constantMin, f.y.constantMax - f.y.constantMin, f.z.constantMax - f.z.constantMin) * 0.5f;
        }
        set => SetForce(Center, value);
    }

    public Color[] colorAnimation
    {
        get
        {
            var colors = System.colorOverLifetime;
            Gradient gradient = colors.color.gradient;
            var result = new Color[5];
            for (int i = 0; i < result.Length; i++)
                result[i] = gradient == null ? Color.white : gradient.Evaluate(i / 4f);
            return result;
        }
        set
        {
            var colors = System.colorOverLifetime;
            var gradient = new Gradient();
            var keys = new GradientColorKey[value.Length];
            var alpha = new GradientAlphaKey[value.Length];
            for (int i = 0; i < value.Length; i++)
            {
                float time = (float)i / (value.Length - 1);
                keys[i] = new GradientColorKey(value[i], time);
                alpha[i] = new GradientAlphaKey(value[i].a, time);
            }
            gradient.SetKeys(keys, alpha);
            colors.enabled = true;
            colors.color = new ParticleSystem.MinMaxGradient(gradient);
        }
    }

    private Vector3 Center
    {
        get
        {
            var f = System.forceOverLifetime;
            return new Vector3((f.x.constantMin + f.x.constantMax) * 0.5f, (f.y.constantMin + f.y.constantMax) * 0.5f, (f.z.constantMin + f.z.constantMax) * 0.5f);
        }
    }

    private void SetForce(Vector3 center, Vector3 spread)
    {
        var f = System.forceOverLifetime;
        f.enabled = true;
        f.x = new ParticleSystem.MinMaxCurve(center.x - spread.x, center.x + spread.x);
        f.y = new ParticleSystem.MinMaxCurve(center.y - spread.y, center.y + spread.y);
        f.z = new ParticleSystem.MinMaxCurve(center.z - spread.z, center.z + spread.z);
    }
}

