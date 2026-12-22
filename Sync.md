> Historical design for the local group rehearsal simulator. For live broadcasts see [relay notes](relay/README.md) and the [user guide](Motif-Wiki.md).

Group timing v1

Conductor broadcasts full Beat snapshots to IBeatLink instances every 100 ms and on pause or timeline discontinuities. Followers bind to room and leader IDs and reject stale or reordered messages. Local delay links use a shared monotonic clock. Each dancer can evaluate a separate score against the projected position in a future build. Today both share the rehearsal score.

Before remote use add authenticated room membership and leader authority, session expiry and explicit stop, calibrated monotonic clock offsets, bounded wire parsing, participant consent, compatible score checks and drift measurements. Room IDs are not credentials. Keep follower data isolated from game actions.
