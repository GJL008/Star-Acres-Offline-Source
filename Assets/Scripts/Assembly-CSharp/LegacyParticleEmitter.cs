using UnityEngine;

public sealed class LegacyParticleEmitter : MonoBehaviour
{
    [SerializeField] private float original_minSize, original_maxSize, original_minEnergy, original_maxEnergy;
    [SerializeField] private float original_minEmission, original_maxEmission;
    [SerializeField] private float original_angularVelocity, original_rndAngularVelocity, original_emitterVelocityScale;
    [SerializeField] private Vector3 original_localVelocity, original_worldVelocity, original_rndVelocity, original_m_Ellipsoid;
    [SerializeField] private Vector3 original_force, original_rndForce;
    [SerializeField] private bool original_worldSpace, original_oneShot, original_emit, original_rndRotation;
    [SerializeField] private Material original_material;
    [SerializeField] private int original_sortingLayer, original_sortingOrder, original_renderMode;
    [SerializeField] private float original_lengthScale, original_velocityScale;
    [SerializeField] private uint[] original_colors;
    private ParticleSystem system;

    internal ParticleSystem System
    {
        get
        {
            if (system == null) Initialize();
            return system;
        }
    }

    private void Awake() => Initialize();

    private void Initialize()
    {
        if (system != null) return;
        system = GetComponent<ParticleSystem>();
        if (system != null) return;
        system = gameObject.AddComponent<ParticleSystem>();
        system.Stop(false, ParticleSystemStopBehavior.StopEmittingAndClear);
        var main = system.main;
        main.startSpeed = 0;
        main.playOnAwake = original_emit;
        main.loop = !original_oneShot;
        main.duration = Mathf.Max(0.01f, original_maxEnergy);
        main.simulationSpace = original_worldSpace ? ParticleSystemSimulationSpace.World : ParticleSystemSimulationSpace.Local;
        main.startRotation = new ParticleSystem.MinMaxCurve(0, original_rndRotation ? Mathf.PI * 2 : 0);
        Size(original_minSize, original_maxSize);
        Lifetime(original_minEnergy, original_maxEnergy);
        var emission = system.emission;
        emission.enabled = original_emit;
        if (original_oneShot)
        {
            emission.rateOverTime = 0;
            emission.SetBursts(new[] { new ParticleSystem.Burst(0, new ParticleSystem.MinMaxCurve(original_minEmission, original_maxEmission)) });
        }
        else Rate(original_minEmission, original_maxEmission);
        var shape = system.shape;
        shape.enabled = original_m_Ellipsoid.sqrMagnitude > 0;
        shape.shapeType = ParticleSystemShapeType.Sphere;
        shape.scale = original_m_Ellipsoid;
        SetVelocity(original_localVelocity + original_worldVelocity, main.simulationSpace);
        rndVelocity = original_rndVelocity;
        angularVelocity = original_angularVelocity;
        rndAngularVelocity = original_rndAngularVelocity;
        emitterVelocityScale = original_emitterVelocityScale;
        var renderer = GetComponent<ParticleSystemRenderer>();
        renderer.sharedMaterial = original_material;
        renderer.sortingLayerID = original_sortingLayer;
        renderer.sortingOrder = original_sortingOrder;
        renderer.lengthScale = original_lengthScale;
        renderer.velocityScale = original_velocityScale;
        switch (original_renderMode)
        {
            case 1: renderer.renderMode = ParticleSystemRenderMode.Stretch; break;
            case 4: renderer.renderMode = ParticleSystemRenderMode.HorizontalBillboard; break;
            case 5: renderer.renderMode = ParticleSystemRenderMode.VerticalBillboard; break;
            default: renderer.renderMode = ParticleSystemRenderMode.Billboard; break;
        }
        var animator = GetComponent<LegacyParticleAnimator>();
        if (animator)
        {
            animator.force = original_force;
            animator.rndForce = original_rndForce;
            if (original_colors != null && original_colors.Length > 1)
            {
                var colors = new Color[original_colors.Length];
                for (int i = 0; i < colors.Length; i++)
                {
                    uint packed = original_colors[i];
                    colors[i] = new Color32((byte)packed, (byte)(packed >> 8), (byte)(packed >> 16), (byte)(packed >> 24));
                }
                animator.colorAnimation = colors;
            }
        }
        if (original_emit) system.Play(false);
    }
    public int particleCount => System.particleCount;
    public bool emit
    {
        get => System.emission.enabled;
        set
        {
            var emission = System.emission;
            emission.enabled = value;
            if (value && !System.isPlaying) System.Play(false);
        }
    }

    public float minEmission { get => System.emission.rateOverTime.constantMin; set => Rate(value, maxEmission); }
    public float maxEmission { get => System.emission.rateOverTime.constantMax; set => Rate(minEmission, value); }
    public float minSize { get => System.main.startSize.constantMin; set => Size(value, maxSize); }
    public float maxSize { get => System.main.startSize.constantMax; set => Size(minSize, value); }
    public float minEnergy { get => System.main.startLifetime.constantMin; set => Lifetime(value, maxEnergy); }
    public float maxEnergy { get => System.main.startLifetime.constantMax; set => Lifetime(minEnergy, value); }

