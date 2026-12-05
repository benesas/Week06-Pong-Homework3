# Homework 5 - Your Star, on Epic's Road

Branch: **p2p**. Unity: **6000.3.2f1**.

This continues the working Week06 Pong. The host stays authoritative and the topology stays a star. FishyEOS changes the transport. `PaddleController`, `NetworkBall`, `BallSpawner` and `GameState` are unchanged from the starting commit. Old Unity Relay work and captures under Week06 are historical and do not prove an EOS test.

## Status and points

| Assignment requirement | Status |
| --- | --- |
| Work on p2p; ignore EOS configuration before installation | Done |
| Epic product, Peer2Peer client policy and client | Created: Pong-benesas, Pong-Peer2Peer, PongP2P; local configuration/authentication tracked in verification report |
| EOS Plugin and FishyEOS packages | EOS 6.3.1 bundled UPM archive and compatible FishyEOS 0.0.6 source; see provenance and compatibility notes |
| FishyEOS active, Socket Name FishyEOS, Auto Authenticate on | Configured by Week09 > Prepare P2P project |
| Host P2P, 32-character ID, Copy, Stop Host | Verified locally; real remote Join also verified on a second PC on 2026-12-05 |
| Connection monitoring and Force relay | Actual DirectConnection / 7 ms and RelayedConnection / 67 ms with the same host and guest; reversed-role repeat also recorded |
| Real second-PC partner match, two screenshots, HOST LEFT | Two-PC match, both 1:5 screenshots, active rally and actual guest HOST LEFT captured |
| Written answers and AI disclosure | Included below |

This is a prepared implementation, not a claim that all practical grading requirements have passed. No EOS Product User ID, DirectConnection/RelayedConnection result, partner match or RTT measurement has been fabricated. The sheet assigns no Step 5 points for a same-PC test. The date of the 12:00 deadline was not supplied, so timely submission is unverified.

## Open and run

1. Clone the repository and select branch `p2p`. Add the repository root in Unity Hub and use Unity 6000.3.2f1.
2. Let Package Manager install the bundled EOS UPM archive and the Unity dependencies. The compatible FishyEOS source is already included under Assets. The archive was produced from the assignment Git source with Git LFS; its consumer does not need to download that large repository again.
3. If importing the unitypackage into the previous project, select **Week09 > Install EOS packages**, wait for compilation, then **Week09 > Prepare P2P project**.
4. Follow [Epic account and configuration setup](EPIC_SETUP.md). Enter credentials only in **EOS Plugin > EOS Configuration**. Product Version is **1.0**. With EOS Plugin 6.3.1 the product, client and deployment are grouped separately; select the configured client and deployment for the Windows platform.
5. Select **Week09 > Validate local EOS configuration**. This checks the local fields without printing their values; only a real connection verifies the credentials.
6. Open `Assets/Scenes/Pong.unity`, enter Play Mode and press **Host P2P**. The old **Start Host** button invokes the same EOS host path.
7. After the server reaches Started, the HUD reads **MY ID** from `LocalProductUserId`. Press **Copy** and paste into a text file to verify it matches all 32 characters. Send it to your partner.
8. Your partner uses the same branch and the privately shared local EOS folder on a second PC, pastes the host ID and presses **Join P2P**.
9. W/S or Up/Down moves and Space serves. Play to 3 points. Capture both actual windows with score and RTT.
10. During another rally, press **Stop Host**. Verify **HOST LEFT** appears on the guest and both players return to the connection buttons.

No EOSManager is saved in the scene; FishyEOS creates its runtime manager. The old IP/join-code flow belongs to `main`. Do not run the Week06 local-bot menu on this branch.

## Step 1 - Epic product

Create a free EOS product named `Pong-benesas`. In Product Settings > Clients, create a client policy with type **Peer2Peer**, then create a client using that policy. Keep the five required values in the local configuration. The product, Peer2Peer policy and client were created in the Developer Portal. EOS Standard Services agreements were accepted after explicit account-owner approval. Local configuration and live authentication are separate checks.

The ignored folder is `Assets/StreamingAssets/EOS/`. Its `.meta` and an alternate EOS Resources directory are also ignored. Verify exclusion using:

```text
git check-ignore Assets/StreamingAssets/EOS/eos_product_config.json
git ls-files Assets/StreamingAssets/EOS
git status --short
```

The second command must print no tracked EOS files. Do not add the ignored folder with `git add -f`.

## Step 2 - Packages and local keys

