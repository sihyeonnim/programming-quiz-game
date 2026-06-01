namespace QuizGame

module GameLogic =

    open System
    open System.Diagnostics
    open System.IO
    open Types

    let judgeChoiceAnswer (quiz: ChoiceQuiz) (selectedLabel: string) : QuestionResult =
        let isCorrect = selectedLabel = quiz.CorrectLabel

        {
            SubmittedAnswer = Some selectedLabel
            IsCorrect = isCorrect
            Feedback =
                if isCorrect then
                    "Correct!"
                else
                    sprintf "Wrong. Correct answer: %s" quiz.CorrectLabel
        }

    let private normalizeOutput (text: string) =
        text.Replace("\r\n", "\n").TrimEnd()

    let private buildSubmittedCode (quiz: CodeQuiz) (submittedCode: string) =
        if quiz.SkeletonCode.Contains(quiz.Placeholder) then
            quiz.SkeletonCode.Replace(quiz.Placeholder, submittedCode)
        else
            quiz.SkeletonCode

    let private runCodeOnce (sourceCode: string) (testInput: string) (timeLimitMs: int) =
        let tempDir =
            Path.Combine(Path.GetTempPath(), "fsharp_quiz_game_judge_" + Guid.NewGuid().ToString("N"))

        Directory.CreateDirectory(tempDir) |> ignore

        let scriptPath = Path.Combine(tempDir, "Submission.fsx")
        File.WriteAllText(scriptPath, sourceCode)

        try
            let psi = ProcessStartInfo()
            psi.FileName <- "dotnet"
            psi.Arguments <- sprintf "fsi \"%s\"" scriptPath
            psi.RedirectStandardInput <- true
            psi.RedirectStandardOutput <- true
            psi.RedirectStandardError <- true
            psi.UseShellExecute <- false
            psi.CreateNoWindow <- true

            use proc = new Process()
            proc.StartInfo <- psi

            if not (proc.Start()) then
                Error "Failed to start dotnet fsi."
            else
                if not (String.IsNullOrEmpty(testInput)) then
                    proc.StandardInput.Write(testInput)

                    if not (testInput.EndsWith("\n")) then
                        proc.StandardInput.WriteLine()

                proc.StandardInput.Close()

                if proc.WaitForExit(timeLimitMs) then
                    let stdout = proc.StandardOutput.ReadToEnd()
                    let stderr = proc.StandardError.ReadToEnd()

                    if proc.ExitCode = 0 then
                        Ok stdout
                    else
                        Error stderr
                else
                    try
                        proc.Kill(true)
                    with
                    | _ -> ()

                    Error "Time Limit Exceeded"
        finally
            try
                Directory.Delete(tempDir, true)
            with
            | _ -> ()

    let judgeCodeAnswer (quiz: CodeQuiz) (submittedCode: string) : QuestionResult =
        let sourceCode = buildSubmittedCode quiz submittedCode

        let rec runTests index testCases =
            match testCases with
            | [] ->
                {
                    SubmittedAnswer = Some submittedCode
                    IsCorrect = true
                    Feedback = "All test cases passed."
                }

            | testCase :: rest ->
                match runCodeOnce sourceCode testCase.Input quiz.TimeLimitMs with
                | Ok actualOutput ->
                    let actual = normalizeOutput actualOutput
                    let expected = normalizeOutput testCase.ExpectedOutput

                    if actual = expected then
                        runTests (index + 1) rest
                    else
                        {
                            SubmittedAnswer = Some submittedCode
                            IsCorrect = false
                            Feedback =
                                sprintf
                                    "Wrong Answer on test case %d.\nExpected:\n%s\nActual:\n%s"
                                    index
                                    expected
                                    actual
                        }

                | Error errorMessage ->
                    {
                        SubmittedAnswer = Some submittedCode
                        IsCorrect = false
                        Feedback =
                            sprintf
                                "Runtime, compile, or timeout error on test case %d.\n%s"
                                index
                                errorMessage
                    }

        runTests 1 quiz.TestCases

    let scoreToGrade (score: int) : Grade =
        match score with
        | 5 -> APlus
        | 4 -> A
        | 3 -> B
        | 2 -> C
        | 1 -> D
        | _ -> F

    let isStageCleared (score: int) : bool =
        score >= 3

    let private gradeValue (grade: Grade) : int =
        match grade with
        | F -> 0
        | D -> 1
        | C -> 2
        | B -> 3
        | A -> 4
        | APlus -> 5

    let isBetterGrade (newGrade: Grade) (oldGrade: Grade option) : bool =
        match oldGrade with
        | None -> true
        | Some old -> gradeValue newGrade > gradeValue old