---
name: add-itext-lesson
description: >-
  Use this skill when adding or updating an iText Core 9.8.2 lesson, quiz, or
  solution in ITextLearningStudio to ensure Roslyn compatibility, Thai font
  rendering, and Rich Text defaults work end to end.
---

# Add or Update an iText 9.8.2 Lesson

Follow these steps whenever adding a new topic, quiz, or solution to `ITextLearningStudio`.

## Steps

1. **Edit `Services/CurriculumRepository.cs`**:
   - Add a `LessonItem` to `GetLessons()` with sequential `Order`, `Module`, Thai `Title`/`ThaiSubtitle`, `ExplanationHtml`, `KeyApis`, runnable `SampleCode`, valid `DefaultRichTextJson`, and `Tip`.
   - Optionally add a matching `QuizQuestion` in `GetQuizzes()` and `SolutionItem` in `GetSolutions()`.

2. **Follow Roslyn & iText 9.8.2 Script Rules**:
   - Never use top-level `using var` in `SampleCode`, `StarterCode`, or `SolutionCode` (use `var ms = new MemoryStream();` and block-scoped `using (...) { ... }`).
   - Use `CreateThaiFont()` / `CreateThaiBoldFont()` for Thai text.
   - If the lesson chains `PdfWriter` -> `PdfReader` (e.g. Encrypt/Decrypt/Sign), close the writer/document block before calling `.ToArray()`.
   - End every runnable script with `return ms.ToArray();`.

3. **Verify**:
   - Run `dotnet build` in `ITextLearningStudio/`.
   - Start the server and run the verification flow from the `verify-itext-studio` skill to confirm the new lesson and solution return HTTP 200 and a valid `%PDF-` header via `POST /api/pdf/run-code`.
