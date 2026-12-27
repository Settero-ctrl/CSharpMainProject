using System.Collections.Generic;
using Model.Runtime.Projectiles;
using UnityEngine;
using System.Linq;
using Model;
using Utilities;

namespace UnitBrains.Player
{
    public class SecondUnitBrain : DefaultPlayerUnitBrain
    {
        public override string TargetUnitName => "Cobra Commando";
        private const float OverheatTemperature = 3f;
        private const float OverheatCooldown = 2f;
        private float _temperature = 0f;
        private float _cooldownTime = 0f;
        private bool _overheated;
        private List<Vector2Int> _targets = new List<Vector2Int>();
        private const int MaxTargetsForSmartChoice = 3;
        private static int _unitCounter = 0;
        private int _unitNumber;
        public SecondUnitBrain()
        {
            _unitNumber = _unitCounter++;
        }

        protected override void GenerateProjectiles(Vector2Int forTarget, List<BaseProjectile> intoList)
        {
            float overheatTemperature = OverheatTemperature;

            if (GetTemperature() >= overheatTemperature)
            {
                return;
            }

            IncreaseTemperature();
            for (int i = 0; i < GetTemperature(); i++)
            {
                var projectile = CreateProjectile(forTarget);
                AddProjectileToList(projectile, intoList);
            }
        }

        public override Vector2Int GetNextStep()
        {
            if (_targets.Count == 0)
            {
                return unit.Pos;
            }

            int maxTargets = Mathf.Min(MaxTargetsForSmartChoice, _targets.Count);
            int targetIndex = _unitNumber % maxTargets;
            Vector2Int target = _targets[targetIndex];

            if (!IsTargetInRange(target))
            {
                return unit.Pos.CalcNextStepTowards(target);
            }

            return unit.Pos;
        }
        protected override List<Vector2Int> SelectTargets()
        {
          
            List<Vector2Int> result = new List<Vector2Int>();
            IEnumerable<Vector2Int> allTargets = GetAllTargets();
            _targets.Clear();

            foreach (var target in GetAllTargets())
            {
                _targets.Add(target);
            }
            if (_targets.Count == 0)
            {
                int enemyId = IsPlayerUnitBrain ? RuntimeModel.BotPlayerId : RuntimeModel.PlayerId;
                Vector2Int enemyBase = runtimeModel.RoMap.Bases[enemyId];
                _targets.Add(enemyBase);
            }
            SortByDistanceToOwnBase(_targets);
            int maxTargets = Mathf.Min(MaxTargetsForSmartChoice, _targets.Count);
            int targetIndex = _unitNumber % maxTargets;
            Vector2Int selectedTarget = _targets[targetIndex];

            if (IsTargetInRange(selectedTarget))
            {
                result.Add(selectedTarget);
            }
                return result;
        }
        public override void Update(float deltaTime, float time)
        {
            if (_overheated)
            {
                _cooldownTime += Time.deltaTime;
                float t = _cooldownTime / (OverheatCooldown / 10);
                _temperature = Mathf.Lerp(OverheatTemperature, 0, t);
                if (t >= 1)
                {
                    _cooldownTime = 0;
                    _overheated = false;
                }
            }
        }

        private int GetTemperature()
        {
            if (_overheated) return (int)OverheatTemperature;
            else return (int)_temperature;
        }

        private void IncreaseTemperature()
        {
            _temperature += 1f;
            if (_temperature >= OverheatTemperature) _overheated = true;
        }
    }
}