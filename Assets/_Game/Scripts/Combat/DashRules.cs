using System;
using System.Collections.Generic;
using UnityEngine;

namespace Dashblade.Combat
{
    public enum DashState
    {
        Ready,
        Dashing,
        Cooldown,
    }

    /// <summary>
    /// The dash's rules, without any scene objects:
    /// Ready → (click) → Dashing → (kill during the dash) → Ready, or (no kill) → Cooldown → Ready.
    /// Clicks while not Ready are ignored and never extend the cooldown. Kills do not stack: readiness is yes or no.
    /// All times are game time passed in through <see cref="Tick"/>. Bodies the dash killed slow it while it passes over
    /// them (F12, <see cref="AddBody"/>); they change when it ends, never where.
    /// </summary>
    public sealed class DashRules
    {
        // Timers summed from frame times drift by float rounding (60 frames of 1/60 s can add up to just under 1 s).
        // Treating a remainder this small as zero keeps the dash and cooldown from ending a frame late.
        private const float TimeEpsilon = 1e-5f;

        // Stretches of the current path inside bodies this dash killed (F12), on the same scale as covered.
        private readonly List<Stretch> bodies = new List<Stretch>();

        // The full length of the running cooldown (the Miss Cooldown passed in), for RechargeProgress only.
        private float cooldownLength;

        // How much of DashTime the dash has used up: the same as Elapsed until a body slows it.
        private float covered;

        // Where the last Tick began and how long it was, to work it out again when it finds a body.
        private float coveredBeforeTick;
        private float lastTick;

        private float speedOverBody = 1f;

        public DashState State { get; private set; } = DashState.Ready;

        public bool IsReady => State == DashState.Ready;

        /// <summary>True from the moment a dash starts to the moment it ends.</summary>
        public bool IsInvulnerable => State == DashState.Dashing;

        /// <summary>Length of the current dash's path, in world units.</summary>
        public float PathLength { get; private set; }

        /// <summary>Seconds the current dash takes to cover <see cref="PathLength"/> if no body slows it (F12).</summary>
        public float DashTime { get; private set; }

        /// <summary>Seconds since the current dash started.</summary>
        public float Elapsed { get; private set; }

        public float CooldownRemaining { get; private set; }

        public bool KilledThisDash { get; private set; }

        /// <summary>
        /// How far the dash has recharged, from 0 to 1 (read by the F07 HUD's dash bar): 1 while Ready, 0 while
        /// Dashing, and during Cooldown the share of the cooldown already passed, rising linearly to exactly 1 on the
        /// moment the state turns Ready. Read-only; it changes nothing.
        /// </summary>
        public float RechargeProgress
        {
            get
            {
                switch (State)
                {
                    case DashState.Dashing:
                        return 0f;
                    case DashState.Cooldown:
                        return cooldownLength > 0f ? Mathf.Clamp01(1f - CooldownRemaining / cooldownLength) : 1f;
                    default:
                        return 1f;
                }
            }
        }

        /// <summary>Distance covered so far along the current dash's path; exactly <see cref="PathLength"/> once it is covered.</summary>
        public float Travelled
        {
            get
            {
                if (State != DashState.Dashing)
                {
                    return 0f;
                }

                return DashTime <= 0f ? PathLength : PathLength * Mathf.Min(1f, covered / DashTime);
            }
        }

        /// <summary>True when the current dash has covered its path and should be ended with <see cref="EndDash"/>.</summary>
        public bool IsDashComplete => State == DashState.Dashing && covered >= DashTime - TimeEpsilon;

        /// <summary>Raised with the new value whenever <see cref="IsReady"/> changes.</summary>
        public event Action<bool> ReadinessChanged;

        /// <summary>
        /// Time a dash of <paramref name="pathLength"/> takes at the constant speed fullDistance / fullDuration.
        /// A dash shortened by a wall is therefore shorter in time too, never slower.
        /// </summary>
        public static float DashTimeFor(float pathLength, float fullDistance, float fullDuration)
        {
            if (pathLength <= 0f || fullDistance <= 0f || fullDuration <= 0f)
            {
                return 0f;
            }

            return fullDuration * (pathLength / fullDistance);
        }

        /// <summary>
        /// Starts a dash if one is ready. Returns false (and changes nothing) otherwise.
        /// <paramref name="speedOverBody"/> is the share of the speed left over a killed body (above 0; 1 = no drag).
        /// </summary>
        public bool TryStartDash(float pathLength, float dashTime, float speedOverBody = 1f)
        {
            if (State != DashState.Ready)
            {
                return false;
            }

            PathLength = Mathf.Max(0f, pathLength);
            DashTime = Mathf.Max(0f, dashTime);
            this.speedOverBody = speedOverBody;
            bodies.Clear();
            covered = 0f;
            coveredBeforeTick = 0f;
            lastTick = 0f;
            Elapsed = 0f;
            KilledThisDash = false;
            SetState(DashState.Dashing);
            return true;
        }

