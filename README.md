# Homework 5 - Pong with Epic P2P

Use branch **p2p** and **Unity 6000.3.2f1**. Open `Assets/Scenes/Pong.unity`.

- [Assignment steps and written answers](Week09/README.md)
- [Actual verification results and remaining requirements](Week09/VERIFICATION.md)
- [Epic configuration guide](Week09/EPIC_SETUP.md)
- [FishyEOS SDK compatibility fix](Week09/FISHYEOS_COMPATIBILITY.md)
- [Bundled EOS package provenance](Week09/EOS_PACKAGE_PROVENANCE.md)

The host-authoritative star is preserved. This branch changes the transport to FishyEOS and adds Host P2P, Join P2P, MY ID / Copy, connection-type reporting and Force relay. Paddle, ball and score logic is unchanged from the starting project.

The EOS plugin is installed from the bundled UPM archive, and the compatible FishyEOS source is included. Select **Week09 > Prepare P2P project** after dependencies finish compiling. Enter your own product configuration locally using **EOS Plugin > EOS Configuration**. The local EOS credential folder is deliberately excluded from Git and public packages.

The Epic product and Peer2Peer client were created. A real second-PC partner test and measured Direct/Relay comparison remain pending because a second computer is unavailable. No old Week06 screenshot or synthetic local check proves those requirements. Read the verification report before claiming completion.

The previous Unity Relay assignment remains on **main**. Old Week06 documentation and evidence in this branch are historical.
