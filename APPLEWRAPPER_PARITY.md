# AppleWrapper feature integration

WindowsLosslessSwitcher is the integration target. Improvements are carried over with
their actual evidence and constraints; private machine reports and unfinished probes are
not treated as shipped product features.

| Capability | Integration status | Remaining work |
| --- | --- | --- |
| Retry transient ALAC metadata failures | Upstream PR13 | Maintainer review |
| Correct integer-divisor rate preference | Upstream PR12 | Maintainer review |
| Retry bad clock/search/session detections | Upstream PR14–16 | Maintainer review |
| Background native source rate, shared-memory start boundary | Upstream PR17 | Live validation of this controller; reviewed Apple build coverage |
| Native setting, startup persistence, independent source/output display | Implemented | Combined Release/UI tests |
| Exact process/hold identity, one writer, raw journals and guarded rollback | Implemented | Controlled hotplug, sleep/wake and driver-delay testing |
| Separate streaming and download quality selectors | Implemented with an isolated worker and preview/recovery UI | Live validation of the C# adapter, localization and navigation |
| Sound Check/enhancer/crossfade/Atmos preference diagnostics | Read-only quality snapshot | Preferences do not establish actual PCM processing |
| Quality upgrade decisions preserving both depth and rate | Pure planner implemented | Trusted current-account/catalog/download evidence collection |
| Durable, deduplicated download intentions with pause/cancel | Local store and plans UI implemented | Apple's transfer executor; intent state is not Apple download state |
| Fresh Windows Wi-Fi/cost eligibility | Not integrated | Port native collector and conservative policy; no SSIDs |
| Output/process/layout-scoped rejection cache | Not integrated | Typed rejection classification, verified rollback and deadline-aware fallback |
| Source depth evidence and provenance | Unknown in native switching | Port read-only evidence without treating codec flags as verified PCM depth |
| Local package inventory and completeness | Not integrated | Consolidate bounded metadata readers with existing PlayCache/ALAC readers |
| Account binding and session/prompt observations | Not integrated | Private optional diagnostics; no passwords or entitlement assumptions |
| Automatic download replacement/account transfer | Unfinished in AppleWrapper | Requires reliable bindings, current session/cloud evidence and replacement transaction |
| Automatic cloud-session renewal | Unfinished in AppleWrapper | No working authentication repair to transfer |
| Native app capture | Developer-only diagnostic | Not required for audio operation; target verification still needs work |
| Installation, updates, startup ownership | Existing upstream implementation retained | Native payload hashes and graceful broker shutdown integrated |

The combined `codex/applewrapper-integration` fork branch is the place to test these
features together. Upstream submissions stay focused so maintainers can review and merge
them independently. A passing synthetic suite is code validation, not evidence of a
physical DAC's gap, bit-perfect output, current account entitlement or completed transfer.
