namespace Amiasea.Tannin.Contract.Core.Types;

public record Cart(
    Guid Id,
    IReadOnlyList<CartItem> Items);