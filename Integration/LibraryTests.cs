// SPDX-License-Identifier: AGPL-3.0-only
using System;
using System.IO;
using System.Linq;
using Xunit;
namespace Motif.Integration;

public class LibraryTests
{
    static Playlist List(int n=4) => Playlist.Empty("test") with {
        Items = Enumerable.Range(0,n).Select(i=>new SongRef(Guid.NewGuid(),i+".wav")).ToArray()
    };

    [Fact]
    public void CopyAndMoveKeepOriginalAndAssignNewIdentities(){
        var list=List();
        var copy=list.Copy("second").Move(0,3);
        Assert.NotEqual(list.Id,copy.Id);
        Assert.False(copy.Favorite);
        Assert.Equal("0.wav",list.Items[0].RelativeFile);
        Assert.Equal("0.wav",copy.Items[3].RelativeFile);
        Assert.Empty(copy.Items.Select(x=>x.Id).Intersect(list.Items.Select(x=>x.Id)));
    }

    [Fact]
    public void ReplacingBookPreservesRecoverablePreviousVersion(){
        var dir=Directory.CreateTempSubdirectory();
        try {
            var path=Path.Combine(dir.FullName,"book.json");
            Assert.Empty(Book.Read(path).Lists);
            var a=List();
            new Book(1,[a]).Write(path);
            new Book(1,[a.Copy("B")]).Write(path);
            Assert.Equal("B",Book.Read(path).Lists[0].Name);
            Assert.Equal(a.Items,Book.Read(path+".bak").Lists[0].Items);
            Assert.False(File.Exists(path+".tmp"));
        } finally {dir.Delete(true);}
    }

    [Theory]
    [InlineData("null")]
    [InlineData("{\"Version\":2,\"Lists\":[]}")]
    [InlineData("{\"Version\":1}")]
    [InlineData("{\"Version\":1,\"Lists\":[null]}")]
    [InlineData("{\"Version\":1,\"Lists\":[{\"Name\":\" \"}]}")]
    [InlineData("{\"Version\":1,\"Lists\":[{\"Name\":\"A\"}]}")]
    [InlineData("{\"Version\":1,\"Lists\":[{\"Name\":\"A\",\"Items\":[null]}]}")]
    [InlineData("{\"Version\":1,\"Lists\":[{\"Name\":\"A\",\"Items\":[{}]}]}")]
    public void RejectInvalidBookWithoutOverwriting(string json){
        var path=Path.GetTempFileName();
        try {
            File.WriteAllText(path,json);
            Assert.Throws<InvalidDataException>(()=>Book.Read(path));
            Assert.Equal(json,File.ReadAllText(path));
        } finally {File.Delete(path);}
    }

    [Fact]
    public void ShuffleTogglePreservesConsumedPrefix(){
        var a=List();
        var q=new PlayQueue(a,1,false);
        q.SetShuffle(true);
        q.SetShuffle(true);
        Assert.Equal(a.Items.Take(2),q.Order.Take(2));
        Assert.True(q.Step(1,false));
        var played=q.Order.Take(3).ToArray();
        q.SetShuffle(false);
        Assert.Equal(played.Concat(a.Items.Except(played)),q.Order);
        Assert.Equal("0.wav",a.Items[0].RelativeFile);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void WrapNeverRepeatsAndBoundariesCanStop(bool shuffle){
        var a=List();
        var q=new PlayQueue(a,0,shuffle);
        Assert.Equal(a.Items[0],q.Order[0]);
        Assert.False(q.Step(-1,false));
        Assert.True(q.Step(-1,true));
        Assert.Equal(3,q.Index);
        Assert.False(q.Step(1,false));
        var last=q.Order[3];
        Assert.True(q.Step(1,true));
        Assert.NotEqual(last,q.Order[0]);
        Assert.Equal(0,q.Index);
        Assert.Empty(a.Items.Except(q.Order));
    }

    [Fact]
    public void ConsecutiveTwoTrackCyclesAlwaysAlternate(){
        var q=new PlayQueue(List(2),-1,true);
        for(int i=0;i<128;i++){
            var previous=q.Order[q.Index];
            Assert.True(q.Step(1,true));
            Assert.NotEqual(previous.Id,q.Order[q.Index].Id);
        }
    }

    [Fact]
    public void SingleTrackCanRepeat(){
        var q=new PlayQueue(List(1),-1,true);
        Assert.True(q.Step(1,true));
        Assert.Equal(0,q.Index);
    }
}
