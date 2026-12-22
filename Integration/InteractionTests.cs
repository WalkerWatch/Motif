// SPDX-License-Identifier: AGPL-3.0-only
using System;
using System.IO;
using Xunit;
namespace Motif.Integration;
[Collection("Studio")]
public sealed class InteractionTests : IDisposable
{
    readonly DirectoryInfo temp=Directory.CreateTempSubdirectory("Motif-controls-");
    public void Dispose()=>temp.Delete(true);
    [Theory]
    [InlineData(820)]
    [InlineData(1260)]
    public void DragWaveform(int width)=>Plugin.WaveGestures(Path.TrimEndingDirectorySeparator(AppContext.BaseDirectory),temp.FullName,width);
    [Fact] public void AudienceTargetAndTiming()=>Plugin.AudienceGestures(Path.TrimEndingDirectorySeparator(AppContext.BaseDirectory),temp.FullName);
    [Theory]
    [InlineData(700)]
    [InlineData(1250)]
    public void SetDropAndReview(int width)=>Plugin.SetDragReview(Path.TrimEndingDirectorySeparator(AppContext.BaseDirectory),temp.FullName,width);
    [Fact] public void TrimPreviewAndUndo()=>Plugin.TrimGestures(Path.TrimEndingDirectorySeparator(AppContext.BaseDirectory),temp.FullName);
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void RunSetChoicesAndMini(bool live)=>Plugin.RunChoices(Path.TrimEndingDirectorySeparator(AppContext.BaseDirectory),temp.FullName,live);
    [Theory]
    [InlineData("key")]
    [InlineData("prior")]
    [InlineData("marker")]
    [InlineData("ramp")]
    public void ProtectTrimBoundary(string kind)=>Plugin.CutProtection(kind);
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void EditingAndQueue(bool guided)=>Plugin.EditAndQueue(Path.TrimEndingDirectorySeparator(AppContext.BaseDirectory),temp.FullName,guided);
}