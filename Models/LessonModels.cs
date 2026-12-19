namespace ITextLearningStudio.Models;

public record LessonItem(
    string Id,
    int Order,
    string Module,
    string Title,
    string ThaiSubtitle,
    string Summary,
    string ExplanationHtml,
    string KeyApis,
    string SampleCode,
    string DefaultRichTextJson,
    string Tip
);

public record QuizQuestion(
    string Id,
    string LessonId,
    string Module,
    string Question,
    string[] Options,
    int CorrectOptionIndex,
    string Explanation,
    string ChallengeTitle,
    string ChallengePrompt,
    string StarterCode
);

public record SolutionItem(
    string Id,
    string LessonId,
    string QuizId,
    string Title,
    string Module,
    string Explanation,
    string SolutionCode,
    string KeyTakeaways
);

public record CurriculumResponse(
    List<LessonItem> Lessons,
    List<QuizQuestion> Quizzes,
    List<SolutionItem> Solutions
);
