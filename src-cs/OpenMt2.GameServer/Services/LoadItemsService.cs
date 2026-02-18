using OpenMt2.GameServer.Infrastructure;

namespace OpenMt2.GameServer.Services;

public sealed class LoadItemsService
{
    private readonly MySqlItemRepository _items;

    public LoadItemsService(MySqlItemRepository items)
    {
        _items = items;
    }

    public Task<IReadOnlyList<MySqlItemRepository.ItemRow>> ExecuteAsync(uint ownerId, CancellationToken ct)
        => _items.GetByOwnerIdAsync(ownerId, ct);
}
