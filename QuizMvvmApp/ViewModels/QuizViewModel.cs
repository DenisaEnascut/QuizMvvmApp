using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using QuizMvvmApp.Models;

namespace QuizMvvmApp.ViewModels;

public class AnswerSelectionItem : INotifyPropertyChanged
{
    private bool _isSelected;

    public event PropertyChangedEventHandler? PropertyChanged;

    public string Text { get; set; } = string.Empty;
    public bool IsCorrectAnswer { get; set; }

    public bool IsSelected
    {
        get => _isSelected;
        set
        {
            if (_isSelected != value)
            {
                _isSelected = value;
                OnPropertyChanged();
            }
        }
    }

    protected void OnPropertyChanged([CallerMemberName] string? propertyName = null) =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
}

public class QuizViewModel : INotifyPropertyChanged
{
    private readonly Random _rng = new();
    private readonly List<QuestionItem> _selectedQuestions;
    private readonly List<QuestionReviewItem> _reviewItems = new();
    private int _currentIndex;
    private int _correctAnswersCount;
    private string? _validationMessage;

    public event Action<string, DifficultyLevel, int, int>? QuizCompleted;
    public event PropertyChangedEventHandler? PropertyChanged;

    public QuizViewModel(string userName, DifficultyLevel difficulty, IEnumerable<QuestionItem> allQuestions)
    {
        UserName = userName;
        Difficulty = difficulty;

        _selectedQuestions = allQuestions
            .Where(q => string.Equals(q.Level, difficulty.ToString(), StringComparison.OrdinalIgnoreCase))
            .OrderBy(_ => _rng.Next())
            .Take(5)
            .ToList();

        SubmitAnswerCommand = new RelayCommand(_ => SubmitCurrentAnswer());
        LoadQuestion(0);
    }

    public string UserName { get; }
    public DifficultyLevel Difficulty { get; }
    public int TotalQuestions => _selectedQuestions.Count;
    public int CurrentQuestionNumber => _currentIndex + 1;
    public string ProgressText => $"Intrebarea {CurrentQuestionNumber} din {TotalQuestions}";

    public QuestionItem CurrentQuestion => _selectedQuestions[_currentIndex];
    public string QuestionText => CurrentQuestion.Text;
    public bool IsMultipleChoice => CurrentQuestion.IsMultipleChoice;
    public bool IsSingleChoice => !IsMultipleChoice;

    public ObservableCollection<AnswerSelectionItem> Answers { get; } = new();
    public IReadOnlyList<QuestionReviewItem> ReviewItems => _reviewItems;

    public string NextButtonText => CurrentQuestionNumber == TotalQuestions ? "Finalizeaza testul" : "Urmatoarea intrebare";

    public string? ValidationMessage
    {
        get => _validationMessage;
        set
        {
            if (_validationMessage != value)
            {
                _validationMessage = value;
                OnPropertyChanged();
            }
        }
    }

    public ICommand SubmitAnswerCommand { get; }

    private void LoadQuestion(int index)
    {
        _currentIndex = index;
        ValidationMessage = null;

        Answers.Clear();
        var shuffledAnswers = CurrentQuestion.Answers
            .OrderBy(_ => _rng.Next())
            .ToList();

        foreach (var ans in shuffledAnswers)
        {
            Answers.Add(new AnswerSelectionItem
            {
                Text = ans.Text,
                IsCorrectAnswer = ans.IsCorrect,
                IsSelected = false
            });
        }

        OnPropertyChanged(nameof(CurrentQuestion));
        OnPropertyChanged(nameof(QuestionText));
        OnPropertyChanged(nameof(IsMultipleChoice));
        OnPropertyChanged(nameof(IsSingleChoice));
        OnPropertyChanged(nameof(CurrentQuestionNumber));
        OnPropertyChanged(nameof(ProgressText));
        OnPropertyChanged(nameof(NextButtonText));
    }

    private void SubmitCurrentAnswer()
    {
        if (!Answers.Any(a => a.IsSelected))
        {
            ValidationMessage = "Selecteaza cel putin un raspuns inainte de a continua.";
            return;
        }

        bool isQuestionCorrect = Answers.All(a => a.IsSelected == a.IsCorrectAnswer);
        if (isQuestionCorrect)
        {
            _correctAnswersCount++;
        }

        _reviewItems.Add(new QuestionReviewItem
        {
            QuestionNumber = CurrentQuestionNumber,
            QuestionText = QuestionText,
            IsCorrect = isQuestionCorrect,
            SelectedAnswers = Answers.Where(a => a.IsSelected).Select(a => a.Text).ToList(),
            CorrectAnswers = Answers.Where(a => a.IsCorrectAnswer).Select(a => a.Text).ToList()
        });

        if (_currentIndex + 1 < _selectedQuestions.Count)
        {
            LoadQuestion(_currentIndex + 1);
        }
        else
        {
            QuizCompleted?.Invoke(UserName, Difficulty, _correctAnswersCount, _selectedQuestions.Count);
        }
    }

    protected void OnPropertyChanged([CallerMemberName] string? propertyName = null) =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
}