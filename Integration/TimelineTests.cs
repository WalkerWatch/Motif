// SPDX-License-Identifier: AGPL-3.0-only
using Xunit;
namespace Motif.Integration;
public class TimelineTests
{
    [Fact] public void PerformanceCuesRespectConsentTimingAndChannels()=>Plugin.StageContract();
    [Fact] public void SelectedBlockInsertionRipplesOnlyWhenNeeded()=>Plugin.InsertContract();
    [Fact] public void PlayheadInsertionRespectsOccupiedSpace()=>Plugin.GapContract();
    [Fact] public void BothHandlesRespectNeighborsAndUndo()=>Plugin.ResizeContract();
    [Fact] public void FitRejectsSpeedsAboveDouble()=>Plugin.FitContract();
    [Fact] public void SnappingAndTrackSelectionRespectBoundaries()=>Plugin.SnapContract();
    [Fact] public void InvalidEditsPreserveBoundedHistory()=>Plugin.HistoryContract();
    [Fact] public void RippleTrimRoundTripsAndProtectsCuts()=>Plugin.TrimContract();
    [Fact] public void SplitAndRepeatRespectTimingAndSpace()=>Plugin.PhraseContract();
    [Fact] public void MovingMarkersAndRatesPreservesSelection()=>Plugin.MarkerContract();
    [Fact] public void ReorderingSongsIsUndoable()=>Plugin.TrackContract();
    [Fact] public void ExtremeEditsCannotCorruptDraft()=>Plugin.TimelineLimits();
}
