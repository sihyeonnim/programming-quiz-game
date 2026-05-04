# F# Programming Quiz Game

## Term Project Proposal / Requirements Document

**Course:** CS-20200: Programming Principles Spring 2026  
**Project Type:** Console-based game implemented in F# using .NET 10

---

## 1. Project Title

**F# Programming Quiz Game**

---

## 2. Overview

This project is a console-based quiz game about F# programming concepts. The player controls a character on a small text-based map using the **W, A, S, and D** keys. For each quiz question, the game displays a question and either two or three answer zones on the map.

The player must move the character to the answer zone they believe is correct before the time limit ends. When the time limit reaches zero, the game checks the player’s final position and submits the answer based on that position.

The game contains multiple topic-based stages. Each stage focuses on one F# programming topic and contains exactly five quiz questions. The player must answer at least three out of five questions correctly to clear a stage and unlock the next stage.

The game is intended to be simple, console-based, and realistic for a term project. It does not require graphics, sound effects, animations, online features, or external assets.

---

## 3. Game Rules

1. The game consists of multiple topic-based stages.
2. Each stage contains exactly **5 quiz questions**.
3. Each quiz question has either **2 or 3 answer zones**.
4. O/X questions must have exactly two answer zones: **O** and **X**.
5. Multiple-choice questions may have either two or three answer zones.
6. The player starts each question at the center of the map.
7. The player moves on the map using **W, A, S, and D**.
8. Each question has a fixed time limit of **10 seconds**.
9. When the timer ends, the player’s final position determines the submitted answer.
10. If the player is standing on the correct answer zone, the player receives **1 point**.
11. If the player is standing on an incorrect answer zone, the player receives **0 points**.
12. If the player is not standing on any answer zone when the timer ends, the answer is counted as incorrect.
13. After each question, the game displays whether the submitted answer was correct or incorrect.
14. After all five questions in a stage, the game displays the player’s score and grade for that stage.
15. A stage is cleared if the player answers at least **3 out of 5** questions correctly.
16. If the player clears a stage, the next stage becomes available.
17. If the player does not clear a stage, the player may retry that stage.
18. The game ends when the player chooses to quit from the stage selection screen.

---

## 4. Stage Selection Requirements

The game must provide a stage selection screen before the player starts a stage.

The stage selection screen must display:

1. The list of available stages.
2. The list of locked stages.
3. The best grade achieved for each unlocked stage.
4. A quit option.

The game must contain multiple topic-based stages. Example stages may include:

1. **Immutability and Mutability**
2. **Functions**
3. **Pattern Matching**
4. **Lists**
5. **Types and Records**
    ...

At the start of the game, only the first stage is unlocked. When the player clears a stage, the next stage becomes unlocked.

Locked stages must be displayed as locked and must not be selectable by the player.

Example stage selection screen:

```text
=== F# Programming Quiz Game ===

Select a stage:

1. Immutability and Mutability   Best Grade: A
2. Functions                     Best Grade: Not Attempted
3. Pattern Matching              Locked
4. Lists                         Locked
5. Types and Records             Locked
...

Q. Quit

Enter your choice:
```

If the player selects a locked stage, the game must display a message such as:

```text
This stage is locked. Clear the previous stage first.
```

---

## 5. User Input Requirements

The game must accept the following inputs:

| Key | Required Behavior |
|---|---|
| W | Move the player up by one cell |
| A | Move the player left by one cell |
| S | Move the player down by one cell |
| D | Move the player right by one cell |
| Q | Quit from the stage selection screen |

During a quiz question, the game must only use **W, A, S, and D** as movement inputs.

If the player enters an invalid key during a quiz question, the game must ignore the input or display a short message such as:

```text
Invalid input. Use W, A, S, or D.
```

Invalid input must not crash the program.

---

## 6. Map and Character Requirements

Each quiz question must display a small text-based map.

The map must include:

