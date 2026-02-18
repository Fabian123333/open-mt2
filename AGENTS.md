# Repository Notes for OpenHands

## Goal
Rewrite the Node.js Metin2 server emulator to C# (.NET 10) as a **drop-in 1:1 replacement**:
- Preserve TCP packet layout, sizes, and little-endian encoding
- Preserve connection state machine (HANDSHAKE/AUTH/LOGIN/...)
- Preserve env var names/ports from `.env.example`
- Preserve MySQL + Redis compatibility (schema + key formats)

## C# Code Location
C# implementation lives under:
- `src-cs/OpenMt2.Core` (protocol + networking primitives)
- `src-cs/OpenMt2.AuthServer` (auth executable)
- `src-cs/OpenMt2.GameServer` (game executable)

Solution file: `OpenMt2.slnx`

## Build
```bash
export PATH=/workspace/.dotnet:$PATH
cd /workspace
dotnet build OpenMt2.slnx -c Release
```

## Run
Auth server (reads env vars directly):
```bash
export PATH=/workspace/.dotnet:$PATH
cd /workspace
# ensure AUTH_SERVER_* DB_* CACHE_* env vars exist (see .env.example)
dotnet run --project src-cs/OpenMt2.AuthServer
```

Game server:
```bash
export PATH=/workspace/.dotnet:$PATH
cd /workspace
dotnet run --project src-cs/OpenMt2.GameServer
```

## Implemented Protocol Pieces (C#)
- Buffer IO: `OpenMt2.Core.Networking.Buffers.BufferReader/BufferWriter`
- TCP server + connection framing: `OpenMt2.Core.Networking.Server/Connection`
- Packet routing: `PacketRegistry` + `PacketRoute<TPacket,THandler>`
- Packets:
  - `ConnectionStatePacket` (0xFD)
  - `HandshakePacket` (0xFF)
  - `LoginRequestPacket` (0x6F)
  - `LoginSuccessPacket` (0x96)
  - `LoginFailedPacket` (0x07)
- Redis key format parity: `OpenMt2.Core.Protocol.CacheKeyGenerator`

## Auth Flow (C#)
Auth server currently supports:
- Handshake -> state AUTH
- Login request -> MySQL lookup + bcrypt verify + Redis token:<uint> store -> success/failed response


## Game Flow (C#)
Game server currently supports:
- Handshake -> state LOGIN
- TOKEN (0x6D) -> validate Redis token:<key> JSON {username,accountId}
- If account has characters: send EMPIRE (0x5A) + CHARACTERS_LIST (0x20)
- Then state SELECT
- SELECT_CHARACTER (0x06) -> state LOADING + CHARACTER_DETAILS (0x71) + CHARACTER_POINTS (0x10)
- ENTER_GAME (0x0A) -> state GAME + GAME_TIME (0x6A) + CHANNEL (0x79) + CHARACTER_POINTS (0x10) + CHARACTER_SPAWN (0x01) + CHARACTER_INFO (0x88) + CHARACTER_UPDATE (0x13) + CHAT_OUT (0x04) + ITEM (0x15)*

## Environment
Primary env vars (see `.env.example`):
- `AUTH_SERVER_ADDRESS`, `AUTH_SERVER_PORT`
- `GAME_SERVER_ADDRESS`, `GAME_SERVER_PORT`
- `DB_HOST`, `DB_PORT`, `DB_USER`, `DB_ROOT_PASSWORD`
- `AUTH_DB_DATABASE_NAME`, `GAME_DB_DATABASE_NAME`
- `CACHE_HOST`, `CACHE_PORT`
