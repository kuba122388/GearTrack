using GearTrack.Domain.Common.Interfaces;

namespace GearTrack.Domain.Common;

// 1. Deklarujemy, że potrafimy porównywać Encje
public abstract class BaseEntity : ITenantEntity, IEquatable<BaseEntity>
{
    // Każda encja w systemie MUSI mieć ID
    public Guid Id { get; protected set; }

    public Guid TenantId { get; protected set; }

    // ==========================================
    // IMPLEMENTACJA IEquatable<BaseEntity>
    // ==========================================
    public bool Equals(BaseEntity? other)
    {
        // 1. Jeśli drugi obiekt to null, nie jesteśmy równi
        if (other is null) return false;

        // 2. Jeśli to dosłownie ten sam kawałek pamięci RAM, to jasne, że równe
        if (ReferenceEquals(this, other)) return true;

        // 3. KLUCZOWE: Jesteśmy równi, jeśli nasze ID są takie same!
        return Id == other.Id;
    }

    // ==========================================
    // CZĘŚĆ OBOWIĄZKOWA (Nadpisywanie standardów)
    // ==========================================

    // Musimy nadpisać też domyślne Equals z klasy object
    public override bool Equals(object? obj)
    {
        // Jeśli obiekt można rzutować na BaseEntity, użyj naszej szybkiej metody wyżej
        return obj is BaseEntity entity && Equals(entity);
    }

    // HashCode musi być oparty na ID, żeby słowniki (Dictionary) i HashSety działały
    public override int GetHashCode()
    {
        return Id.GetHashCode();
    }

    // Opcjonalnie, ale bardzo wygodnie: przeciążamy operatory == i !=
    public static bool operator ==(BaseEntity? left, BaseEntity? right)
    {
        if (left is null && right is null) return true;
        if (left is null || right is null) return false;
        return left.Equals(right);
    }

    public static bool operator !=(BaseEntity? left, BaseEntity? right)
    {
        return !(left == right);
    }
}