1. The player character.
2. Two or three answer zones.
3. Empty spaces or cells.
4. Clear boundaries so the player can see the map area.

The player character must be displayed using a visible symbol such as:

```text
P
```

Answer zones must be displayed using visible labels. For O/X questions, the answer zones must be displayed as:

```text
O
X
```

For multiple-choice questions, answer zones may be displayed using short labels such as:

```text
A
B
C
```

or short answer text if it fits in the console display.

The player must start each question at the center of the map.

The player must not be able to move outside the map. If the player attempts to move outside the map, the player’s position must remain unchanged.

For two-answer-zone questions:

1. One answer zone must be placed on the left side of the map.
2. One answer zone must be placed on the right side of the map.

For three-answer-zone questions:

1. One answer zone must be placed on the left side of the map.
2. One answer zone must be placed on the upper side of the map.
3. One answer zone must be placed on the right side of the map.

Example two-zone map:

```text
+-----------+
|           |
|  O     X  |
|     P     |
|           |
+-----------+
```

Example three-zone map:

```text
+-----------+
|     B     |
|           |
|  A  P  C  |
|           |
+-----------+
```

---

## 7. Quiz and Answer Zone Requirements

Each quiz question must include:

1. A question text.
2. Two or three answer zones.
3. A correct answer.
4. A 10-second time limit.

O/X questions must use exactly two answer zones:

```text
O
X
```

Multiple-choice questions may use either two or three answer zones.

For multiple-choice questions, each answer zone must display either:

1. A short answer label, such as A, B, or C; or
2. A short answer text, such as `let`, `match`, or `printfn`.

If labels are used, the game must display what each label means before or near the map.

Example:

```text
Question:
Which keyword is used to define an immutable value in F#?

A: let
B: mutable
C: match
```

The answer zones on the map may then be displayed as:

```text
A
B
C
```

The correct answer must be one of the displayed answer zones.

---

## 8. Timer and Answer Submission Requirements

Each question must have a fixed time limit of **10 seconds**.

The game must show the remaining time or otherwise clearly indicate that the player has limited time to move.

When the time limit ends, the game must automatically submit the player’s answer based on the player’s final position.

The submitted answer is determined as follows:

1. If the player is standing on an answer zone, that zone is submitted.
2. If the player is not standing on any answer zone, no answer is submitted and the question is marked incorrect.

The player must not be required to press an additional submit key.

After the answer is submitted, the game must display one of the following results:

```text
Correct!
```

or

```text
Incorrect.
```

If the player was not standing on any answer zone, the game may display:

```text
Incorrect. You were not standing on an answer zone.
```

---

## 9. Scoring and Grade Requirements

Each stage contains exactly five questions.

The player receives:

| Result | Points |
|---|---|
| Correct answer | 1 point |
| Incorrect answer | 0 points |
| No answer zone selected | 0 points |

After all five questions in a stage, the game must display the score out of 5.

Example:

```text
Stage Complete!
Score: 4 / 5
Grade: A
```

The grade must be assigned according to the following table:

| Correct Answers | Grade |
|---:|---|
| 0 | F |
| 1 | D |
| 2 | C |
| 3 | B |
| 4 | A |
| 5 | A+ |

The game must store the best grade achieved for each stage during a single execution of the program.

If the player replays a stage and receives a higher grade than before, the best grade for that stage must be updated.

If the player replays a stage and receives a lower grade than before, the previous best grade must remain displayed.

Persistent saving to a file is optional and is not required.

---

## 10. Stage Clear and Progression Requirements

A stage is cleared if the player answers at least **3 out of 5** questions correctly.

If the player clears a stage, the game must display a clear message such as:

```text
Stage Cleared!
The next stage has been unlocked.
```

If the player does not clear a stage, the game must display a failure message such as:

```text
Stage Not Cleared.
You need at least 3 correct answers to clear this stage.
You may retry this stage.
```

The next stage must only become selectable after the previous stage has been cleared.

