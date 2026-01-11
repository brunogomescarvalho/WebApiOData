namespace Domain;

public abstract class EntityBase<T> where T : EntityBase<T>
{
    public Guid Id { get; set; }

    public EntityBase()
    {
        Id = Guid.CreateVersion7();
    }
}
