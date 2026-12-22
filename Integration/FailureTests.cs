// SPDX-License-Identifier: AGPL-3.0-only
using System;
using System.IO;
using Xunit;
namespace Motif.Integration;
public sealed class FailureTests : IDisposable
{
    readonly DirectoryInfo temp=Directory.CreateTempSubdirectory("Motif-recovery-");
    public void Dispose()=>temp.Delete(true);
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void EarlyDeviceStopDoesNotAdvance(bool paused)=>Plugin.DeviceLost(temp.FullName,paused);
    [Fact] public void MissingLockedAndRestoredTrack()=>Plugin.TrackFailure(temp.FullName);
    [Fact] public void DeferredRedirectRecovery()=>Plugin.RedirectFailure(temp.FullName);
    [Fact] public void ManualMovementEndsLocalSet()=>Plugin.ManualFailure(temp.FullName);
    [Fact] public void NaturalJoinAndLateFault()=>Plugin.NaturalJoin(temp.FullName);
}