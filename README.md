# F# Programming Quiz Game

A console-based programming quiz game written in **F#** and **.NET 10**.

The game helps players review major topics from **CS20200 Programming Principles**. Each stage is based on a lecture topic and contains both conceptual questions and code-completion questions.

---

## 1. Overview

This game has two main quiz types.

### Choice Quiz

The player selects an answer using the arrow keys and submits it with `Enter`.

```text
↑ / ↓ : Move selection
Enter : Submit answer
```

### Code Quiz

The player is given skeleton F# code containing a placeholder named `Here`.

The player writes only the code fragment that should replace `Here`. The game inserts the submitted fragment into the skeleton code, runs it locally with test cases, and checks whether the output is correct.

Example skeleton:

```fsharp
let square n = Here

printfn "%d" (square 5)
```

Example answer:

```text
n * n
::END
```

Each stage has a total time limit of **10 minutes**.

---

## 2. Requirements

To run this project, you need:

- F#
- .NET 10 SDK
- A terminal environment on Windows, macOS, or Linux

The game was developed and tested with:

```bash
dotnet run
```

---

## 3. How to Run

Clone the repository.

```bash
git clone https://github.com/sihyeonnim/programming-quiz-game.git
cd programming-quiz-game
```
Buile the game then, 
Run the game.

```bash
dotnet build
dotnet run
```

---

## 4. Project Structure

```text
programming-quiz-game/
├─ README.md
├─ QuizGame.fsproj
└─ src/
   ├─ Types.fs
   ├─ QuizData.fs
   ├─ GameLogic.fs
   ├─ Renderer.fs
   ├─ Input.fs
   ├─ GameState.fs
   └─ Program.fs
```

The F# source files are compiled in the order specified in `QuizGame.fsproj`.

---

## 5. Controls

### Stage Selection

Enter a stage number to start that stage.

```text
1
```

Enter `Q` to quit the game.

```text
Q
```

### Choice Quiz

Use the arrow keys to move the selected answer.

```text
↑ / ↓ : Move selection
Enter : Submit answer
```

### Code Quiz

In a Code Quiz, the game shows skeleton code containing `Here`.

The player should type only the code that replaces `Here`.

The following commands are supported while entering code:

```text
::END    Submit code
::UNDO   Remove previous submitted line
::CLEAR  Clear all submitted lines
ESC      Clear current line
Backspace edits current line
```

Unknown commands starting with `::` are ignored and are not inserted into the submitted code.

---

## 6. Gameplay

1. The player selects a stage.
2. The stage timer starts with 10 minutes.
3. The player solves Choice Quiz and Code Quiz questions.
4. The stage ends when all questions are answered or the stage time runs out.
5. The game calculates the score and grade.
6. The player returns to the stage selection screen.

---

## 7. Stages

The stages are based on Programming Principles lecture topics.

| Stage | Lecture Topic |
|---:|---|
| 1 | Lec 2 - Abstraction and Basic F# |
| 2 | Lec 3 - Integer Arithmetic |
| 3 | Lec 4 - Recursion |
| 4 | Lec 5 - Closures and Scope |
| 5 | Lec 6 - Data Abstraction |
| 6 | Lec 7 - Lists |
| 7 | Lec 8 - Built-in Lists and Options |
| 8 | Lec 9 - Higher-Order Functions |
| 9 | Lec 10 - Fold, Reduce, Set, and Map |
| 10 | Lec 11 - Modules and Namespaces |
| 11 | Lec 12 - Imperative Programming |
| 12 | Lec 13 - Active Patterns |
| 13 | Lec 14 - Object-Oriented Programming |
| 14 | Lec 15 - Polymorphism |
| 15 | Lec 16 - Interfaces |
| 16 | Lec 17 - Lazy Computation |
| 17 | Lec 18 - Streams and Memoization |
| 18 | Lec 19 - Asynchronous Computation |
| 19 | Lec 20 - Computation Expressions |
| 20 | Lec 21 - Monadic Parser |
| 21 | Lec 22 - Parser and Interpreter |

All stages are available from the beginning.

---

## 8. Grading System

Each stage gives a score based on the number of correct answers.

| Correct Answers | Grade |
|---:|:---:|
| 5 | A+ |
| 4 | A |
| 3 | B |
| 2 | C |
| 1 | D |
| 0 | F |

The best grade for each stage is shown on the stage selection screen.

---

## 9. Code Quiz Judge

Code Quiz is implemented as a local mini judge.

The game inserts the player's submitted code fragment into the skeleton code by replacing `Here`, saves the resulting F# code as a temporary `.fsx` file, and runs it using:

```bash
dotnet fsi
```

The output is compared with predefined expected outputs.

A Code Quiz answer is considered correct only if:

1. the submitted code compiles,
2. the submitted code finishes within the time limit,
3. the output exactly matches the expected output after trimming trailing whitespace.

