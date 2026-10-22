using UnityEngine;

// Feel-only: fires child Particle Systems together as one wind gust at random intervals.
// Never writes gameplay. Single-file exception — no input layer, no gameplay state.
// v1 child: Streaks. Grit is optional later. Children are authored blowing RIGHT (spawn box
// offset to the left edge, sideways speed in Velocity over Lifetime X); Left mirrors those
// two values and flips the sprites.
public class AmbientGustFeel : MonoBehaviour
{
    private enum WindDirection { Right, Left, RandomEachGust }

    [SerializeField] private WindDirection windDirection = WindDirection.RandomEachGust;
    [SerializeField] private float minInterval = 15f;
    [SerializeField] private float maxInterval = 35f;

    private ParticleSystem[] gustSystems;
    private ParticleSystemRenderer[] gustRenderers;
    private Vector3[] rightShapePositions;
    private ParticleSystem.MinMaxCurve[] rightVelocityX;
    private float timer;

    private void Awake()
    {
        gustSystems = GetComponentsInChildren<ParticleSystem>();
        if (gustSystems.Length == 0)
        {
            Debug.LogWarning(
                $"AmbientGustFeel on '{name}' has no child Particle Systems — add a Streaks child (Grit is optional later).",
                this);
        }

        int count = gustSystems.Length;
        gustRenderers = new ParticleSystemRenderer[count];
        rightShapePositions = new Vector3[count];
        rightVelocityX = new ParticleSystem.MinMaxCurve[count];

        for (int i = 0; i < count; i++)
        {
            ParticleSystem ps = gustSystems[i];
            ParticleSystem.MainModule main = ps.main;
            if (main.loop || main.playOnAwake)
            {
                Debug.LogWarning(
                    $"AmbientGustFeel: '{ps.name}' should have Looping and Play On Awake both OFF — the gust script fires it.",
                    ps);
            }

            if (!ps.velocityOverLifetime.enabled)
            {
                Debug.LogWarning(
                    $"AmbientGustFeel: '{ps.name}' needs Velocity over Lifetime ON (sideways speed in X) or wind direction can't flip.",
                    ps);
            }

            gustRenderers[i] = ps.GetComponent<ParticleSystemRenderer>();
            rightShapePositions[i] = ps.shape.position;
            rightVelocityX[i] = ps.velocityOverLifetime.x;
        }
    }

    private void OnEnable()
    {
        timer = Random.Range(minInterval, maxInterval);
    }

    private void OnDisable()
    {
        foreach (ParticleSystem ps in gustSystems)
        {
            ps.Stop(false, ParticleSystemStopBehavior.StopEmittingAndClear);
        }
    }

    private void Update()
    {
        if (gustSystems.Length == 0)
        {
            return;
        }

        timer -= Time.deltaTime;
        if (timer > 0f)
        {
            return;
        }

        timer = Random.Range(minInterval, maxInterval);
        PlayGust();
    }

    private void PlayGust()
    {
        bool blowLeft = windDirection == WindDirection.Left
            || (windDirection == WindDirection.RandomEachGust && Random.value < 0.5f);

        for (int i = 0; i < gustSystems.Length; i++)
        {
            ParticleSystem ps = gustSystems[i];

            ParticleSystem.ShapeModule shape = ps.shape;
            Vector3 position = rightShapePositions[i];
            position.x = blowLeft ? -position.x : position.x;
            shape.position = position;

            ParticleSystem.VelocityOverLifetimeModule velocity = ps.velocityOverLifetime;
            velocity.x = blowLeft ? Mirror(rightVelocityX[i]) : rightVelocityX[i];

            if (gustRenderers[i] != null)
            {
                gustRenderers[i].flip = new Vector3(blowLeft ? 1f : 0f, 0f, 0f);
            }

            ps.Play(false);
        }
    }

    private static ParticleSystem.MinMaxCurve Mirror(ParticleSystem.MinMaxCurve curve)
    {
        curve.constant = -curve.constant;
        curve.constantMin = -curve.constantMin;
        curve.constantMax = -curve.constantMax;
        curve.curveMultiplier = -curve.curveMultiplier;
        return curve;
    }
}
