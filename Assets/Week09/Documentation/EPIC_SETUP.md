# Epic setup - keep credentials local

The Epic Games Launcher can sign you in to your game library. EOS products and client policies are configured in the browser-based [Developer Portal](https://dev.epicgames.com/portal), using the same Epic account.

1. Press **Sign in** and use an existing Epic account, or create your own account. Complete password, verification and terms steps yourself. Do not send passwords, one-time codes or the EOS Client Secret to an AI chat.
2. If asked, create or select your developer organization. Use the free Epic Online Services product flow; do not select paid store distribution. Stop if payment or a credit card is requested.
3. Create the product **Pong-benesas**. In Product Settings record its Product ID and its Sandbox/Deployment IDs locally.
4. In **Product Settings > Clients**, add a client policy with type **Peer2Peer**. Add a client linked to that policy.
5. In Unity choose **EOS Plugin > EOS Configuration**. With the pinned 6.3.1 plugin, configure Product Name, Product ID and Version **1.0**, then add the client credentials and production environment/deployment. Select that client and deployment for the Windows platform. Save all changes.
6. If the plugin asks for an encryption key, generate the required 64 hexadecimal characters through the local editor; keep that key in the ignored EOS configuration too. Do not invent Product, Client or Deployment IDs.
7. Choose **Week09 > Validate local EOS configuration**. Press Host P2P only after the fields are valid.
8. The public repo and packages exclude `Assets/StreamingAssets/EOS/`. Share a ZIP of that folder only directly and privately with the chosen test partner. This project does not automatically send it to anyone.
9. Both computers must use the same local configuration and Unity version; each physical device receives its own EOS Product User ID. One PC cannot serve as both physical peers for the assignment.

The account organization, product Pong-benesas, Peer2Peer policy and PongP2P client have been created. Follow the verification report for local configuration and live connection status; a second-PC session remains pending.