    public Vector3 localVelocity { get => Velocity; set => SetVelocity(value, ParticleSystemSimulationSpace.Local); }
    public Vector3 worldVelocity { get => Velocity; set => SetVelocity(value, ParticleSystemSimulationSpace.World); }
    public Vector3 rndVelocity
    {
        get
        {
            var v = System.velocityOverLifetime;
            return new Vector3(v.x.constantMax - v.x.constantMin, v.y.constantMax - v.y.constantMin, v.z.constantMax - v.z.constantMin) * 0.5f;
        }
        set
        {
            var v = System.velocityOverLifetime;
            var center = Velocity;
            v.enabled = true;
            v.x = new ParticleSystem.MinMaxCurve(center.x - value.x, center.x + value.x);
            v.y = new ParticleSystem.MinMaxCurve(center.y - value.y, center.y + value.y);
            v.z = new ParticleSystem.MinMaxCurve(center.z - value.z, center.z + value.z);
        }
    }

    public float angularVelocity
    {
        get => System.rotationOverLifetime.z.constantMax * Mathf.Rad2Deg;
        set { var rotation = System.rotationOverLifetime; rotation.enabled = true; rotation.z = value * Mathf.Deg2Rad; }
    }

    public float rndAngularVelocity
    {
        get => (System.rotationOverLifetime.z.constantMax - System.rotationOverLifetime.z.constantMin) * Mathf.Rad2Deg;
        set { var rotation = System.rotationOverLifetime; rotation.enabled = true; rotation.z = new ParticleSystem.MinMaxCurve((angularVelocity - value) * Mathf.Deg2Rad, angularVelocity * Mathf.Deg2Rad); }
    }

    public float emitterVelocityScale
    {
        get => System.inheritVelocity.curve.constant;
        set { var inherit = System.inheritVelocity; inherit.enabled = value != 0; inherit.curve = value; }
    }

    public LegacyParticle[] particles
    {
        get
        {
            var native = new ParticleSystem.Particle[particleCount];
            int count = System.GetParticles(native);
            var result = new LegacyParticle[count];
            for (int i = 0; i < count; i++) result[i] = new LegacyParticle { value = native[i] };
            return result;
        }
        set
        {
            var native = new ParticleSystem.Particle[value.Length];
            for (int i = 0; i < value.Length; i++) native[i] = value[i].value;
            System.SetParticles(native, native.Length);
        }
    }

    public void ClearParticles() => System.Clear(false);
    public void Emit(int count) => System.Emit(count);
    public void Emit()
    {
        var emission = System.emission;
        if (emission.burstCount > 0)
        {
            var count = emission.GetBurst(0).count;
            Emit(Mathf.Max(1, Mathf.RoundToInt(Random.Range(count.constantMin, count.constantMax))));
            return;
        }
        Emit(Mathf.Max(1, Mathf.RoundToInt(Random.Range(minEmission, maxEmission))));
    }

    private Vector3 Velocity
    {
        get
        {
            var v = System.velocityOverLifetime;
            return new Vector3((v.x.constantMin + v.x.constantMax) * 0.5f, (v.y.constantMin + v.y.constantMax) * 0.5f, (v.z.constantMin + v.z.constantMax) * 0.5f);
        }
    }

    private void SetVelocity(Vector3 value, ParticleSystemSimulationSpace space)
    {
        var v = System.velocityOverLifetime;
        var spread = rndVelocity;
        v.enabled = true;
        v.space = space;
        v.x = new ParticleSystem.MinMaxCurve(value.x - spread.x, value.x + spread.x);
        v.y = new ParticleSystem.MinMaxCurve(value.y - spread.y, value.y + spread.y);
        v.z = new ParticleSystem.MinMaxCurve(value.z - spread.z, value.z + spread.z);
    }

    private void Rate(float min, float max) { var emission = System.emission; emission.rateOverTime = new ParticleSystem.MinMaxCurve(min, max); }
    private void Size(float min, float max) { var main = System.main; main.startSize = new ParticleSystem.MinMaxCurve(min, max); }
    private void Lifetime(float min, float max) { var main = System.main; main.startLifetime = new ParticleSystem.MinMaxCurve(min, max); }
}

public struct LegacyParticle
{
    internal ParticleSystem.Particle value;
    public Vector3 position { get => value.position; set => this.value.position = value; }
    public Vector3 velocity { get => value.velocity; set => this.value.velocity = value; }
    public float size { get => value.startSize; set => this.value.startSize = value; }
    public float energy { get => value.remainingLifetime; set => this.value.remainingLifetime = value; }
    public float angularVelocity { get => value.angularVelocity; set => this.value.angularVelocity = value; }
}

