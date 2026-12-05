# Homework 5 - Pong with Epic P2P

Use branch **p2p** and **Unity 6000.3.2f1**. Open `Assets/Scenes/Pong.unity`.

- [Assignment steps and written answers](Week09/README.md)
- [Actual verification results and remaining requirements](Week09/VERIFICATION.md)
- [Epic configuration guide](Week09/EPIC_SETUP.md)
- [FishyEOS SDK compatibility fix](Week09/FISHYEOS_COMPATIBILITY.md)
- [Bundled EOS package provenance](Week09/EOS_PACKAGE_PROVENANCE.md)

The host-authoritative star is preserved. This branch changes the transport to FishyEOS and adds Host P2P, Join P2P, MY ID / Copy, connection-type reporting and Force relay. Paddle, ball and score logic is unchanged from the starting project.

The EOS plugin is installed from the bundled UPM archive, and the compatible FishyEOS source is included. Select **Week09 > Prepare P2P project** after dependencies finish compiling. Enter your own product configuration locally using **EOS Plugin > EOS Configuration**. The local EOS credential folder is deliberately excluded from Git and public packages.

The Epic product and Peer2Peer client were created. A real two-PC session was recorded on 2026-12-05: both captures show score 1:5, host LEFT and guest RIGHT; AllowRelays used DirectConnection and the guest displayed 7 ms. The same-role ForceRelays session used RelayedConnection and the guest displayed 67 ms. A reversed-role follow-up captured an active rally and actual HOST LEFT after the remote host stopped; both the screenshot and guest log are included. The live host HUD displayed 33 ms, rather than the assignment expected 0; the verification report records this limitation.

The previous Unity Relay assignment remains on **main**. Old Week06 documentation and evidence in this branch are historical.

Public asset package: [Week09 Pong P2P](Deliverables/Week09_Pong_P2P.unitypackage). It contains the source and the updated evidence/documentation, with private EOS configuration excluded.
