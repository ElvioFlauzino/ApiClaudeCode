namespace ApiClaudeCode.Entities;

/// <summary>Lançada quando uma regra de negócio de uma entidade é violada.</summary>
public class DomainException(string message) : Exception(message);
