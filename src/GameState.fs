namespace QuizGame

module GameState =

    open Types
    open GameLogic

    let initializeProgress (stages: Stage list) : GameProgress =
        let progresses =
            stages
            |> List.map (fun stage ->
                {
                    StageId = stage.Id
                    IsUnlocked = true
                    BestGrade = None
                })

        {
            StageProgresses = progresses
        }

    let isStageUnlocked (_progress: GameProgress) (_stageId: int) : bool =
        true

    let updateProgressAfterStage
        (_stages: Stage list)
        (progress: GameProgress)
        (stageId: int)
        (score: int)
        : GameProgress =

        let grade = scoreToGrade score

        let updatedProgresses =
            progress.StageProgresses
            |> List.map (fun item ->
                if item.StageId = stageId then
                    let updatedBestGrade =
                        if isBetterGrade grade item.BestGrade then
                            Some grade
                        else
                            item.BestGrade

                    {
                        item with
                            BestGrade = updatedBestGrade
                    }
                else
                    item)

        {
            StageProgresses = updatedProgresses
        }