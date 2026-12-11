namespace CourseDemo.Domain;

/// <summary>Базова сутність зі спільним Id для Workshop та Registration.</summary>
public abstract class Entity
{
    public Guid Id { get; private set; } = Guid.NewGuid();

    public virtual string Describe() => $"Entity {Id}";
}

