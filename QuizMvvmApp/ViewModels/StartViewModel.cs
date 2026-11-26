using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using QuizMvvmApp.Models;

namespace QuizMvvmApp.ViewModels;

public class StartViewModel : INotifyPropertyChanged
{
    private string _userName = string.Empty;
    private DifficultyLevel _selectedDifficulty = DifficultyLevel.easy;
    private string? _errorMessage;

    public event Action<string, DifficultyLevel>? QuizStarted;
    public event PropertyChangedEventHandler? PropertyChanged;

    public StartViewModel()
    {
        StartCommand = new RelayCommand(_ => StartQuiz());
    }

    public string UserName
    {
        get => _userName;
        set
        {
            if (_userName != value)
            {
                _userName = value;
                OnPropertyChanged();
                ErrorMessage = null;
            }
        }
    }

    public IReadOnlyList<DifficultyLevel> Difficulties { get; } =
        new[] { DifficultyLevel.easy, DifficultyLevel.medium, DifficultyLevel.hard };

    public DifficultyLevel SelectedDifficulty
    {
        get => _selectedDifficulty;
        set
        {
            if (_selectedDifficulty != value)
            {
                _selectedDifficulty = value;
                OnPropertyChanged();
            }
        }
    }

    public string? ErrorMessage
    {
        get => _errorMessage;
        set
        {
            if (_errorMessage != value)
            {
                _errorMessage = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(HasError));
            }
        }
    }

    public bool HasError => !string.IsNullOrWhiteSpace(ErrorMessage);

    public ICommand StartCommand { get; }

    private void StartQuiz()
    {
        if (string.IsNullOrWhiteSpace(UserName))
        {
            ErrorMessage = "Introdu numele utilizatorului inainte de a incepe.";
            return;
        }

        QuizStarted?.Invoke(UserName.Trim(), SelectedDifficulty);
    }

    protected void OnPropertyChanged([CallerMemberName] string? propertyName = null) =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
}