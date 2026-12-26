using Common;
using Common.Resources.Xml.Descriptors;

namespace GameServer.Game.Entities.Extensions;

public static class ShootExtensions {
    // In shots per millisecond, same as the client
    private const float MIN_ATTACK_FREQUENCY = 0.0015f;
    private const float MAX_ATTACK_FREQUENCY = 0.008f; // With 75 dexterity
    private const float BERSERK_MULT = 1.25f;
    private const float FREQUENCY_TOLERANCE = 1.1f;
    private const int MAX_ALLOWANCE_MS = 1000; // Shots arrive all at once after a lag spike
    private const int MIN_ALLOWANCE_SHOTS = 2;

    extension(EntityView player) {
        // The projectiles that can be shot build up over time. Has to be called once for each of them
        public bool TryShoot(Item weapon) {
            ref var progress = ref player.PlayerProgress;
            var now = GameLogic.WorldTime.TotalElapsedMs;
            var projectilesPerMs = player.GetAttackFrequency() * weapon.RateOfFire * weapon.NumProjectiles * FREQUENCY_TOLERANCE;
            var maxAllowance = Math.Max(MIN_ALLOWANCE_SHOTS * weapon.NumProjectiles, projectilesPerMs * MAX_ALLOWANCE_MS);
            progress.ShotAllowance = Math.Min(maxAllowance,
                progress.ShotAllowance + projectilesPerMs * (now - progress.LastShot));
            progress.LastShot = now;

            if (progress.ShotAllowance < 1)
                return false;

            progress.ShotAllowance--;
            return true;
        }

        private float GetAttackFrequency() {
            ref var conditions = ref player.Conditions;
            if (conditions.Has(ConditionEffectIndex.Dazed))
                return MIN_ATTACK_FREQUENCY;

            var dexterity = Math.Max(0, player.Stats.GetInt(StatType.Dexterity));
            var frequency = MIN_ATTACK_FREQUENCY + dexterity / 75f * (MAX_ATTACK_FREQUENCY - MIN_ATTACK_FREQUENCY);
            return conditions.Has(ConditionEffectIndex.Berserk) ? frequency * BERSERK_MULT : frequency;
        }
    }
}
