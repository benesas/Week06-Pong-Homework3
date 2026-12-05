# Actual verification - Homework 5

Local build verified on 2026-12-04; two-PC observations added on 2026-12-05. Using Unity 6000.3.2f1 on Windows.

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

## Earlier single-PC host checks - 2026-12-04

| Host startup policy | Authentication / LEFT / Copy / Stop | Measured local host RTT | Remote peer route |
| --- | --- | --- | --- |
| AllowRelays | Passed | 0 ms | Not measured: no second PC |
| ForceRelays | Passed | 0 ms | Not measured: no second PC |

![Actual AllowRelays host](Evidence/AllowRelays/host.png)

![Actual ForceRelays host](Evidence/ForceRelays/host.png)

JSON results and whitelisted application log summaries are stored next to each screenshot. Raw SDK logs stay in local work or ignored Logs directories, because authentication logs do not belong in a public submission.

The first-ever device login initially reported missing local device credentials, then FishyEOS created the device identity and authenticated successfully. The final captures use the established identity. The development-console overlay is hidden only after successful authentication in the optional probe.

## Actual two-PC observations - 2026-12-05

The student opened the privately shared Windows player on a second PC. The host authenticated with Product User ID 00024d2f15484dd7aef6523d8a4bbbcd; the remote peer ID recorded by the host was 0002ec6291084a8a9121283708f10338.

- The real host log reports `[P2P] 0002ec6291084a8a9121283708f10338: DirectConnection` under AllowRelays.
- Both original supplied images show LEFT 1 : 5 RIGHT, the same court state, host LEFT and guest RIGHT. The match passed 3 points.
- The actual guest HUD shows 7 ms. The live host HUD shows 33 ms, rather than the assignment's expected host RTT 0. The earlier host-only probes showed 0 ms; these are separate observations.
- Host shutdown was verified in a reversed-role follow-up: the local guest observed an active rally, then the remote host stopped. The guest returned to connection buttons and displayed HOST LEFT. Its actual application log also records `[P2P] HOST LEFT`; the screenshot and whitelisted log are included.
- Under ForceRelays with the original roles, the actual host log and capture show RelayedConnection and the supplied guest capture shows 67 ms. The comparable original-role AllowRelays guest capture shows 7 ms and the host reports DirectConnection.
- In a reversed-role repeat, the host capture shows RelayedConnection and the local guest shows 100 ms. With those reversed roles retained and AllowRelays restored, the host shows DirectConnection and the guest HUD shows 0 ms. This extra displayed-zero observation is not interpreted as exactly zero physical latency.
- The guest capture contains an initial missing-device-credentials console message. The successful connection and shared score occurred afterward; the original image is retained without alteration.

![Actual two-PC host, score 1:5](Evidence/TwoPC/AllowRelays/allowrelays-host-score-1-5.png)

![Actual second-PC guest, score 1:5, RTT 7 ms](Evidence/TwoPC/AllowRelays/allowrelays-guest-score-1-5.png)

Recorded evidence is under Evidence/TwoPC/AllowRelays, including the whitelisted connection log and observed-results JSON. No raw authentication log or private configuration is included.

## Completed follow-up evidence

| Setting, original roles | Actual host route | Actual guest RTT |
| --- | --- | --- |
| AllowRelays | DirectConnection | 7 ms |
| ForceRelays | RelayedConnection | 67 ms |

The same original host and guest were used for those two rows. Direct had the lower displayed RTT by 60 ms in the captured samples. These observations are not a repeated statistical latency benchmark.

![Actual original-role relay host](Evidence/TwoPC/ForceRelays/host-relayed.png)

![Actual original-role relay guest, 67 ms](Evidence/TwoPC/ForceRelays/guest-rtt-67ms.png)

![Actual reversed-role guest after host stopped](Evidence/TwoPC/ReversedRoles/guest-host-left.png)

The reversed host screenshots confirm both route types. The corresponding local guest captures show 100 ms with ForceRelays and a displayed 0 ms with AllowRelays. Original supplied PNGs and whitelisted logs are linked from [the evidence index](Evidence/TwoPC/README.md); [test-results.json](Evidence/TwoPC/test-results.json) separates roles and samples.

## Packaging fixes

The obsolete FishyEOS Password enum case was removed for EOS SDK compatibility. An EOS-version assembly constraint lets the import installer compile first. The bundled EOS archive includes the required Windows bootstrapper tools. Optional SDK samples, documentation and debug symbols were omitted; source and native runtime code are unchanged. The old Unity Relay and Multiplayer Play Mode packages were removed from p2p; the old assignment remains on main.

## Remaining limitations

- The live host HUD displayed 33 ms rather than the assignment example's 0 ms; a reversed-role direct guest HUD also displayed 0 ms. The report preserves the observed values without claiming a physically zero-latency connection.
- Exact matching with lecture Notes 5.1, 5.2 and 6; those notes were not supplied.
- Timely submission before the instructor's deadline; the deadline date was not supplied.

The two-PC observations are separated from the earlier single-PC checks. The real two-PC match, both route types, measured guest RTT samples and HOST LEFT follow-up now have recorded evidence. Deadline and lecture-note matching remain unverified.
