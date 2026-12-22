// SPDX-License-Identifier: AGPL-3.0-only
using System;
using System.IO;
using Xunit;
namespace Motif.Integration;
public sealed class MovementTests : IDisposable
{
    readonly DirectoryInfo temp=Directory.CreateTempSubdirectory("Motif-scan-");
    public void Dispose()=>temp.Delete(true);
    [Fact] public void CompactPrefersLoopsAndPreservesExplicitChoices()=>Plugin.CompactContract(temp.FullName);
    [Fact] public void HumAndSimilarNamesAreDistinct()=>Plugin.ClassifyContract();
    [Fact] public void MarkingAndAssigningAreIndependent()=>Plugin.MappingContract(temp.FullName);
    [Fact] public void NestedGroupsAndHiddenOptions()=>Plugin.ScanContract(temp.FullName);
    [Fact] public void MixedCaseManifest()=>Plugin.VariantContract(temp.FullName);
    [Fact] public void InvalidPathDoesNotHideSibling()=>Plugin.BrokenRowContract(temp.FullName);
    [Fact] public void OnlyUniqueActiveAssignmentsCount()=>Plugin.PriorContract(temp.FullName);
    [Fact] public void TenThousandEntries(){
        var result=Plugin.MovementBenchmark(temp.FullName);
        Console.WriteLine(result);
        File.WriteAllText(Path.Combine(AppContext.BaseDirectory,"movement-times.txt"),result);
    }
    [Fact] public void CorruptionLocksWritesAndPreservesBackup()=>Plugin.LinkLockContract(temp.FullName);
    [Fact] public void HiddenGroupsStayHiddenInSets()=>Plugin.HideContract(temp.FullName);
    [Fact] public void PerformanceCachePreservesExactMatchRules()=>Plugin.PriorCacheContract(temp.FullName);
}