# Actual verification - Homework 5

Verified on 2026-12-04 using Unity 6000.3.2f1 on Windows.

## Completed checks

- Branch p2p was created and pushed. EOS configuration is ignored before installation.
- Epic organization benesas, product Pong-benesas, Peer2Peer policy and PongP2P client were created with the owner's approvals.
- Five local Epic values and a locally generated encryption key were saved without printing secrets; the clipboard was cleared.
- The Windows Development player compiled successfully with the bundled EOS SDK and compatible FishyEOS source.
- Scene validation confirms active FishyEOS, SocketName FishyEOS, Auto Authenticate enabled and no manually saved EOSManager.
- Local helper checks passed; see local-validation.txt. Synthetic ID/event checks in that file are explicitly local unit checks.
- Two actual EOS host sessions authenticated, one with AllowRelays and one with ForceRelays applied before startup. Both created the LEFT paddle and obtained a real 32-character Product User ID.
- In both real sessions, Copy matched the actual ID exactly, Stop Host cleared the ID and Copy was blocked after stopping.
- Paddle, ball and score scripts have no Git differences from the starting project.

## Actual host results

| Host startup policy | Authentication / LEFT / Copy / Stop | Measured local host RTT | Remote peer route |
| --- | --- | --- | --- |
| AllowRelays | Passed | 0 ms | Not measured: no second PC |
| ForceRelays | Passed | 0 ms | Not measured: no second PC |

![Actual AllowRelays host](Evidence/AllowRelays/host.png)

![Actual ForceRelays host](Evidence/ForceRelays/host.png)

JSON results and whitelisted application log summaries are stored next to each screenshot. Raw SDK logs stay under ignored Temp, because authentication logs do not belong in a public submission.

The first-ever device login initially reported missing local device credentials, then FishyEOS created the device identity and authenticated successfully. The final captures use the established identity. The development-console overlay is hidden only after successful authentication in the optional probe.

## Packaging fixes

The obsolete FishyEOS Password enum case was removed for EOS SDK compatibility. An EOS-version assembly constraint lets the import installer compile first. The bundled EOS archive includes the required Windows bootstrapper tools. Optional SDK samples, documentation and debug symbols were omitted; source and native runtime code are unchanged. The old Unity Relay and Multiplayer Play Mode packages were removed from p2p; the old assignment remains on main.

## Not completed

- A real partner on a second PC, shared configuration, a match to 3 and two same-game screenshots.
- The guest's real HOST LEFT behavior after the host stops during a rally. The local message handler check does not prove this network case.
- Actual DirectConnection / RelayedConnection observations with a remote peer and measured guest RTT comparison. A host-only ForceRelays startup does not prove that a remote relay path was used.
- Exact matching with lecture Notes 5.1, 5.2 and 6; those notes were not supplied.
- Timely submission before the instructor's deadline; the deadline date was not supplied.

No single-PC result is presented as the required second-PC test.
