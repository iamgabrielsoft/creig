using CreigPlay.Core.Models;

namespace CreigPlay.Presentation.Events;

public sealed record TrackChangedEvent(TrackMetadata? Previous, TrackMetadata? Current);
