namespace MEDULA.Domain.Abstractions;

public abstract class Entity<TKey>
{
    public TKey Id { get; set; }

    protected Entity()
    {
        if (typeof(TKey) == typeof(Guid))
        {
            Id = (TKey)(object)Guid.NewGuid();
        }
        else
        {
            Id = default!;
        }
    }
}
