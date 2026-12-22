// SPDX-License-Identifier: AGPL-3.0-only
using System;
using System.IO;
using Xunit;
namespace Motif.Integration;
[CollectionDefinition("Studio",DisableParallelization=true)]
public sealed class StudioCollection {}
[Collection("Studio")]
public sealed class ExperienceTests : IDisposable
{
    readonly DirectoryInfo temp=Directory.CreateTempSubdirectory("Motif-experience-");
    public void Dispose()=>temp.Delete(true);
    [Fact] public void RealConstructorRegistersAndUnregistersOnce()=>Plugin.Lifecycle(temp.FullName);
    [Fact] public void ArtistScreens()=>Plugin.ArtistPages(Path.TrimEndingDirectorySeparator(AppContext.BaseDirectory),temp.FullName);
    [Theory]
    [InlineData("ID3v3")]
    [InlineData("ID3v4")]
    [InlineData("FLAC")]
    [InlineData("Vorbis")]
    [InlineData("Opus")]
    [InlineData("RIFF")]
    [InlineData("MP4")]
    public void Metadata(string format)=>Plugin.MetadataContract(temp.FullName,format);
    [Fact] public void FreePlayShuffleAndFilter()=>Plugin.ShuffleContract(temp.FullName);
    [Theory]
    [InlineData("loop","looped")]
    [InlineData("late","missed")]
    [InlineData("changed","changed")]
    [InlineData("interrupted","interrupted")]
    [InlineData("decline","declined")]
    [InlineData("error","failed")]
    [InlineData("timeout","3 seconds")]
    [InlineData("observed","Observed emote 174")]
    public void TimedSwitchSendsAtMostOnce(string outcome,string expected)=>Plugin.SwitchOutcome(outcome,expected);
}