        /// <summary>Advances game time. While dashing this only moves the dash on; it never ends it (see <see cref="EndDash"/>).</summary>
        public void Tick(float deltaTime)
        {
            // Even a frame without time is the last step: a body found in it must not redo an older one.
            coveredBeforeTick = covered;
            lastTick = Mathf.Max(0f, deltaTime);
            if (deltaTime <= 0f)
            {
                return;
            }

            switch (State)
            {
                case DashState.Dashing:
                    Elapsed += deltaTime;
                    covered = Advance(covered, deltaTime);
                    break;
                case DashState.Cooldown:
                    CooldownRemaining -= deltaTime;
                    if (CooldownRemaining <= TimeEpsilon)
                    {
                        CooldownRemaining = 0f;
                        SetState(DashState.Ready);
                    }

                    break;
            }
        }

        /// <summary>
        /// Slows the dash on the part of its path that lies inside a body it just killed (F12). Where stretches overlap,
        /// the dash is not slower than in one of them. They count for the current dash only.
        /// </summary>
        /// <param name="from">Where the stretch begins, in units along the path.</param>
        /// <param name="to">Where it ends.</param>
        /// <param name="foundByThisStep">
        /// True if the dash's own last step found the body: that <see cref="Tick"/> is worked out again with the drag, so
        /// <see cref="Travelled"/> can drop. False if something else hit the dash after the step: the stretch then counts
        /// from the current position, and <see cref="Travelled"/> never drops.
        /// </param>
        public void AddBody(float from, float to, bool foundByThisStep)
        {
            if (State != DashState.Dashing || speedOverBody >= 1f || PathLength <= 0f || DashTime <= 0f)
            {
                return;
            }

            float timePerUnit = DashTime / PathLength;
            float begin = Mathf.Max(from * timePerUnit, foundByThisStep ? 0f : covered);
            float end = Mathf.Min(to * timePerUnit, DashTime);
            if (!(end > begin))
            {
                return;
            }

            bodies.Add(new Stretch(begin, end));
            if (foundByThisStep)
            {
                covered = Advance(coveredBeforeTick, lastTick);
            }
        }

        /// <summary>Records that the current dash destroyed an enemy. Any number of kills counts the same as one.</summary>
        public void RegisterKill()
        {
            if (State == DashState.Dashing)
            {
                KilledThisDash = true;
            }
        }

        /// <summary>
        /// Ends a dash whose time is up: Ready at once after a kill, otherwise Cooldown for <paramref name="missCooldown"/>
        /// seconds counted from the moment the dash's time ran out (any overshoot of the last frame counts towards it).
        /// Returns false and changes nothing if no dash is complete.
        /// </summary>
        public bool EndDash(float missCooldown)
        {
            if (!IsDashComplete)
            {
                return false;
            }

            float overshoot = Mathf.Max(0f, covered - DashTime);
            if (KilledThisDash)
            {
                CooldownRemaining = 0f;
                SetState(DashState.Ready);
                return true;
            }

            CooldownRemaining = missCooldown - overshoot;
            cooldownLength = missCooldown;
            if (CooldownRemaining <= TimeEpsilon)
            {
                CooldownRemaining = 0f;
                SetState(DashState.Ready);
            }
            else
            {
                SetState(DashState.Cooldown);
            }

            return true;
        }

        /// <summary>
        /// Stops the current dash at once, wherever it is (the dash component was turned off mid-dash). Kills already
        /// made count as usual: Ready after a kill, otherwise a full <paramref name="missCooldown"/>.
        /// Returns false and changes nothing if no dash is running.
        /// </summary>
        public bool CancelDash(float missCooldown)
        {
            if (State != DashState.Dashing)
            {
                return false;
            }

            if (KilledThisDash || missCooldown <= TimeEpsilon)
            {
                CooldownRemaining = 0f;
                SetState(DashState.Ready);
            }
            else
            {
                CooldownRemaining = missCooldown;
                cooldownLength = missCooldown;
                SetState(DashState.Cooldown);
            }

            return true;
        }

        /// <summary>
        /// Moves on from <paramref name="position"/> for <paramref name="time"/> seconds: slower inside a body, at full
        /// speed elsewhere, changing exactly at the edges.
        /// </summary>
        private float Advance(float position, float time)
        {
            while (true)
            {
                bool inside = false;
                float edge = float.PositiveInfinity;
                foreach (Stretch stretch in bodies)
                {
                    if (stretch.From <= position && position < stretch.To)
                    {
                        inside = true;
                        edge = stretch.To;
                        break;
                    }

                    if (stretch.From > position)
                    {
                        edge = Mathf.Min(edge, stretch.From);
                    }
                }

                float speed = inside ? speedOverBody : 1f;
                float timeToEdge = (edge - position) / speed;
                if (!(timeToEdge < time))
                {
                    return position + time * speed;
                }

                time -= timeToEdge;
                position = edge;
            }
        }

        private void SetState(DashState next)
        {
            bool wasReady = IsReady;
            State = next;
            if (IsReady != wasReady)
            {
                ReadinessChanged?.Invoke(IsReady);
            }
        }

        private readonly struct Stretch
        {
            public Stretch(float from, float to)
            {
                From = from;
                To = to;
            }

            public float From { get; }

            public float To { get; }
        }
    }
}
