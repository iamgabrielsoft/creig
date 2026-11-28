using CreigPlay.Core.Models;
using CreigPlay.Presentation.ViewModels;
using Xunit;

namespace CreigPlay.Presentation.Tests;

public sealed class TrackBannerViewModelTests
{
    [Fact]
    public void Update_PopulatesTitleArtistAndFormattedTimes()
    {
        var vm = new TrackBannerViewModel();
        var track = new TrackMetadata(new TrackId("1"), "Midnight Drive", "Neon Horizon", TimeSpan.FromSeconds(214));
        var progress = new PlaybackProgress(TimeSpan.FromSeconds(60), TimeSpan.FromSeconds(214), true, DateTimeOffset.UtcNow);

        vm.Update(new PlaybackStateSnapshot(track, progress, "Spotify"));

        Assert.Equal("Midnight Drive", vm.Title);
        Assert.Equal("Neon Horizon", vm.Artist);
        Assert.Equal("1:00", vm.PositionLabel);
        Assert.Equal("3:34", vm.DurationLabel);
    }
}