The player must be able to return to the stage selection screen after completing a stage.

---

## 11. Game End Conditions

The game ends when the player chooses the quit option from the stage selection screen.

The game must not end immediately after a stage is completed unless the player chooses to quit.

When the player quits, the game must display a closing message such as:

```text
Thank you for playing F# Programming Quiz Game!
```

The game may also display the player’s best grades before quitting.

Example:

```text
Final Progress:

1. Immutability and Mutability   Best Grade: A+
2. Functions                     Best Grade: B
3. Pattern Matching              Best Grade: Not Attempted
4. Lists                         Locked
5. Types and Records             Locked

Thank you for playing F# Programming Quiz Game!
```

---

## 12. Sample Quiz Questions

The final game must include at least five quiz questions. The following sample questions may be used.

---

### Sample Question 1: O/X

```text
Question:
Does F# allow mutable variables?

Answer Zones:
O / X

Correct Answer:
O
```

Explanation for requirement checking:  
The answer is O because F# allows mutable variables when the `mutable` keyword is used.

---

### Sample Question 2: O/X

```text
Question:
In F#, values defined with let are immutable by default.

Answer Zones:
O / X

Correct Answer:
O
```

---

### Sample Question 3: Multiple Choice

```text
Question:
Which keyword is used to define a function or value in F#?

Answer Zones:
A: let
B: var
C: function

Correct Answer:
A
```

---

### Sample Question 4: Multiple Choice

```text
Question:
Which expression correctly represents a list of three integers in F#?

Answer Zones:
A: [1; 2; 3]
B: [1, 2, 3]
C: {1; 2; 3}

Correct Answer:
A
```

---

### Sample Question 5: Multiple Choice

```text
Question:
The following code causes a compile-time error. Which line causes the error?

1. let x = 10
2. x <- 20
3. printfn "%d" x

Answer Zones:
A: let x = 10
B: x <- 20
C: printfn "%d" x

Correct Answer:
B
```

Explanation for requirement checking:  
The answer is B because `x` is immutable by default, so assigning a new value with `<-` causes a compile-time error unless `x` is declared as mutable.

---

### Sample Question 6: Multiple Choice

```text
Question:
Which F# construct is commonly used to compare a value against different cases?

Answer Zones:
A: match
B: loop
C: class

Correct Answer:
A
```

---

### Sample Question 7: O/X

```text
Question:
In F#, pattern matching can be used with lists.

Answer Zones:
O / X

Correct Answer:
O
```

---

## 13. Example Interaction

The following example shows one possible interaction between the player and the game.

```text
=== F# Programming Quiz Game ===

Select a stage:

1. Immutability and Mutability   Best Grade: Not Attempted
2. Functions                     Locked
3. Pattern Matching              Locked
4. Lists                         Locked
5. Types and Records             Locked

Q. Quit

Enter your choice: 1
```

```text
Stage 1: Immutability and Mutability
Question 1 / 5

Question:
In F#, values defined with let are immutable by default.

Answer Zones:
O: True
X: False

Time Limit: 10 seconds

+-----------+
|           |
|  O     X  |
|     P     |
|           |
+-----------+

Move with W, A, S, D.
```

The player moves to the O zone before time runs out.

```text
Time is up!
Submitted Answer: O
Correct!
Current Score: 1 / 1
```

After five questions:

```text
Stage Complete!
Score: 3 / 5
Grade: B

Stage Cleared!
The next stage has been unlocked.
```

The game returns to the stage selection screen:

```text
=== F# Programming Quiz Game ===

Select a stage:

1. Immutability and Mutability   Best Grade: B
2. Functions                     Best Grade: Not Attempted
3. Pattern Matching              Locked
4. Lists                         Locked
5. Types and Records             Locked

Q. Quit

Enter your choice:
```

---

## 14. Requirements List

### General Requirements

