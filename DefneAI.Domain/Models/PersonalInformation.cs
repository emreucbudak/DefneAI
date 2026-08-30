namespace DefneAI.Domain.Models;

public sealed class PersonalInformation
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string FirstInformation { get; set; } = string.Empty;
    public string? SecondInformation { get; set; }
}
