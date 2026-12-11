namespace CourseDemo.Domain;

/// <summary>Порушення доменного правила. WebApi перетворює його на HTTP 400.</summary>
public sealed class DomainRuleException(string message) : Exception(message);

