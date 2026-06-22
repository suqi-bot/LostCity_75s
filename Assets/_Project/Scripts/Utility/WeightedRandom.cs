using UnityEngine;

namespace Last90.Utility
{
    public static class WeightedRandom
    {
        public static int GetRandomIndex(float[] weights)
        {
            float total = 0f;
            foreach (var w in weights)
                total += w;

            float random = Random.Range(0f, total);
            float cumulative = 0f;

            for (int i = 0; i < weights.Length; i++)
            {
                cumulative += weights[i];
                if (random < cumulative)
                    return i;
            }
            return weights.Length - 1;
        }

        public static T GetRandomItem<T>(T[] items, float[] weights)
        {
            int index = GetRandomIndex(weights);
            return items[index];
        }
    }

    public static class MathHelper
    {
        public static float ClampAttribute(float value, float min = 0f, float max = 100f)
        {
            return Mathf.Clamp(value, min, max);
        }

        public static bool IsBelowThreshold(float value, float threshold)
        {
            return value < threshold;
        }

        public static float CalculateDanger(int baseDanger, int currentDay, int difficultyLevel,
            float characterBonus = 0f, float equipmentBonus = 0f)
        {
            float dayCoefficient = currentDay * 0.5f;
            float difficultyCoefficient = difficultyLevel * 5f;
            return Mathf.Max(0, baseDanger + dayCoefficient + difficultyCoefficient - characterBonus - equipmentBonus);
        }
    }
}