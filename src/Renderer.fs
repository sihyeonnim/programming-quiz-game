namespace QuizGame

module Renderer =

    open System
    open Types

    let private safeClear () =
        try
            Console.Clear()
        with
        | _ -> ()

    let gradeToString (grade: Grade) : string =
        match grade with
        | F -> "F"
        | D -> "D"
        | C -> "C"
        | B -> "B"
        | A -> "A"
        | APlus -> "A+"

    let formatTime (timeSpan: TimeSpan) : string =
        let totalSeconds = max 0 (int timeSpan.TotalSeconds)
        let minutes = totalSeconds / 60
        let seconds = totalSeconds % 60
        sprintf "%02d:%02d" minutes seconds

    let renderTitle () =
        safeClear()
        printfn "============================================"
        printfn "       F# Programming Quiz Game"
        printfn "============================================"
        printfn ""
        printfn "Choice Quiz:"
        printfn "- Move selection with Arrow Up / Arrow Down."
        printfn "- Press Enter to submit."
        printfn ""
        printfn "Code Quiz:"
        printfn "- Fill the Here part of the skeleton code."
        printfn "- Finish your code input with a single line: ::END"
        printfn ""
        printfn "Each stage has a total time limit of 10 minutes."
        printfn "All stages are available from the beginning."
        printfn ""
        printfn "Press any key to continue..."
        Console.ReadKey(true) |> ignore

    let renderStageSelection (stages: Stage list) (progress: GameProgress) =
        safeClear()
        printfn "============================================"
        printfn "              Stage Selection"
        printfn "============================================"
        printfn ""

        for stage in stages do
            let progressInfo =
                progress.StageProgresses
                |> List.tryFind (fun item -> item.StageId = stage.Id)

            let bestGrade =
                match progressInfo with
                | Some p ->
                    match p.BestGrade with
                    | Some grade -> gradeToString grade
                    | None -> "-"
                | None -> "-"

            printfn "%d. %s    Best Grade: %s" stage.Id stage.Title bestGrade

        printfn ""
        printfn "Enter a stage number, or Q to quit."
        printfn ""

    let renderChoiceFrame
        (stage: Stage)
        (quizIndex: int)
        (totalQuestions: int)
        (quiz: ChoiceQuiz)
        (selectedIndex: int)
        (timeLeft: TimeSpan)
        =

        safeClear()
        printfn "Stage %d: %s" stage.Id stage.Title
        printfn "Question %d / %d" (quizIndex + 1) totalQuestions
        printfn "Stage Time Left: %s" (formatTime timeLeft)
        printfn ""
        printfn "%s" quiz.Question
        printfn ""

        quiz.Choices
        |> List.iteri (fun index choice ->
            if index = selectedIndex then
                printfn "> %s. %s" choice.Label choice.Text
            else
                printfn "  %s. %s" choice.Label choice.Text)

        printfn ""
        printfn "Use Arrow Up / Arrow Down, then press Enter."

    let renderCodeQuiz
        (stage: Stage)
        (quizIndex: int)
        (totalQuestions: int)
        (quiz: CodeQuiz)
        (timeLeft: TimeSpan)
        =

        safeClear()
        printfn "Stage %d: %s" stage.Id stage.Title
        printfn "Question %d / %d" (quizIndex + 1) totalQuestions
        printfn "Stage Time Left: %s" (formatTime timeLeft)
        printfn ""
        printfn "%s" quiz.Question
        printfn ""
        printfn "Skeleton Code:"
        printfn "--------------------------------------------"
        printfn "%s" quiz.SkeletonCode
        printfn "--------------------------------------------"
        printfn ""
        printfn "Write only the code that should replace Here."
        printfn "Finish input by typing a single line:"
        printfn "::END"
        printfn ""

    let renderQuestionResult (result: QuestionResult) =
        printfn ""

        if result.IsCorrect then
            printfn "Result: Correct!"
        else
            printfn "Result: Wrong."

        printfn ""
        printfn "%s" result.Feedback
        printfn ""
        printfn "Press any key to continue..."

    let renderStageResult (stage: Stage) (score: int) (grade: Grade) (cleared: bool) =
        safeClear()
        printfn "============================================"
        printfn "              Stage Result"
        printfn "============================================"
        printfn ""
        printfn "Stage %d: %s" stage.Id stage.Title
        printfn "Score: %d / %d" score stage.Quizzes.Length
        printfn "Grade: %s" (gradeToString grade)

        if cleared then
            printfn "Stage Cleared!"
        else
            printfn "Stage Failed."
            printfn "Get at least 3 correct answers to clear the stage."

        printfn ""
        printfn "Press any key to return to stage selection..."
    
    let renderCodeInputFrame
        (stage: Stage)
        (quizIndex: int)
        (totalQuestions: int)
        (quiz: CodeQuiz)
        (timeLeft: TimeSpan)
        (submittedLines: string list)
        (currentLine: string)
        =

        safeClear()
        printfn "Stage %d: %s" stage.Id stage.Title
        printfn "Question %d / %d" (quizIndex + 1) totalQuestions
        printfn "Stage Time Left: %s" (formatTime timeLeft)
        printfn ""
        printfn "%s" quiz.Question
        printfn ""
        printfn "Skeleton Code:"
        printfn "--------------------------------------------"
        printfn "%s" quiz.SkeletonCode
        printfn "--------------------------------------------"
        printfn ""
        printfn "Write only the code that should replace Here."
        printfn ""
        printfn "Commands:"
        printfn "- ::END   submit"
        printfn "- ::UNDO  remove previous submitted line"
        printfn "- ::CLEAR clear all submitted lines"
        printfn "- ESC     clear current line"
        printfn "- Backspace edits current line"
        printfn ""
        printfn "Your Code:"
        printfn "--------------------------------------------"

        for line in submittedLines do
            printfn "%s" line

        printf "%s" currentLine
    