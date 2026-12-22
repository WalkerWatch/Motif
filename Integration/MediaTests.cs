// SPDX-License-Identifier: AGPL-3.0-only
using System;
using System.IO;
using Xunit;
namespace Motif.Integration;

// Each test owns a new directory. No real library, user media or playback device.
public sealed class MediaTests : IDisposable
{
    readonly DirectoryInfo temp = Directory.CreateTempSubdirectory("Motif-media-");
    public void Dispose() => temp.Delete(true);

    [Fact] public void SectionWrapsAndSeekStartsInsideTrim() => Plugin.SectionContract(temp.FullName);
    [Fact] public void StereoGainAndFadeArePerFrame() => Plugin.StereoContract(temp.FullName);
    [Fact] public void UnsupportedInputReleasesHandles() => Plugin.AudioErrorContract(temp.FullName);
    [Fact] public void ImportReportsDuplicatesAndFailures() => Plugin.ImportContract(temp.FullName);
    [Fact] public void OnlyPlayableCopiesAreReused() => Plugin.DuplicateContract(temp.FullName);
    [Fact] public void RemovedCopyReturnsWithoutDuplication() => Plugin.RestoreTrackContract(temp.FullName);
    [Fact] public void DamagedCatalogProtectsCopiesUntilValidReload() => Plugin.CatalogContract(temp.FullName);
    [Fact] public void DamagedPlaylistLocksWritesUntilRepair() => Plugin.BookContract(temp.FullName);
    [Fact] public void OutsideReferencesStayOutsideLibrary() => Plugin.PathContract(temp.FullName);
    [Fact] public void OnlyUnusedManagedCopiesCanBeDeleted() => Plugin.DeleteContract(temp.FullName);
    [Fact] public void MigrationRemapsAndPreservesOriginals() => Plugin.MigrationContract(temp.FullName);
    [Fact] public void InvalidMigrationNeverReplacesExistingFiles() => Plugin.MigrationGuardContract(temp.FullName);
    [Fact] public void MissingQueueStopsEvenOnRepeat() => Plugin.QueueErrorContract(temp.FullName);
    [Fact] public void FloatWaveGainClampsAtBothLimits() => Plugin.FloatContract(temp.FullName);
}