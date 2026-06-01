namespace QuizGame

module Program =

    open System
    open System.Text
    open System.Threading
    open Types
    open Input

    let private stageTimeLimit = TimeSpan.FromMinutes(10.0)
    let private frameDelayMs = 50

    let private waitForAnyKey () =
        Console.ReadKey(true) |> ignore

    let private getTimeLeft (stageStartTime: DateTime) =
        let elapsed = DateTime.UtcNow - stageStartTime
        stageTimeLimit - elapsed

    let private isStageTimeOver (stageStartTime: DateTime) =
        getTimeLeft stageStartTime <= TimeSpan.Zero

    let runChoiceQuiz
        (stage: Stage)
        (quizIndex: int)
        (totalQuestions: int)
        (quiz: ChoiceQuiz)
        (stageStartTime: DateTime)
        : QuestionResult =

        let mutable selectedIndex = 0
        let mutable submitted = false
        let mutable result : QuestionResult option = None
        let mutable lastDisplayedSecond = -1

        Input.clearPendingKeys()

        while not submitted do
            let timeLeft = getTimeLeft stageStartTime

            if timeLeft <= TimeSpan.Zero then
                submitted <- true
                result <-
                    Some
                        {
                            SubmittedAnswer = None
                            IsCorrect = false
                            Feedback = "Stage time is over."
                        }
            else
                let currentSecond = int timeLeft.TotalSeconds

                if currentSecond <> lastDisplayedSecond then
                    lastDisplayedSecond <- currentSecond
                    Renderer.renderChoiceFrame
                        stage
                        quizIndex
                        totalQuestions
                        quiz
                        selectedIndex
                        timeLeft

                match Input.tryReadChoiceInput () with
                | MoveUp ->
                    selectedIndex <-
                        if selectedIndex = 0 then
                            quiz.Choices.Length - 1
                        else
                            selectedIndex - 1

                    Renderer.renderChoiceFrame
                        stage
                        quizIndex
                        totalQuestions
                        quiz
                        selectedIndex
                        timeLeft

                | MoveDown ->
                    selectedIndex <-
                        if selectedIndex = quiz.Choices.Length - 1 then
                            0
                        else
                            selectedIndex + 1

                    Renderer.renderChoiceFrame
                        stage
                        quizIndex
                        totalQuestions
                        quiz
                        selectedIndex
                        timeLeft

                | Submit ->
                    let selectedChoice = quiz.Choices.[selectedIndex]
                    submitted <- true
                    result <- Some (GameLogic.judgeChoiceAnswer quiz selectedChoice.Label)

                | NoInput ->
                    ()

                Thread.Sleep(frameDelayMs)

        let finalResult = result.Value
        Renderer.renderQuestionResult finalResult
        waitForAnyKey ()
        finalResult

    let runCodeQuiz
        (stage: Stage)
        (quizIndex: int)
        (totalQuestions: int)
        (quiz: CodeQuiz)
        (stageStartTime: DateTime)
        : QuestionResult =

        let timeLeftBeforeInput = getTimeLeft stageStartTime

        if timeLeftBeforeInput <= TimeSpan.Zero then
            let result =
                {
                    SubmittedAnswer = None
                    IsCorrect = false
                    Feedback = "Stage time is over."
                }

            Renderer.renderQuestionResult result
            waitForAnyKey ()
            result
        else
            let getTimeLeftForInput () =
                getTimeLeft stageStartTime

            let renderInput timeLeft submittedLines currentLine =
                Renderer.renderCodeInputFrame
                    stage
                    quizIndex
                    totalQuestions
                    quiz
                    timeLeft
                    submittedLines
                    currentLine

            match Input.readCodeWithTimer getTimeLeftForInput renderInput with
            | CodeSubmitted submittedCode ->
                if isStageTimeOver stageStartTime then
                    let result =
                        {
                            SubmittedAnswer = Some submittedCode
                            IsCorrect = false
                            Feedback = "Stage time is over before submission."
                        }

                    Renderer.renderQuestionResult result
                    waitForAnyKey ()
                    result
                else
                    let result = GameLogic.judgeCodeAnswer quiz submittedCode
                    Renderer.renderQuestionResult result
                    waitForAnyKey ()
                    result

            | CodeTimeOver submittedCode ->
                let result =
                    {
                        SubmittedAnswer = Some submittedCode
                        IsCorrect = false
                        Feedback = "Stage time is over during code input."
                    }

                Renderer.renderQuestionResult result
                waitForAnyKey ()
                result

    let runQuiz
        (stage: Stage)
        (quizIndex: int)
        (totalQuestions: int)
        (quiz: Quiz)
        (stageStartTime: DateTime)
        : QuestionResult =

        match quiz with
        | Choice choiceQuiz ->
            runChoiceQuiz stage quizIndex totalQuestions choiceQuiz stageStartTime

        | Code codeQuiz ->
            runCodeQuiz stage quizIndex totalQuestions codeQuiz stageStartTime

    let runStage (stage: Stage) : int =
        let stageStartTime = DateTime.UtcNow
        let mutable score = 0
        let mutable stopStage = false

        stage.Quizzes
        |> List.iteri (fun index quiz ->
            if not stopStage then
                if isStageTimeOver stageStartTime then
                    stopStage <- true
                else
                    let result =
                        runQuiz
                            stage
                            index
                            stage.Quizzes.Length
                            quiz
                            stageStartTime

                    if result.IsCorrect then
                        score <- score + 1

                    if isStageTimeOver stageStartTime then
                        stopStage <- true)

        score

    let private showMessageAndWait (message: string) =
        printfn ""
        printfn "%s" message
        printfn "Press any key to continue..."
        waitForAnyKey ()

    let runGame () =
        Console.OutputEncoding <- Encoding.UTF8

        let stages = QuizData.allStages
        let mutable progress = GameState.initializeProgress stages
        let mutable quit = false

        Renderer.renderTitle ()

        while not quit do
            Renderer.renderStageSelection stages progress

            let input = Input.readStageSelection ()
            let normalizedInput = input.Trim().ToUpperInvariant()

            if normalizedInput = "Q" then
                quit <- true
            else
                match Int32.TryParse(normalizedInput) with
                | true, selectedStageId ->
                    let selectedStage =
                        stages
                        |> List.tryFind (fun stage -> stage.Id = selectedStageId)

                    match selectedStage with
                    | None ->
                        showMessageAndWait "Invalid stage number."

                    | Some stage ->
                        let score = runStage stage
                        let grade = GameLogic.scoreToGrade score
                        let cleared = GameLogic.isStageCleared score

                        progress <-
                            GameState.updateProgressAfterStage
                                stages
                                progress
                                selectedStageId
                                score

                        Renderer.renderStageResult stage score grade cleared
                        waitForAnyKey ()

                | false, _ ->
                    showMessageAndWait "Invalid input. Please enter a stage number or Q."

        printfn ""
        printfn "Thanks for playing!"

    [<EntryPoint>]
    let main _ =
        runGame ()
        0
