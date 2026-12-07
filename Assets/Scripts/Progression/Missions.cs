using System;
using UnityEngine;

namespace ChemistryGame
{
    /// <summary>Story flags in the save, and the one world target the goal layer (Opening + Chapters) is pointing at.</summary>
    public static class Missions
    {
        private static GameSaveData Data => GameSaveManager.Instance.Data;

        public static bool Flag(string flag) => Data.missionFlags.Contains(flag);
        public static void Set(string flag)
        {
            if (!Flag(flag)) { Data.missionFlags.Add(flag); GameSaveManager.Instance.Commit(); }
        }
        public static Func<Vector3?> Guide;
        public static Vector3? Target => Guide?.Invoke();
        public static bool Steering => Target != null;
        public static bool IsTarget(Vector3 point) => Target is Vector3 t && Vector2.Distance(t, point) < 1.6f;
    }
}
