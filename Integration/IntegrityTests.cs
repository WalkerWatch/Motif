// SPDX-License-Identifier: AGPL-3.0-only
using System;
using System.IO;
using Xunit;
namespace Motif.Integration;
public sealed class IntegrityTests : IDisposable
{
    readonly DirectoryInfo temp=Directory.CreateTempSubdirectory("Motif-integrity-");
    public void Dispose()=>temp.Delete(true);

    [Theory]
    [InlineData(662)]
    [InlineData(6712)]
    [InlineData(710)]
    public void OldSetSurvivesEditAndMissingSong(int version)=>Plugin.OldSet(temp.FullName,version);

    [Theory]
    [InlineData(".bak")]
    [InlineData(".tmp")]
    public void ColdStartKeepsRecoveryFiles(string suffix)=>Plugin.OrphanCatalogs(temp.FullName,suffix);

    [Fact] public void StaleEditorCannotReplaceNewChoreography()=>Plugin.ConcurrentSets(temp.FullName);
    [Fact] public void InterruptedReplaceKeepsDraftAndBackup()=>Plugin.LockedSets(temp.FullName);
    [Fact] public void InvalidPlaylistNeverReachesDisk()=>Plugin.InvalidList(temp.FullName);
    [Fact] public void InvalidMappingNeverReachesDisk()=>Plugin.InvalidMapping(temp.FullName);
    [Fact] public void PreserveUnfinishedDraft()=>Plugin.InterruptedDraft(temp.FullName);
    [Fact] public void FutureVersionIsReadOnly()=>Plugin.FutureSets(temp.FullName);
}
