using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Input;
using QuizMvvmApp.Models;

namespace QuizMvvmApp.ViewModels;

public class FinalViewModel
{
    public event Action? RestartRequested;

    public FinalViewModel(
        string userName,
        DifficultyLevel difficulty,
        int correctAnswersCount,
        int totalQuestions,
        IEnumerable<QuestionReviewItem>? reviewItems = null)
    {
        UserName = userName;
        Difficulty = difficulty;
        CorrectAnswersCount = correctAnswersCount;
        TotalQuestions = totalQuestions;
        ReviewItems = new ObservableCollection<QuestionReviewItem>(reviewItems ?? Enumerable.Empty<QuestionReviewItem>());
        RestartCommand = new RelayCommand(_ => RestartRequested?.Invoke());
    }

    public string UserName { get; }
    public DifficultyLevel Difficulty { get; }
    public int CorrectAnswersCount { get; }
    public int TotalQuestions { get; }
    public string ScoreSummary => $"{CorrectAnswersCount} / {TotalQuestions}";
    public ObservableCollection<QuestionReviewItem> ReviewItems { get; }

    public ICommand RestartCommand { get; }
}