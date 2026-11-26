using System;
using NUnit.Framework;
using UnityEngine;

public sealed class QubingResearchTests
{
    [Test]
    public void All3360InputsMatchBaselineAndPythonReference()
    {
        var original = new SoftLockDetector();
        var early = new EarlyExitChargeDetector();
        var repeatable = new RepeatableChargeDetector();
        QubingResearchCase[] cases = QubingResearchCases.Load();
        int benchmarkCases = 0;
        foreach (QubingResearchCase c in cases)
        {
            bool a1 = original.IsSoftLocked(c.Position, c.Orientation, c.Charges, c.Enemies);
            bool a2 = early.IsSoftLocked(c.Position, c.Orientation, c.Charges, c.Enemies);
            bool a3 = repeatable.IsSoftLocked(c.Position, c.Orientation, c.Charges, c.Enemies);
            Assert.AreEqual(c.ExpectedSoftLocked, a1, c.Name + ": A1 vs Python reference");
            Assert.AreEqual(a1, a2, c.Name + ": A2 vs A1");
            Assert.AreEqual(a1, a3, c.Name + ": A3 vs A1");
            if (c.Benchmark) benchmarkCases++;
        }
        Assert.AreEqual(162, benchmarkCases);
    }

    [Test]
    public void InvalidInputsHaveSameExceptionTypesAsBaseline()
    {
        var a1 = new SoftLockDetector();
        var a2 = new EarlyExitChargeDetector();
        var a3 = new RepeatableChargeDetector();
        var empty = new SoftLockEnemySnapshot[0];
        Check(() => a1.IsSoftLocked(new Vector2Int(-1, 0), 0, new int[6], empty),
              () => a2.IsSoftLocked(new Vector2Int(-1, 0), 0, new int[6], empty),
              () => a3.IsSoftLocked(new Vector2Int(-1, 0), 0, new int[6], empty));
        Check(() => a1.IsSoftLocked(Vector2Int.zero, 24, new int[6], empty),
              () => a2.IsSoftLocked(Vector2Int.zero, 24, new int[6], empty),
              () => a3.IsSoftLocked(Vector2Int.zero, 24, new int[6], empty));
        Check(() => a1.IsSoftLocked(Vector2Int.zero, 0, null, empty),
              () => a2.IsSoftLocked(Vector2Int.zero, 0, null, empty),
              () => a3.IsSoftLocked(Vector2Int.zero, 0, null, empty));
        Check(() => a1.IsSoftLocked(Vector2Int.zero, 0, new int[5], empty),
              () => a2.IsSoftLocked(Vector2Int.zero, 0, new int[5], empty),
              () => a3.IsSoftLocked(Vector2Int.zero, 0, new int[5], empty));
        Check(() => a1.IsSoftLocked(Vector2Int.zero, 0, new[] {-1,0,0,0,0,0}, empty),
              () => a2.IsSoftLocked(Vector2Int.zero, 0, new[] {-1,0,0,0,0,0}, empty),
              () => a3.IsSoftLocked(Vector2Int.zero, 0, new[] {-1,0,0,0,0,0}, empty));
        Check(() => a1.IsSoftLocked(Vector2Int.zero, 0, new int[6], null),
              () => a2.IsSoftLocked(Vector2Int.zero, 0, new int[6], null),
              () => a3.IsSoftLocked(Vector2Int.zero, 0, new int[6], null));
        var invalid = new[] {
            new[] {new SoftLockEnemySnapshot(new Vector2Int(7,0), DiceColor.Red, 1)},
            new[] {new SoftLockEnemySnapshot(new Vector2Int(1,0), DiceColor.Red, 0)},
            new[] {new SoftLockEnemySnapshot(new Vector2Int(1,0), (DiceColor)3, 1)},
            new[] {new SoftLockEnemySnapshot(Vector2Int.zero, DiceColor.Red, 1)},
            new[] {new SoftLockEnemySnapshot(new Vector2Int(1,0), DiceColor.Red, 1),
                   new SoftLockEnemySnapshot(new Vector2Int(1,0), DiceColor.Blue, 1)}
        };
        foreach (var enemies in invalid)
            Check(() => a1.IsSoftLocked(Vector2Int.zero, 0, new int[6], enemies),
                  () => a2.IsSoftLocked(Vector2Int.zero, 0, new int[6], enemies),
                  () => a3.IsSoftLocked(Vector2Int.zero, 0, new int[6], enemies));
    }

    private static Type ErrorType(Action action)
    {
        try { action(); return null; } catch (Exception ex) { return ex.GetType(); }
    }

    private static void Check(Action baseline, Action early, Action repeatable)
    {
        Type expected = ErrorType(baseline);
        Assert.IsNotNull(expected, "Baseline should reject this input.");
        Assert.AreEqual(expected, ErrorType(early));
        Assert.AreEqual(expected, ErrorType(repeatable));
    }
}
