namespace CourseDemo.Domain;

/// <summary>Реєстрація учасника, що існує лише всередині агрегату Workshop.</summary>
public sealed class Registration : Entity
{
    public Guid AttendeeId { get; private set; }

    private Registration() { }

    internal Registration(Guid attendeeId) => AttendeeId = attendeeId;
}
