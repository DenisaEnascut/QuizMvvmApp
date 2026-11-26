using System.Collections.Generic;

namespace QuizMvvmApp.Models;

public class QuestionReviewItem
{
    public int QuestionNumber { get; set; }
    public string QuestionText { get; set; } = string.Empty;
    public bool IsCorrect { get; set; }
    public string StatusText => IsCorrect ? "Corect" : "Greșit";
    public List<string> CorrectAnswers { get; set; } = new();
    public string CorrectAnswersText => string.Join(", ", CorrectAnswers);
    public List<string> SelectedAnswers { get; set; } = new();
    public string SelectedAnswersText => SelectedAnswers.Count > 0
        ? string.Join(", ", SelectedAnswers)
        : "Nicio variantă selectată";
}