- EOS Plugin: `https://github.com/EOS-Contrib/eos_plugin_for_unity_upm.git#a8d08da90ca03ec5284b46e5190a1c6ee24a184a` (6.3.1).
- FishyEOS upstream: `https://github.com/ETdoFresh/FishyEOS.git?path=/FishNet/Plugins/FishyEOS#1be0b553fb083129a6bcebc7a9ffed8256c186a5` (0.0.6). Compatible source is included under `Assets/FishNet/Plugins/FishyEOS`; see [the one-line SDK compatibility fix](FISHYEOS_COMPATIBILITY.md).

The exact EOS source is supplied as `Assets/Week09/Packages/EOSPlugin-6.3.1.tgz`, referenced by the manifest and installed by `Week09Dependencies` after asset-package import. See [archive provenance](EOS_PACKAGE_PROVENANCE.md). FishyEOS is included as compatible source, so do not additionally install its unpatched Git package. This avoids upstream changes and the removed Password enum compiler error. A public asset package deliberately excludes the local EOS configuration and cannot authenticate until it is configured locally.

## Step 3 - Change the road

**1. Which scripts changed in this step?** The editor setup selects FishyEOS on the existing NetworkManager and configures its transport fields; the paddle, ball and score scripts do not change.

**2. Why is Start Host slower?** EOS initializes its platform, obtains or creates the device identity and authenticates it through Connect before FishyEOS can start the host and its local player.

`ServerBootstrap` is disabled in this scene because its old dedicated UDP auto-start does not belong to this peer-hosted branch. Host startup is driven by the HUD. The host's local client starts after the server reaches Started, ensuring its ID and the peer observer are ready.

## Step 4 - ID and Copy

`HostP2P` and `JoinP2P` use the active FishyEOS transport. `_myId` is assigned only in `OnServerState` after Started. `CopyMyId` writes exactly that value to `GUIUtility.systemCopyBuffer`. Stop clears `_myId`. Guest input is trimmed and must contain 32 hexadecimal characters; IP addresses and six-letter join codes are rejected.

Real ID display, exact clipboard Copy and ID cleanup after Stop were verified in two actual EOS host sessions. See VERIFICATION.md and the actual host captures. Remote Join was verified on a second PC on 2026-12-05; see the Step 5 captures below.

## Step 5 - Partner test and star answers

**1. What did the guest type instead of an IP?** The guest pasted the host's 32-character EOS Product User ID, 00024d2f15484dd7aef6523d8a4bbbcd, and joined from the second PC.

**2. Why does the guest game ending when the host stops prove a star?** In the actual reversed-role test, stopping the host ended the guest session and displayed HOST LEFT. Every guest depends on its connection to the central authoritative host, so the session cannot continue through guest-to-guest links; this is a star.

**3. A third player joins as a spectator: how many links?** With three total participants (host, guest and the new spectator), the star has **2** connections and a full mesh has **3**; generally a star has `n - 1` and a mesh has `n(n - 1)/2` connections. If “third player” instead means a third guest in addition to the host, four participants give 3 star links and 6 mesh links.

### Actual connection record - 2026-12-05

| Field | Actual result |
| --- | --- |
| Host and guest computers | Two Windows PCs; the student operated the second PC |
| Matching private EOS configuration | Same privately shared Windows build/configuration; actual EOS connection succeeded |
| Host / guest roles | Host LEFT; guest RIGHT |
| Shared ball and score | Both submitted captures show the same court state and LEFT 1 : 5 RIGHT; the match passed 3 points |
| AllowRelays route | DirectConnection, confirmed by the host's actual peer notification |
| Guest RTT | 7 ms in the guest capture |
| Host HUD RTT | 33 ms in the live host capture; this differs from the assignment's expected local host RTT 0 and is not substituted for guest RTT |
| Stop Host | Verified after reversing roles: the remote host stopped, the guest returned to connection buttons and displayed HOST LEFT; see the screenshot and guest log below |
| Initial device-login message | The guest capture retains the initial missing-device-credentials console message, although the game subsequently connected and played successfully |
| Host screenshot | [Same-game host, score 1:5](Evidence/TwoPC/AllowRelays/allowrelays-host-score-1-5.png) |
| Guest screenshot | [Same-game guest, score 1:5, RTT 7 ms](Evidence/TwoPC/AllowRelays/allowrelays-guest-score-1-5.png) |

![Actual host on the first PC, 1:5](Evidence/TwoPC/AllowRelays/allowrelays-host-score-1-5.png)

![Actual guest on the second PC, 1:5 and 7 ms](Evidence/TwoPC/AllowRelays/allowrelays-guest-score-1-5.png)

