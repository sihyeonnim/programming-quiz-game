namespace QuizGame

module Input =

    open System
    open System.Text

    type ChoiceInput =
        | MoveUp
        | MoveDown
        | Submit
        | NoInput

    type CodeInputResult =
        | CodeSubmitted of string
        | CodeTimeOver of string

    let readStageSelection () : string =
        printf "> "
        let input = Console.ReadLine()

        if isNull input then
            ""
        else
            input.Trim()

    let tryReadChoiceInput () : ChoiceInput =
        if Console.KeyAvailable then
            let keyInfo = Console.ReadKey(true)

            match keyInfo.Key with
            | ConsoleKey.UpArrow -> MoveUp
            | ConsoleKey.DownArrow -> MoveDown
            | ConsoleKey.Enter -> Submit
            | _ -> NoInput
        else
            NoInput

    let clearPendingKeys () =
        try
            while Console.KeyAvailable do
                Console.ReadKey(true) |> ignore
        with
        | _ -> ()

    let readCodeWithTimer
        (getTimeLeft: unit -> TimeSpan)
        (render: TimeSpan -> string list -> string -> unit)
        : CodeInputResult =

        let submittedLines = ResizeArray<string>()
        let currentLine = StringBuilder()

        let mutable finished = false
        let mutable submitted = false
        let mutable lastDisplayedSecond = -1

        let buildCode () =
            let builder = StringBuilder()

            for line in submittedLines do
                builder.AppendLine(line) |> ignore

            if currentLine.Length > 0 then
                builder.Append(currentLine.ToString()) |> ignore

            builder.ToString()

        let redraw () =
            let timeLeft = getTimeLeft ()
            render timeLeft (List.ofSeq submittedLines) (currentLine.ToString())

        let handleSubmittedLine (line: string) =
            let trimmed = line.Trim()

            match trimmed with
            | "::END" ->
                finished <- true
                submitted <- true

            | "::UNDO" ->
                if submittedLines.Count > 0 then
                    submittedLines.RemoveAt(submittedLines.Count - 1)

                redraw()

            | "::CLEAR" ->
                submittedLines.Clear()
                redraw()

            | command when command.StartsWith("::") ->
                // Unknown command-like input.
                // Do not add it to submitted code.
                redraw()

            | _ ->
                submittedLines.Add(line)
                redraw()

        clearPendingKeys()
        redraw()

        while not finished do
            let timeLeft = getTimeLeft ()

            if timeLeft <= TimeSpan.Zero then
                finished <- true
                submitted <- false
            else
                let currentSecond = int timeLeft.TotalSeconds

                if currentSecond <> lastDisplayedSecond then
                    lastDisplayedSecond <- currentSecond
                    redraw()

                if Console.KeyAvailable then
                    let keyInfo = Console.ReadKey(true)

                    match keyInfo.Key with
                    | ConsoleKey.Enter ->
                        let line = currentLine.ToString()
                        currentLine.Clear() |> ignore
                        handleSubmittedLine line

                    | ConsoleKey.Backspace ->
                        if currentLine.Length > 0 then
                            currentLine.Remove(currentLine.Length - 1, 1) |> ignore
                            redraw()

                    | ConsoleKey.Escape ->
                        currentLine.Clear() |> ignore
                        redraw()

                    | _ ->
                        let ch = keyInfo.KeyChar

                        if not (Char.IsControl ch) then
                            currentLine.Append(ch) |> ignore
                            redraw()

                System.Threading.Thread.Sleep(30)

        let code = buildCode ()

        if submitted then
            CodeSubmitted code
        else
            CodeTimeOver code