> This is not a secure sandbox.  
> It runs submitted F# code locally on the user's machine.  
> Therefore, it should only be used with trusted local input.

---

## 10. Requirements Changes

The original requirements document described a console map where the player controlled an `@` character. The player was supposed to move the character with WASD, and when the time limit ended, the final position of the character would determine the submitted answer.

Several changes were made during implementation and testing.

### Change 1: Answer Submission Method

#### Original Requirement

```text
The player moves an @ character on a console map.
The answer is submitted based on the final position of the character.
```

#### Final Implementation

```text
The player selects an answer using the arrow keys.
The answer is submitted by pressing Enter.
```

#### Reason

During implementation and testing, moving an `@` character around the console map made the quiz harder to play in an unintended way.

The movement mechanic distracted from the main goal of the game, which is to test understanding of F# programming concepts.

The arrow-key selection method is simpler, clearer, and better suited for quiz questions.

### Change 2: Time Limit

#### Original Requirement

```text
Each question has a 10-second time limit.
When time runs out, the answer is automatically submitted.
```

#### Final Implementation

```text
Each stage has a total time limit of 10 minutes.
The remaining stage time is displayed while solving questions.
```

#### Reason

The 10-second per-question limit interfered with solving the questions, especially for programming and code-completion questions.

Players needed enough time to read code, understand the skeleton, and type a code fragment.

Changing the rule to a 10-minute stage timer keeps time pressure in the game while allowing players to focus on solving the problems.

### Change 3: Stage Locking

#### Original Requirement

```text
Stages can be locked or unlocked based on progress.
```

#### Final Implementation

```text
All stages are available from the beginning.
```

#### Reason

The final version contains many lecture-based stages.

Since the stages are tied to lecture topics, it is more useful for players to freely choose the topic they want to review.

The game still records the best grade for each stage.

### Change 4: Code Quiz Added

#### Original Requirement

```text
The game mainly uses O/X and multiple-choice answer zones.
```

#### Final Implementation

```text
The game includes Code Quiz questions.
The player fills in the Here placeholder in skeleton code.
The game runs the completed code against test cases.
```

#### Reason

Since this is a programming quiz game, code-completion questions better evaluate whether the player understands F# syntax and programming concepts.

The Code Quiz system was added to make the game more directly related to programming practice.

### Change 5: Background Music Removed

#### Original Requirement

```text
The game attempts to play background music from assets/bgm.wav.
If playback fails, the game continues without music.
```

#### Final Implementation

```text
The final submitted version does not include background music.
No audio file or audio module is required to run the game.
```

#### Reason

Background music was removed from the final submission to keep the project simple and more reliable for peer review. Audio playback can behave differently depending on the operating system and terminal environment. Removing the BGM feature makes the project easier to run from the README instructions alone.

---

## 11. LLM Usage

I used ChatGPT to help design and implement this project.

### What I used the LLM for

The LLM was used for:

- designing the overall game structure,
- writing F# source code,
- organizing source files and the `.fsproj` compile order,
- creating quiz data from lecture topics,
- implementing choice-based quiz input,
- implementing Code Quiz skeleton replacement,
- implementing the local mini judge for F# code fragments,
- implementing timer handling,
- drafting this README file,
- debugging compile-time and runtime errors.

### My role

I manually reviewed the requirements, tested the game with:

```bash
dotnet run
```

I checked whether the game behavior matched the intended design and gave correction instructions when the implementation did not work as expected.

### Parts that required repeated revision

Several parts required repeated testing and revision:

1. F# file ordering in `.fsproj`
2. Console input handling
3. Code Quiz command input such as `::END`, `::UNDO`, and `::CLEAR`
4. Timer display during Code Quiz
5. Background music playback behavior before BGM was removed
6. Balancing quiz answer choices

### What the LLM did not do correctly at first

The LLM was not able to perfectly implement the desired behavior on the first attempt.

In particular, the first design used a character movement system with an `@` symbol, but this made the quiz harder to play. The input system for Code Quiz also needed revision because mistyped commands starting with `::` were initially inserted into the submitted code.

The answer distribution also needed manual correction because many multiple-choice answers were initially concentrated on option 1.

### Final testing

The final submitted version was tested by running the program locally with:

```bash
dotnet run
```

I checked that:

- the game starts,
- stages can be selected,
- Choice Quiz questions can be answered,
- Code Quiz questions can be submitted,
- the stage timer is displayed,
- stage scores are calculated,
- and best grades are shown.

---

## 12. Notes for Reviewers

This game is intended to be simple and runnable from the terminal.

The most important features to test are:

1. The project runs with `dotnet run`.
2. Stage selection works.
3. Choice Quiz answers can be selected with arrow keys and submitted with `Enter`.
4. Code Quiz answers can be submitted with `::END`.
5. Code Quiz input can be edited with `Backspace`, `ESC`, `::UNDO`, and `::CLEAR`.
6. The stage timer is displayed.
7. The score and grade are shown after a stage ends.
