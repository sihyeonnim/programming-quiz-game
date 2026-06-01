namespace QuizGame

module Types =

    type Choice =
        {
            Label: string
            Text: string
        }

    type ChoiceQuiz =
        {
            Question: string
            Choices: Choice list
            CorrectLabel: string
        }

    type CodeTestCase =
        {
            Input: string
            ExpectedOutput: string
        }

    type CodeQuiz =
        {
            Question: string
            SkeletonCode: string
            Placeholder: string
            TestCases: CodeTestCase list
            TimeLimitMs: int
        }

    type Quiz =
        | Choice of ChoiceQuiz
        | Code of CodeQuiz

    type Stage =
        {
            Id: int
            Title: string
            Quizzes: Quiz list
        }

    type Grade =
        | F
        | D
        | C
        | B
        | A
        | APlus

    type StageProgress =
        {
            StageId: int
            IsUnlocked: bool
            BestGrade: Grade option
        }

    type GameProgress =
        {
            StageProgresses: StageProgress list
        }

    type QuestionResult =
        {
            SubmittedAnswer: string option
            IsCorrect: bool
            Feedback: string
        }