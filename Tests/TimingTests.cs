// SPDX-License-Identifier: AGPL-3.0-only
using System;
using static Motif.Plugin;
using Xunit;
using static Xunit.Assert;

namespace Motif.Tests;

public sealed class TimingTests
{
    [Fact]
    public void ExpressionsFollowTheBlockAndReplaceAtExactOffsets()
    {
        var dance=new Move(216,"dance",100,500);
        var edit=dance.WithExpression(499,3).WithExpression(0,1).WithExpression(499,2);
        Empty(dance.Expressions);
        Equal(dance,dance with{Expressions=new ExpressionCue[0]});
        var copy=edit with{Expressions=[..edit.Expressions]};
        Equal(edit,copy);
        Equal(edit.GetHashCode(),copy.GetHashCode());
        NotEqual(edit,copy.WithExpression(0,3));
        NotEqual(edit,copy with{At=500});
        False(edit.Equals((Move)null!));
        Equal(new ExpressionCue(0,1),edit.Expressions[0]);
        Equal(new ExpressionCue(499,2),edit.Expressions[1]);
        Equal(2,edit.Expressions.Length);
        Throws<ArgumentOutOfRangeException>(()=>dance.WithExpression(-1,1));
        Throws<ArgumentOutOfRangeException>(()=>dance.WithExpression(500,1));
    }

    [Fact]
    public void NoSpeedKeysPreserveRealTime() => Equal(3000d, new Curve([], [1000]).Elapsed(0, 3000));

    private static Curve At(int percent) => new([new(0, percent)], []);
    private static Curve Ramp() => new([new(0, 200, 2000)], []);
    private static Move Block() => new(1, "A", 1000, 2000, LoopMs: 9000)
        { Timing = TimingMode.Fit, Range = new(500, 3500) };
    private static Curve Fit() => new([new(0, 75)], [], [Block()]);

    [Fact]
    public void NormalTime() => Equal(4000d, At(100).Elapsed(200, 4200));

    [Fact]
    public void FreezeHoldsTheFrameAndResumesAfterALongGap()
    {
        var curve=new Curve([new(500,0),new(15000,100)],[]);
        Equal(500d,curve.Elapsed(0,14000));
        Equal(15500,PassLength(curve,0,1000));
        Equal(15500,curve.Finish(0,1000,1000,20000));
        Equal(100000,PassLength(At(1),0,1000));
        Equal(0,PassLength(At(0),0,1000));
    }

    [Fact]
    public void RampIntoFreezeAndResetAtNextMovement()
    {
        var curve=new Curve([new(0,0,2000,true)],[0,5000]);
        Equal(50f,curve.Value(1000));
        Equal(0f,curve.Value(3000));
        Equal(1000d,curve.Elapsed(0,5000));
        Equal(100f,curve.Value(5000));
    }

    [Fact]
    public void SlowLoop() => Equal(16000, PassLength(At(75), 0, 12000));

    [Fact]
    public void FastLoop() => Equal(6000, PassLength(At(200), 0, 12000));

    [Fact]
    public void FractionRoundsUp() => Equal(6452, PassLength(At(186), 0, 12000));

    [Fact]
    public void UnknownLoop() => Equal(0, PassLength(At(75), 0, 0));

    [Fact]
    public void NegativeStart() => Equal(0, PassLength(At(100), -1, 2000));

    [Fact]
    public void TooCloseToClockLimit() => Equal(0, PassLength(At(100), int.MaxValue - 50, 1000));

    [Fact]
    public void RampMidpoint() => Equal(150f, Ramp().Value(1000));

    [Fact]
    public void RampArea() => Equal(3000d, Ramp().Elapsed(0, 2000));

    [Fact]
    public void SeekIntoRamp() => Equal(3750d, Ramp().Elapsed(1000, 3000));

    [Fact]
    public void InterruptedRamp() => Equal(1250d, new Curve([new(0, 200, 2000), new(1000, 75)], []).Elapsed(0, 1000));

    [Fact]
    public void LocalReset() => Equal(100f, new Curve([new(0, 75, 0, true)], [500]).Value(500));

    [Fact]
    public void CueOverridesReset() => Equal(150f, new Curve([new(0, 75, 0, true), new(500, 150)], [500]).Value(500));

    [Fact]
    public void FinishAtBoundary() => Equal(2000L, At(100).Finish(0, 2000, 2000, 8000));

    [Fact]
    public void FinishRespectsLimit() => Equal(2600L, At(100).Finish(0, 2100, 2000, 2600));

    [Fact]
    public void NextWholeLoop() => Equal(4000L, At(50).Finish(0, 2100, 2000, 8000));

    [Fact]
    public void ShortestTrim() => True(new DanceRange(250, 500).Fits(500));

    [Fact]
    public void ShortTrimRejected() => False(new DanceRange(250, 499).Fits(500));

    [Fact]
    public void OutsideSource() => False(new DanceRange(100, 1200).Fits(1199));

    [Fact]
    public void NegativeTrim() => False(new DanceRange(-1, 500).Fits(500));

    [Fact]
    public void WrapAtTrimEnd() => Equal(500d, new DanceRange(500, 1500).Position(1000));

    [Fact]
    public void BeforeTrim() => Equal(500d, new DanceRange(500, 1500).Position(-10));

    [Fact]
    public void FitUsesTrim() => Equal(150f, Fit().Value(1000));

    [Fact]
    public void FitEndsExclusively() => Equal(75f, Fit().Value(3000));

    [Fact]
    public void FitOnlyOverridesOverlap() => Equal(3000d, Fit().Elapsed(1500, 4000));

    [Fact]
    public void LegacyFull() => Equal(TimingMode.Full, ModeOf(new(1, "A", 0, 2000, LoopMs: 2000)));

    [Fact]
    public void LegacyFixed() => Equal(TimingMode.Fixed, ModeOf(new(1, "A", 0, 2000)));

    [Fact]
    public void ExplicitFit() => Equal(TimingMode.Fit, ModeOf(Block()));
}