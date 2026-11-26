using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using QuizMvvmApp.Models;
using QuizMvvmApp.Services;

namespace QuizMvvmApp.ViewModels;

public class MainViewModel : INotifyPropertyChanged
{
    private readonly XmlQuizService _quizService;
    private readonly List<QuestionItem> _allQuestions;
    private object _currentViewModel;

    public event PropertyChangedEventHandler? PropertyChanged;

    public MainViewModel()
    {
        _quizService = new XmlQuizService();
        _allQuestions = _quizService.LoadQuestions();
        _currentViewModel = CreateStartViewModel();
    }

    public object CurrentViewModel
    {
        get => _currentViewModel;
        private set
        {
            if (_currentViewModel != value)
            {
                _currentViewModel = value;
                OnPropertyChanged();
            }
        }
    }

    private StartViewModel CreateStartViewModel()
    {
        var vm = new StartViewModel();
        vm.QuizStarted += (userName, difficulty) =>
        {
            CurrentViewModel = CreateQuizViewModel(userName, difficulty);
        };
        return vm;
    }

    private QuizViewModel CreateQuizViewModel(string userName, DifficultyLevel difficulty)
    {
        var vm = new QuizViewModel(userName, difficulty, _allQuestions);
        vm.QuizCompleted += (name, diff, correctCount, totalCount) =>
        {
            CurrentViewModel = CreateFinalViewModel(name, diff, correctCount, totalCount, vm.ReviewItems);
        };
        return vm;
    }

    private FinalViewModel CreateFinalViewModel(
        string userName,
        DifficultyLevel difficulty,
        int correctCount,
        int totalCount,
        IEnumerable<QuestionReviewItem>? reviewItems)
    {
        var vm = new FinalViewModel(userName, difficulty, correctCount, totalCount, reviewItems);
        vm.RestartRequested += () =>
        {
            CurrentViewModel = CreateStartViewModel();
        };
        return vm;
    }

    protected void OnPropertyChanged([CallerMemberName] string? propertyName = null) =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
}