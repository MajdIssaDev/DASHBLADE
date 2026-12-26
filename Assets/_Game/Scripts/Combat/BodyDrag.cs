using System.Collections.Generic;
using Dashblade.Player;
using UnityEngine;

namespace Dashblade.Combat
{
    /// <summary>
    /// Thin scene wrapper: slows the hero's walking over the bodies of enemies the dash killed (F12), from the kill until
    /// the body has faded and is gone. The rule lives in <see cref="BodyDragRules"/>. Runs after <see cref="PlayerDash"/>
    /// and before <see cref="PlayerMovement"/>, so the speed changes on the same frame. The dash has its own drag
    /// (<see cref="DashRules.AddBody"/>).
    /// </summary>
    [DisallowMultipleComponent]
    [DefaultExecutionOrder(-5)]
    [RequireComponent(typeof(PlayerDash), typeof(PlayerMovement))]
    public sealed class BodyDrag : MonoBehaviour
    {
        [SerializeField] private PlayerConfig config;

        private readonly List<DashTarget> killed = new List<DashTarget>();
        private readonly List<BodyCircle> bodies = new List<BodyCircle>();
        private PlayerDash dash;
        private PlayerMovement movement;

        private void Awake()
        {
            dash = GetComponent<PlayerDash>();
            movement = GetComponent<PlayerMovement>();
            if (config == null)
            {
                Debug.LogError($"{nameof(BodyDrag)} on '{name}' has no {nameof(PlayerConfig)} assigned.", this);
                enabled = false;
            }
        }

        private void OnEnable()
        {
            dash.EnemyKilled += OnEnemyKilled;
        }

        private void OnDisable()
        {
            dash.EnemyKilled -= OnEnemyKilled;
            killed.Clear();
            movement.SpeedFactor = 1f;
        }

        private void Update()
        {
            bodies.Clear();
            for (int i = killed.Count - 1; i >= 0; i--)
            {
                if (killed[i] == null)
                {
                    // Faded and removed.
                    killed.RemoveAt(i);
                    continue;
                }

                bodies.Add(new BodyCircle(killed[i].Centre, killed[i].BodyRadius));
            }

            var hero = new BodyCircle(dash.HitCentre, dash.BodyRadius);
            movement.SpeedFactor = BodyDragRules.Factor(hero, bodies, config.SpeedOverBody);
        }

        private void OnEnemyKilled(DashTarget enemy)
        {
            killed.Add(enemy);
        }
    }
}
