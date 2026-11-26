# QuizMvvmApp

A **WPF (.NET)** desktop application built with the **MVVM (Model-View-ViewModel)** pattern, designed for multiple-choice quizzes across difficulty levels with external XML question loading and a full end-of-quiz review.

## Architecture and Design

The project separates responsibilities according to the **MVVM** pattern:

- **Models:** represent the application data structures (`QuestionItem`, `AnswerOption`, `QuestionReviewItem`), keeping question state, answer choices, and review items clean and decoupled.
- **Views:** XAML user interfaces (`StartView`, `QuizView`, `FinalView`, and `MainWindow`) bound declaratively to ViewModels via data binding and data templates.
- **ViewModels:** manage active screen state, difficulty filtering, answer validation, score calculation, view navigation, and command execution (`RelayCommand`).
- **Services:** isolate external resource access (`XmlQuizService`), reading and parsing `Data/questions.xml` using `XDocument`.

## Key Features

- **Difficulty Filtering:** selecting `Easy`, `Medium`, or `Hard` loads the matching set of questions from the XML data source.
- **Single-Choice and Multiple-Choice Support:** the computed `IsMultipleChoice` property detects questions with multiple correct answers and adapts answer evaluation accordingly.
- **Automatic XML Copy on Build:** `Data/questions.xml` is configured in `.csproj` with `<CopyToOutputDirectory>PreserveNewest</CopyToOutputDirectory>` so it stays available next to the build output.
- **Scoring and Review (`FinalView`):** computes the final score and displays a review list (`QuestionReviewItem`) showing attempted questions, selected answers, and correct options.
- **Quiz Replay:** lets users return to the start screen or restart a session with state reset.

## Project Structure

```text
QuizMvvmApp/
├── Data/
│   └── questions.xml              # Question set grouped by difficulty with answer options
├── Models/
│   ├── QuestionReviewItem.cs      # Model for end-of-quiz per-question review
│   └── QuizModels.cs              # QuestionItem and AnswerOption models
├── Services/
│   └── XmlQuizService.cs          # XML loading and parsing with XDocument
├── ViewModels/
│   ├── FinalViewModel.cs          # Final screen logic, score, and review items
│   ├── MainViewModel.cs           # Navigation coordination across views
│   ├── QuizViewModel.cs           # Active quiz state, answer selection, and scoring
│   ├── RelayCommand.cs            # ICommand implementation for UI actions
│   └── StartViewModel.cs          # Start screen logic and difficulty selection
├── Views/
│   ├── FinalView.xaml(.cs)        # Results and review view
│   ├── QuizView.xaml(.cs)         # Active quiz view
│   └── StartView.xaml(.cs)        # Initial difficulty and start view
├── App.xaml(.cs)                  # Application entry point and resources
├── MainWindow.xaml(.cs)           # Main host window
├── QuizMvvmApp.csproj             # .NET / WPF project file and build rules
└── .gitignore                     # Excludes bin/, obj/, .vs/, .vscode/, etc.
