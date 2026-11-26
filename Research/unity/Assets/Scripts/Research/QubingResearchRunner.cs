using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Text;
using UnityEngine;

// Attach to an EMPTY research scene. It does not attach itself to the game.
public sealed class QubingResearchRunner : MonoBehaviour
{
    public bool runOnStart = false;
    public int rounds = 20;
    public int innerIterations = 20;
    public int warmupCalls = 10;
    public int orderSeed = 20261118;

    [Serializable]
    private sealed class EnvironmentInfo
    {
        public string utcTime, unityVersion, platform, operatingSystem;
        public string processor, runtimeVersion, scriptingBackend, buildType;
        public int processorCount, systemMemoryMB, rounds, innerIterations, warmupCalls, orderSeed;
        public long stopwatchFrequency;
        public bool isEditor;
        public string baselineCommit = "4f291e4422f8532760e8909468066a9e83fdec2a";
        public string timedRegion = "Validated IsSoftLocked call, including workspace reset, occupancy and attack checks; reusable detectors; input parsing and serialization excluded.";
    }

    private void Start() { if (runOnStart) Run(); }

    [ContextMenu("Run Qubing Research")]
    public void Run()
    {
        if (rounds < 1 || innerIterations < 1 || warmupCalls < 1)
            throw new ArgumentOutOfRangeException("Research counts must be positive.");
        var a1 = new SoftLockDetector();
        var a2 = new EarlyExitChargeDetector();
        var a3 = new RepeatableChargeDetector();
        QubingResearchCase[] all = QubingResearchCases.Load();
        var selected = new List<QubingResearchCase>();
        foreach (QubingResearchCase c in all)
        {
            for (int a = 0; a < 3; a++)
                if (Evaluate(a, c, a1, a2, a3) != c.ExpectedSoftLocked)
                    throw new InvalidOperationException("Correctness mismatch: " + c.Name + " A" + (a+1));
            if (c.Benchmark) selected.Add(c);
        }
        if (selected.Count != 162) throw new InvalidOperationException("Expected 162 timing inputs.");
        foreach (QubingResearchCase c in selected)
            for (int a = 0; a < 3; a++)
                for (int k = 0; k < warmupCalls; k++) Evaluate(a, c, a1, a2, a3);

        int taskCount = selected.Count * 3;
        int[] order = new int[taskCount];
        var random = new System.Random(orderSeed);
        var rows = new StringBuilder("round,case,algorithm,elapsedTicks,iterations,nsPerCall,softLockedCount\n");
        long checksum = 0;
        for (int round = 0; round < rounds; round++)
        {
            for (int i = 0; i < taskCount; i++) order[i] = i;
            for (int i = taskCount-1; i > 0; i--)
            {
                int j = random.Next(i+1); int temp = order[i]; order[i] = order[j]; order[j] = temp;
            }
            foreach (int task in order)
            {
                QubingResearchCase c = selected[task/3];
                int a = task%3;
                int count = 0;
                long start = Stopwatch.GetTimestamp();
                for (int k = 0; k < innerIterations; k++)
                    if (Evaluate(a, c, a1, a2, a3)) count++;
                long ticks = Stopwatch.GetTimestamp() - start;
                int expected = c.ExpectedSoftLocked ? innerIterations : 0;
                if (count != expected) throw new InvalidOperationException("Timed mismatch: " + c.Name);
                checksum += count;
                double ns = ticks * (1000000000.0 / Stopwatch.Frequency) / innerIterations;
                rows.Append(round).Append(',').Append(c.Name).Append(",A").Append(a+1).Append(',')
                    .Append(ticks).Append(',').Append(innerIterations).Append(',')
                    .Append(ns.ToString("F4", CultureInfo.InvariantCulture)).Append(',').Append(count).Append('\n');
            }
        }
        var env = new EnvironmentInfo {
            utcTime = DateTime.UtcNow.ToString("o"), unityVersion = Application.unityVersion,
            platform = Application.platform.ToString(), operatingSystem = SystemInfo.operatingSystem,
            processor = SystemInfo.processorType, processorCount = SystemInfo.processorCount,
            systemMemoryMB = SystemInfo.systemMemorySize, runtimeVersion = typeof(object).Assembly.ImageRuntimeVersion,
            rounds = rounds, innerIterations = innerIterations, warmupCalls = warmupCalls,
            orderSeed = orderSeed, stopwatchFrequency = Stopwatch.Frequency, isEditor = Application.isEditor,
            buildType = UnityEngine.Debug.isDebugBuild ? "Development" : "NonDevelopment"
        };
#if ENABLE_IL2CPP
        env.scriptingBackend = "IL2CPP";
#else
        env.scriptingBackend = "Mono/managed (confirm Player Settings)";
#endif
        string folder = Path.Combine(Application.persistentDataPath, "QubingResearch_" + DateTime.UtcNow.ToString("yyyyMMdd_HHmmss_fff"));
        Directory.CreateDirectory(folder);
        File.WriteAllText(Path.Combine(folder, "timings.csv"), rows.ToString(), new UTF8Encoding(false));
        File.WriteAllText(Path.Combine(folder, "environment.json"), JsonUtility.ToJson(env, true), new UTF8Encoding(false));
        File.WriteAllText(Path.Combine(folder, "correctness.txt"),
            "3360 inputs x 3 algorithms matched Python reference.\nTiming input count: 162\nChecksum: " + checksum);
        UnityEngine.Debug.Log("[QubingResearch] Results saved: " + folder);
    }

    private static bool Evaluate(int algorithm, QubingResearchCase c,
        SoftLockDetector a1, EarlyExitChargeDetector a2, RepeatableChargeDetector a3)
    {
        if (algorithm == 0) return a1.IsSoftLocked(c.Position, c.Orientation, c.Charges, c.Enemies);
        if (algorithm == 1) return a2.IsSoftLocked(c.Position, c.Orientation, c.Charges, c.Enemies);
        return a3.IsSoftLocked(c.Position, c.Orientation, c.Charges, c.Enemies);
    }
}
