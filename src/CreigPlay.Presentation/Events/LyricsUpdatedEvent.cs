using CreigPlay.Core.Models;

namespace CreigPlay.Presentation.Events;

public sealed record LyricsUpdatedEvent(TrackId TrackId, LyricDocument Document);
