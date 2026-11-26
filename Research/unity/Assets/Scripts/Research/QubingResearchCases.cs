using System;
using System.Collections.Generic;
using UnityEngine;

public sealed class QubingResearchCase
{
    public string Name;
    public Vector2Int Position;
    public int Orientation;
    public int[] Charges;
    public SoftLockEnemySnapshot[] Enemies;
    public bool ExpectedSoftLocked;
    public bool Benchmark;
}

public static class QubingResearchCases
{
    public static QubingResearchCase[] Load()
    {
        TextAsset text = Resources.Load<TextAsset>("QubingResearchCases");
        if (text == null) throw new InvalidOperationException("QubingResearchCases resource not found.");
        string[] lines = text.text.Replace("\r", "").Split('\n');
        var result = new List<QubingResearchCase>();
        for (int i = 1; i < lines.Length; i++)
        {
            if (lines[i].Length == 0) continue;
            string[] fields = lines[i].Split('\t');
            if (fields.Length != 8) throw new FormatException("Bad case at line " + (i + 1));
            string[] chargeFields = fields[4].Split(',');
            int[] charges = new int[chargeFields.Length];
            for (int j = 0; j < charges.Length; j++) charges[j] = int.Parse(chargeFields[j]);
            var enemies = new List<SoftLockEnemySnapshot>();
            if (fields[5] != "-")
            {
                string[] enemyFields = fields[5].Split(';');
                foreach (string enemy in enemyFields)
                {
                    string[] values = enemy.Split(',');
                    enemies.Add(new SoftLockEnemySnapshot(
                        new Vector2Int(int.Parse(values[0]), int.Parse(values[1])),
                        (DiceColor)int.Parse(values[2]), int.Parse(values[3])));
                }
            }
            result.Add(new QubingResearchCase {
                Name = fields[0], Position = new Vector2Int(int.Parse(fields[1]), int.Parse(fields[2])),
                Orientation = int.Parse(fields[3]), Charges = charges, Enemies = enemies.ToArray(),
                ExpectedSoftLocked = fields[6] == "1", Benchmark = fields[7] == "1"
            });
        }
        if (result.Count != 3360) throw new InvalidOperationException("Expected 3360 research cases.");
        return result.ToArray();
    }
}
