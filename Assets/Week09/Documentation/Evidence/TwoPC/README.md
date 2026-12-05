# Two-PC test evidence - 2026-12-05

PC A: 00024d2f15484dd7aef6523d8a4bbbcd. PC B: 0002ec6291084a8a9121283708f10338.
These are shareable Product User IDs, not Client Secrets.

1. PC A hosted and PC B joined under AllowRelays. Both original captures show score 1:5; the host shows DirectConnection and the guest shows 7 ms.
2. With the same roles, both players enabled Force relay before reconnecting. The host log and capture show RelayedConnection; the student's guest capture shows 67 ms.
3. Roles were reversed. PC B hosted under ForceRelays; the PC A guest showed 100 ms. The student supplied the matching host route capture showing RelayedConnection.
4. An active rally was observed from the PC A guest. The remote host was then stopped, the local guest returned to the connection buttons and displayed HOST LEFT. Both the actual screenshot and the whitelisted guest log contain that message.
5. With those reversed roles retained, the host restarted with Force relay off and the guest rejoined under AllowRelays. The host capture shows DirectConnection; the guest HUD continued to display 0 ms. This extra observation is retained, not converted to an invented nonzero value.

The primary Step 6 comparison uses the original roles: DirectConnection 7 ms versus RelayedConnection 67 ms. The repeated reversed-role captures are additional evidence. HUD samples vary with time and are not a statistical benchmark. The live host HUD showed 33 ms, differing from the assignment example's 0 ms.

All PNGs are original captures, including the initial development-console message in the first guest match. Files use English descriptive names. Only whitelisted application messages are published; raw authentication logs and private EOS configuration are excluded.

The earlier AllowRelays observed-results JSON describes its original session, before HOST LEFT was captured. The successful follow-up is documented by test-results.json and ReversedRoles/guest-host-left.png.
