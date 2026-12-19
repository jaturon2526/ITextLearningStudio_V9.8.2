---
name: verify-itext-studio
description: >-
  Use this skill to build, launch, and run end-to-end API and PDF verification
  for ITextLearningStudio (all lessons, solutions, Rich Text to PDF, Encrypt,
  Decrypt, and Digital Sign with .p12).
---

# Verify ITextLearningStudio

Use this procedure after modifying backend services, curriculum scripts, or API endpoints.

## Steps

1. **Build the Project**:
   ```bash
   cd /Users/jaturonp/dotnet-projects/ITextLearningStudio && dotnet build
   ```
   Confirm `0 Error(s)` and `0 Warning(s)`.

2. **Start the Server**:
   ```bash
   cd /Users/jaturonp/dotnet-projects/ITextLearningStudio && dotnet run --urls http://localhost:5088
   ```

3. **Run End-to-End API Verification**:
   Verify:
   - `GET /api/cert/info` returns `ready: true` (`demo.p12` generated).
   - `GET /api/curriculum` returns all lessons, quizzes, and solutions.
   - `POST /api/pdf/run-code` for every `lesson.sampleCode` and `solution.solutionCode` returns HTTP 200 and bytes starting with `%PDF-`.
   - `POST /api/pdf/richtext` with Thai text, DIV, Table, Header, Footer, Watermark, Encrypt, and Digital Sign returns HTTP 200 and `%PDF-`.
   - `POST /api/pdf/decrypt` successfully decrypts the encrypted PDF using the owner password.
   - `GET /` serves `index.html` containing both Monaco Editor and Quill.
