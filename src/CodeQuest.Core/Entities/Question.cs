namespace CodeQuest.Core.Entities;

/// <summary>A multiple-choice knowledge check. Lessons use it as their trial; bosses draw from them for battle.</summary>
public class Question
{
    public int Id { get; set; }
    public int LessonId { get; set; }
    public Lesson? Lesson { get; set; }

    public required string Prompt { get; set; }

    /// <summary>Optional code shown with the prompt.</summary>
    public string? Code { get; set; }

    public List<string> Options { get; set; } = [];
    public int CorrectIndex { get; set; }

    /// <summary>Shown after a wrong answer, before the answer is revealed.</summary>
    public required string Hint { get; set; }

    /// <summary>Why the correct answer is correct. Shown once the question is answered.</summary>
    public required string Explanation { get; set; }
}
