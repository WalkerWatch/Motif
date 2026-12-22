// SPDX-License-Identifier: AGPL-3.0-only
using System;
using System.IO;
using Xunit;
namespace Motif.Integration;
public sealed class ScheduleTests : IDisposable
{
    readonly DirectoryInfo temp=Directory.CreateTempSubdirectory("Motif-booking-");
    public void Dispose()=>temp.Delete(true);
    [Fact] public void BookingLifecycle()=>Plugin.BookingLifecycle(temp.FullName);
    [Fact] public void InvalidBookings()=>Plugin.InvalidBookings(temp.FullName);
    [Fact] public void FailedWrites()=>Plugin.FailedWrites(temp.FullName);
    [Fact] public void HousingRoutes()=>Plugin.HousingRoutes(temp.FullName);
    [Fact] public void LayoutAndFolders()=>Plugin.LayoutAndFolders(temp.FullName);
    [Fact] public void WizardAudio()=>Plugin.WizardAudio(temp.FullName);
}