**R1.** The game must be implemented in F# and run using .NET 10.  
**R2.** The game must run in the console.  
**R3.** The game must not require graphical UI, sound effects, animations, online features, or external assets.  
**R4.** The game must allow the player to quit from the stage selection screen.

---

### Stage Requirements

**R5.** The game must contain multiple topic-based stages.  
**R6.** Each stage must focus on one F# programming topic.  
**R7.** Each stage must contain exactly 5 quiz questions.  
**R8.** Only the first stage must be unlocked when the game starts.  
**R9.** A stage must be cleared when the player answers at least 3 out of 5 questions correctly.  
**R10.** Clearing a stage must unlock the next stage.  
**R11.** Locked stages must be displayed as locked.  
**R12.** Locked stages must not be selectable.  
**R13.** The player must be able to retry a stage after failing to clear it.

---

### Stage Selection Requirements

**R14.** The stage selection screen must display all stages.  
**R15.** The stage selection screen must display whether each stage is unlocked or locked.  
**R16.** The stage selection screen must display the best grade achieved for each unlocked stage.  
**R17.** The stage selection screen must provide a quit option.  
**R18.** The player must be able to select an unlocked stage from the stage selection screen.

---

### Map and Movement Requirements

**R19.** Each question must display a text-based map.  
**R20.** The player character must be visible on the map.  
**R21.** Answer zones must be visible on the map.  
**R22.** The player must start each question at the center of the map.  
**R23.** The player must move up by one cell when W is entered.  
**R24.** The player must move left by one cell when A is entered.  
**R25.** The player must move down by one cell when S is entered.  
**R26.** The player must move right by one cell when D is entered.  
**R27.** The player must not be able to move outside the map.  
**R28.** If the player attempts to move outside the map, the player’s position must remain unchanged.

---

### Answer Zone Requirements

**R29.** Each question must have either 2 or 3 answer zones.  
**R30.** O/X questions must have exactly 2 answer zones.  
**R31.** O/X answer zones must be labeled O and X.  
**R32.** Multiple-choice questions may have either 2 or 3 answer zones.  
**R33.** Multiple-choice answer zones must display either answer labels or short answer text.  
**R34.** For two-zone questions, one answer zone must be placed on the left side and one on the right side.  
**R35.** For three-zone questions, one answer zone must be placed on the left side, one on the upper side, and one on the right side.

---

### Timer and Submission Requirements

**R36.** Each question must have a fixed time limit of 10 seconds.  
**R37.** The game must indicate the time limit to the player.  
**R38.** When the time limit ends, the game must automatically submit the answer.  
**R39.** If the player is standing on an answer zone when time runs out, that zone must be submitted as the answer.  
**R40.** If the player is not standing on an answer zone when time runs out, the answer must be counted as incorrect.  
**R41.** The player must not need to press an additional submit key.

---

### Scoring and Grade Requirements

**R42.** A correct answer must give 1 point.  
**R43.** An incorrect answer must give 0 points.  
**R44.** Standing on no answer zone when time runs out must give 0 points.  
**R45.** After each question, the game must display whether the answer was correct or incorrect.  
**R46.** After five questions, the game must display the stage score out of 5.  
**R47.** A score of 0 must produce grade F.  
**R48.** A score of 1 must produce grade D.  
**R49.** A score of 2 must produce grade C.  
**R50.** A score of 3 must produce grade B.  
**R51.** A score of 4 must produce grade A.  
**R52.** A score of 5 must produce grade A+.  
**R53.** The game must preserve the best grade for each stage during a single execution of the program.  
**R54.** If a replayed stage produces a higher grade, the best grade must be updated.  
**R55.** If a replayed stage produces a lower grade, the previous best grade must remain unchanged.

---

### Game End Requirements

**R56.** The game must end when the player chooses the quit option from the stage selection screen.  
**R57.** The game must display a closing message when the player quits.  
**R58.** The game must not require persistent file saving.  
**R59.** The game may optionally display final progress before ending.