The images are the original supplied captures. The guest's development-console message is retained; neither capture is edited to remove it. See the adjacent connection summary and observed-results JSON. The follow-up ForceRelays measurement and real HOST LEFT capture are recorded below.

### Actual host-leave follow-up

Roles were reversed so the student's second PC hosted and this PC joined as the RIGHT guest. An active rally was captured, then the remote host stopped. The guest returned to the connection buttons, removed its local paddle and displayed **HOST LEFT**. The actual guest application log also records `[P2P] HOST LEFT`.

![Actual guest after the remote host stopped](Evidence/TwoPC/ReversedRoles/guest-host-left.png)

See [all test evidence](Evidence/TwoPC/README.md) and [machine-readable observations](Evidence/TwoPC/test-results.json).

## Step 6 - Direct or relayed

`WatchConnections` registers `AddNotifyPeerConnectionEstablished` for the logged-in local Product User ID and the FishyEOS socket. `OnPeer` logs the peer ID and `NetworkType`, producing `[P2P] <id>: DirectConnection` or `RelayedConnection`. Notification IDs are removed on stop and destruction. The host subscribes after Started before a remote guest joins; the guest also subscribes after its connection starts.

At the start of **both** HostP2P and JoinP2P, before starting a FishNet connection, `ConfigureRelay` applies `SetRelayControl` with **AllowRelays** or **ForceRelays**. The toggle is available only while stopped. Stop both PCs before changing it and use the same setting on both.

| Setting | Actual host Console line | Actual guest RTT |
| --- | --- | --- |
| AllowRelays | `[P2P] 0002ec6291084a8a9121283708f10338: DirectConnection` | **7 ms**, observed in the guest screenshot |
| ForceRelays | `[P2P] 0002ec6291084a8a9121283708f10338: RelayedConnection` | **67 ms**, observed in the guest screenshot with the original host/guest roles |

![Original-role relay host](Evidence/TwoPC/ForceRelays/host-relayed.png)

![Original-role relay guest, 67 ms](Evidence/TwoPC/ForceRelays/guest-rtt-67ms.png)

A repeat with roles reversed also showed RelayedConnection on the host and 100 ms on the guest. After returning to AllowRelays with those same reversed roles, the host showed DirectConnection and the guest HUD displayed 0 ms; that display is retained as observed and is not proof of exactly zero physical network latency. The original-role 7 ms / 67 ms pair is the primary comparison above.

**1. Which road was faster, and why?** With the same original host/guest roles, DirectConnection displayed 7 ms and RelayedConnection displayed 67 ms, so the direct route had the lower observed RTT by 60 ms. Avoiding the relay detour is consistent with this result, but these HUD samples are not a controlled benchmark or a guarantee that direct is always faster.

**2. What does direct reveal that a relay hides?** A direct peer can learn the other peer's public network IP address; forcing relay prevents exposing that address directly to the other player.

**3. Which setting for strangers?** Use ForceRelays for greater peer IP privacy and more predictable NAT traversal, accepting the possible extra latency and relay cost in the route; it does not remove the authoritative host's ability to cheat.

## Verification

See [the verification report](VERIFICATION.md) for checks actually performed and the remaining external requirements. The Step 5 images, HOST LEFT screenshot and both Step 6 rows are actual recorded observations. Remaining limitations are listed in the verification report.

## AI help

AI help: Codex inspected HW5 and upstream source code, wrote the ConnectionHud EOS integration, package/setup/validation helpers and English documentation, and ran the recorded local checks. On 2026-12-05 the student operated the second PC, while Codex monitored the host log, attempted host keyboard input and helped run the real remote connection test; the student supplied both same-score screenshots and the remote host/guest captures. Codex then joined as a guest, recorded real relay RTT and an active rally, and captured HOST LEFT after the student stopped the remote host. Lecture Notes 5.1, 5.2 and 6 were not supplied, so the implementation is based on the assignment requirements and the pinned package APIs rather than verified copies of the lecture snippets. The student must study, type/review as required by the instructor, and be able to explain the submitted code.

## References

- [FishyEOS source](https://github.com/ETdoFresh/FishyEOS)
- [EOS Plugin for Unity UPM source](https://github.com/EOS-Contrib/eos_plugin_for_unity_upm)
- [Epic client and client policy setup](https://dev.epicgames.com/docs/epic-online-services/eos-fundamentals/client-and-client-policy/client-policy-guide)
- [Epic P2P guide](https://dev.epicgames.com/docs/epic-online-services/multiplayer/nat-p2p-interface/p2p-guide/p2p-intro)
