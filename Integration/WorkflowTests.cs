// SPDX-License-Identifier: AGPL-3.0-only
using System;
using System.IO;
using Xunit;
namespace Motif.Integration;
[Collection("Studio")]
public sealed class WorkflowTests : IDisposable
{
    readonly DirectoryInfo temp=Directory.CreateTempSubdirectory("Motif-workflows-");
    public void Dispose()=>temp.Delete(true);
    [Theory]
    [InlineData("normal")]
    [InlineData("reject")]
    [InlineData("external")]
    [InlineData("nochange")]
    [InlineData("labSync")]
    [InlineData("playerSyncTarget")]
    [InlineData("readerOff")]
    [InlineData("actorChanged")]
    [InlineData("loggedOut")]
    [InlineData("wrongIndex")]
    [InlineData("oversizePose")]
    [InlineData("missing")]
    [InlineData("lost")]
    public void CompatibleSpeed(string mode)=>Plugin.BridgeWorkflow(temp.FullName,mode);
    [Fact] public void PreviewReleasesOnInterruption()=>Plugin.PreviewWorkflow(temp.FullName);
    [Theory]
    [InlineData("library")]
    [InlineData("create")]
    [InlineData("rail"),InlineData("repeat"),InlineData("silent"),InlineData("picks")]
    [InlineData("gap"),InlineData("order"),InlineData("host"),InlineData("removed")]
    [InlineData("grid"),InlineData("pair"),InlineData("timing")]
    [InlineData("split")]
    public void Editor(string mode)=>Plugin.HierarchyUI(AppContext.BaseDirectory,temp.FullName,mode);
}