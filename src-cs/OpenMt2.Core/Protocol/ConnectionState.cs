namespace OpenMt2.Core.Protocol;

public enum ConnectionState : byte
{
    Close = 0,
    Handshake = 1,
    Login = 2,
    Select = 3,
    Loading = 4,
    Game = 5,
    Dead = 6,
    Auth = 10,
}
