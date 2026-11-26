using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Xml.Linq;
using QuizMvvmApp.Models;

namespace QuizMvvmApp.Services;

public class XmlQuizService
{
    private readonly string _xmlFilePath;

    public XmlQuizService(string? xmlFilePath = null)
    {
        _xmlFilePath = xmlFilePath ?? Path.Combine(AppContext.BaseDirectory, "Data", "questions.xml");
    }

    public List<QuestionItem> LoadQuestions()
    {
        if (!File.Exists(_xmlFilePath))
        {
            throw new FileNotFoundException($"Nu s-a gasit fisierul XML la calea: {_xmlFilePath}", _xmlFilePath);
        }

        var doc = XDocument.Load(_xmlFilePath);
        var root = doc.Root ?? throw new InvalidDataException("Fisierul XML nu are un nod radacina valid.");

        return root.Elements("Question")
            .Select(qElem => new QuestionItem
            {
                Text = ((string?)qElem.Element("Text") ?? string.Empty).Trim(),
                Level = ((string?)qElem.Attribute("Level") ?? string.Empty).Trim(),
                Answers = qElem
                    .Element("Answers")?
                    .Elements("Answer")
                    .Select(aElem => new AnswerOption
                    {
                        Text = (aElem.Value ?? string.Empty).Trim(),
                        IsCorrect = bool.TryParse((string?)aElem.Attribute("IsCorrect"), out var correct) && correct
                    })
                    .Where(a => !string.IsNullOrWhiteSpace(a.Text))
                    .ToList() ?? new List<AnswerOption>()
            })
            .Where(q => !string.IsNullOrWhiteSpace(q.Text) && q.Answers.Count > 0)
            .ToList();
    }
}