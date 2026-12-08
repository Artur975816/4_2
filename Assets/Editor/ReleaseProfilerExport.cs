using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using UnityEditor;
using UnityEditor.Profiling;
using UnityEditorInternal;

public static class ReleaseProfilerExport
{
    const string NewShot = "MossAndMoon.Shoot.New";
    const string PooledShot = "MossAndMoon.Shoot.Pooled";

    [MenuItem("Tools/Moon Garden/Export projectile GC comparison")]
    public static void Export()
    {
        string[] arguments = Environment.GetCommandLineArgs();
        int pathIndex = Array.IndexOf(arguments, "-releaseProfilerFile");
        string capture = pathIndex >= 0 && pathIndex + 1 < arguments.Length
            ? arguments[pathIndex + 1] : "Builds/ReleaseEvidence/projectiles.raw";
        if (!File.Exists(capture)) throw new FileNotFoundException("Unity Profiler capture missing", capture);
        ProfilerDriver.LoadProfile(Path.GetFullPath(capture), false);
        var parents = new List<int>();
        var children = new List<int>();
        using var report = new StreamWriter(Path.ChangeExtension(capture, ".csv"));
        report.WriteLine("frame,marker,calls,gc_bytes,cpu_ms");
        for (int frame = ProfilerDriver.firstFrameIndex; frame <= ProfilerDriver.lastFrameIndex; frame++)
        {
            using var data = ProfilerDriver.GetHierarchyFrameDataView(frame, 0, HierarchyFrameDataView.ViewModes.Default,
                HierarchyFrameDataView.columnDontSort, false);
            if (!data.valid) continue;
            int baseline = data.GetMarkerId(NewShot);
            int pooled = data.GetMarkerId(PooledShot);
            parents.Clear();
            data.GetItemDescendantsThatHaveChildren(data.GetRootItemID(), parents);
            parents.Add(data.GetRootItemID());
            foreach (int parent in parents)
            {
                children.Clear();
                data.GetItemChildren(parent, children);
                foreach (int item in children)
                {
                    int marker = data.GetItemMarkerID(item);
                    if (marker < 0 || (marker != baseline && marker != pooled)) continue;
                    double calls = data.GetItemColumnDataAsDouble(item, HierarchyFrameDataView.columnCalls);
                    double bytes = data.GetItemColumnDataAsDouble(item, HierarchyFrameDataView.columnGcMemory);
                    double milliseconds = data.GetItemColumnDataAsDouble(item, HierarchyFrameDataView.columnTotalTime);
                    report.WriteLine(FormattableString.Invariant($"{frame},{(marker == baseline ? NewShot : PooledShot)},{calls},{bytes},{milliseconds:F4}"));
                }
            }
        }
    }
}
