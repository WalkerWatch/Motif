// SPDX-License-Identifier: AGPL-3.0-only
using System;
using System.IO;
using Xunit;
namespace Motif.Integration;
public sealed class StartupTests : IDisposable
{
    readonly DirectoryInfo temp=Directory.CreateTempSubdirectory("Motif-start-");
    public void Dispose()=>temp.Delete(true);
    [Theory]
    [InlineData("browser.json","{")]
    [InlineData("assignments.json","[")]
    [InlineData("assignments.json","[null]")]
    [InlineData("browser.json","null")]
    public void PreserveDamagedFile(string name,string data)=>Plugin.StartupDamage(temp.FullName,name,data);
    [Fact] public void RestorePreferences()=>Plugin.StartupPreferences(temp.FullName);
    [Fact] public void ConflictingBackupAndLockedAssignments()=>Plugin.StartupConflict(temp.FullName);
    [Fact] public void UnloadDespiteFailedCancellation()=>Plugin.ShutdownContract(temp.FullName);
}