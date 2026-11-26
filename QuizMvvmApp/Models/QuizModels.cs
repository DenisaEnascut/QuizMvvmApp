using System.Collections.Generic;
using System.Linq;
using System.Xml.Serialization;

namespace QuizMvvmApp.Models;

public enum DifficultyLevel
{
    easy,
    medium,
    hard
}

[XmlRoot("Quiz")]
public class QuizDocument
{
    [XmlAttribute("name")]
    public string Name { get; set; } = "QuizApp";

    [XmlElement("Q")]
    public List<QuestionItem> Questions { get; set; } = new();
}

public class QuestionItem
{
    [XmlAttribute("text")]
    public string Text { get; set; } = string.Empty;

    [XmlAttribute("level")]
    public string Level { get; set; } = "easy";

    [XmlElement("R")]
    public List<AnswerOption> Answers { get; set; } = new();

    [XmlIgnore]
    public bool IsMultipleChoice => Answers.Count(a => a.IsCorrect) > 1;
}

public class AnswerOption
{
    [XmlAttribute("text")]
    public string Text { get; set; } = string.Empty;

    [XmlAttribute("isCorrect")]
    public bool IsCorrect { get; set; }
}