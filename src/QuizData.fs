namespace QuizGame

module QuizData =

    open Types

    let private choice label text =
        {
            Label = label
            Text = text
        }

    let private tc input expectedOutput =
        {
            Input = input
            ExpectedOutput = expectedOutput
        }

    let private choiceQuiz question choices correctLabel =
        Choice
            {
                Question = question
                Choices = choices
                CorrectLabel = correctLabel
            }

    let private codeQuiz question skeletonCode testCases =
        Code
            {
                Question = question
                SkeletonCode = skeletonCode
                Placeholder = "Here"
                TestCases = testCases
                TimeLimitMs = 3000
            }

    let stage1Abstraction =
        {
            Id = 1
            Title = "Lec 2: Abstraction and Basic F#"
            Quizzes =
                [
                    choiceQuiz
                        "What is the main role of abstraction in programming?"
                        [
                            choice "1" "To hide unnecessary details and focus on important ideas"
                            choice "2" "To make every implementation detail visible"
                            choice "3" "To avoid using functions"
                        ]
                        "1"

                    choiceQuiz
                        "Which construct is commonly used in F# to give a name to a value?"
                        [
                            choice "1" "let binding"
                            choice "2" "goto"
                            choice "3" "delete"
                        ]
                        "1"

                    codeQuiz
                        "Activity-style code problem: Fill Here so that square returns n * n."
                        """let square n = Here

printfn "%d" (square 5)
printfn "%d" (square -3)
"""
                        [
                            tc "" "25
9"
                        ]

                    choiceQuiz
                        "In F#, a function application usually does not require parentheses."
                        [
                            choice "O" "True"
                            choice "X" "False"
                        ]
                        "O"

                    choiceQuiz
                        "What does the type annotation int -> int mean?"
                        [
                            choice "1" "A list containing two integers"
                            choice "2" "A function from int to int"
                            choice "3" "A function that recieve two of integer pramameters"
                        ]
                        "2"
                ]
        }

    let stage2Integer =
        {
            Id = 2
            Title = "Lec 3: Integer Arithmetic"
            Quizzes =
                [
                    choiceQuiz
                        "Which suffix is used for uint32 literals in F#?"
                        [
                            choice "1" "L"
                            choice "2" "u"
                            choice "3" "uint32"
                        ]
                        "2"

                    choiceQuiz
                        "Which type can represent arbitrarily large integers in F#?"
                        [
                            choice "1" "bigint"
                            choice "2" "int8"
                            choice "3" "uint8"
                        ]
                        "1"

                    codeQuiz
                        "Activity-style code problem: Fill Here so that max4 returns the largest of four integers."
                        """let max4 a b c d = Here

printfn "%d" (max4 -42 42 0 -1)
printfn "%d" (max4 7 2 100 3)
"""
                        [
                            tc "" "42
100"
                        ]

                    choiceQuiz
                        "What happens to 0u - 1u in uint32 arithmetic?"
                        [
                            choice "1" "It becomes 0u"
                            choice "2" "It becomes -1u"
                            choice "3" "It wraps around to 4294967295u"
                        ]
                        "3"

                    choiceQuiz
                        "Two's complement is commonly used to represent signed integers."
                        [
                            choice "O" "True"
                            choice "X" "False"
                        ]
                        "O"
                ]
        }

    let stage3Recursion =
        {
            Id = 3
            Title = "Lec 4: Recursion"
            Quizzes =
                [
                    choiceQuiz
                        "Which keyword makes a function recursive in F#?"
                        [
                            choice "1" "loop"
                            choice "2" "rec"
                            choice "3" "again"
                        ]
                        "2"

                    choiceQuiz
                        "In purely functional programming, recursion cannot replace loop-style control flow."
                        [
                            choice "O" "True"
                            choice "X" "False"
                        ]
                        "X"

                    codeQuiz
                        "Activity-style code problem: Fill Here to call the recursive loop correctly and compute gcd."
                        """let gcd a b =
    let rec loop x y =
        if y = 0 then x
        else loop y (x % y)
    Here

printfn "%d" (gcd 360 210)
printfn "%d" (gcd 10 0)
"""
                        [
                            tc "" "30
10"
                        ]

                    choiceQuiz
                        "What is the main idea of recursion?"
                        [
                            choice "1" "A function calls itself"
                            choice "2" "A variable changes type at runtime"
                            choice "3" "A program never terminates"
                        ]
                        "1"

                    choiceQuiz
                        "In Newton's method for square roots, a guess is repeatedly improved."
                        [
                            choice "O" "True"
                            choice "X" "False"
                        ]
                        "O"
                ]
        }

    let stage4Closures =
        {
            Id = 4
            Title = "Lec 5: Closures and Scope"
            Quizzes =
                [
                    choiceQuiz
                        "What is shadowing?"
                        [
                            choice "1" "A function loses its arguments"
                            choice "2" "A variable becomes mutable automatically"
                            choice "3" "An inner binding hides an outer binding"
                        ]
                        "3"

                    choiceQuiz
                        "Which scoping rule does F# mainly use?"
                        [
                            choice "1" "Dynamic scoping"
                            choice "2" "Static or lexical scoping"
                            choice "3" "Random scoping"
                        ]
                        "2"

                    codeQuiz
                        "Homework-style code problem: Fill Here so that addNewline appends '\\n' only when needed."
                        """let addNewline (str: string) = Here

printf "%s" (addNewline "ABC")
printf "%s" (addNewline "XYZ\n")
"""
                        [
                            tc "" "ABC
XYZ
"
                        ]

                    choiceQuiz
                        "A closure stores a function body together with the environment in which it was defined."
                        [
                            choice "O" "True"
                            choice "X" "False"
                        ]
                        "O"

                    choiceQuiz
                        "Why is static scoping usually preferred?"
                        [
                            choice "1" "It is easier to reason about by reading the source code"
                            choice "2" "It makes every variable global"
                            choice "3" "It disables functions"
                        ]
                        "1"
                ]
        }

    let stage5Data =
        {
            Id = 5
            Title = "Lec 6: Data Abstraction"
            Quizzes =
                [
                    choiceQuiz
                        "Which F# data structure groups unnamed ordered values?"
                        [
                            choice "1" "Thread"
                            choice "2" "Namespace"
                            choice "3" "Tuple"
                        ]
                        "3"

                    choiceQuiz
                        "Which F# data structure groups named values?"
                        [
                            choice "1" "Record"
                            choice "2" "Tuple"
                            choice "3" "Set"
                        ]
                        "1"

                    codeQuiz
                        "Activity-style code problem: Fill Here so that equivalent rational numbers have the same representation when the denominator is negative."
                        """type RationalNumber = float * float

let makeRat n d = Here

let r0 = makeRat 1.0 (-2.0)
let r1 = makeRat (-1.0) 2.0
printfn "%b" (r0 = r1)
"""
                        [
                            tc "" "true"
                        ]

                    choiceQuiz
                        "Records in F# are mutable by default."
                        [
                            choice "O" "True"
                            choice "X" "False"
                        ]
                        "X"

                    choiceQuiz
                        "What is a discriminated union useful for?"
                        [
                            choice "1" "Representing a value that can be one of several cases"
                            choice "2" "Changing integer overflow behavior"
                            choice "3" "Running external commands"
                        ]
                        "1"
                ]
        }

    let stage6List =
        {
            Id = 6
            Title = "Lec 7: Lists"
            Quizzes =
                [
                    choiceQuiz
                        "What is the empty list in F#?"
                        [
                            choice "1" "None"
                            choice "2" " "
                            choice "3" "[]"
                        ]
                        "3"

                    choiceQuiz
                        "What does the :: operator do?"
                        [
                            choice "1" "Prepends an element to a list"
                            choice "2" "Deletes a list"
                            choice "3" "Converts a list into a string"
                        ]
                        "1"

                    codeQuiz
                        "Activity-style code problem: Fill Here so that last returns the last element of the list."
                        """let last lst = Here

printfn "%d" (last [1; 2; 3; 4; 5])
printfn "%s" (last ["a"; "bcd"; "efg"])
"""
                        [
                            tc "" "5
efg"
                        ]

                    choiceQuiz
                        "A list can be infinite sequence of values."
                        [
                            choice "O" "True"
                            choice "X" "False"
                        ]
                        "X"

                    choiceQuiz
                        "Which expression creates the list [1; 2; 3; 4]?"
                        [
                            choice "1" "Some [1; 2; 3; 4]"
                            choice "2" "1 + 2 + 3 + 4"
                            choice "3" "1 :: 2 :: 3 :: 4 :: []"
                        ]
                        "3"
                ]
        }

    let stage7BuiltInList =
        {
            Id = 7
            Title = "Lec 8: Built-in Lists and Options"
            Quizzes =
                [
                    choiceQuiz
                        "Which built-in operator is the cons operator for F# lists?"
                        [
                            choice "1" "::"
                            choice "2" "<-"
                            choice "3" "=>"
                        ]
                        "1"

                    choiceQuiz
                        "Which value represents a missing value in the option type?"
                        [
                            choice "1" "NullOnly"
                            choice "2" "Empty"
                            choice "3" "None"
                        ]
                        "3"

                    codeQuiz
                        "Activity-style code problem: Fill Here so that countEmptyList counts empty lists."
                        """let countEmptyList lst = Here

printfn "%d" (countEmptyList [[1; 2]; []; [3]; []; []])
printfn "%d" (countEmptyList [[]; [1]])
"""
                        [
                            tc "" "3
1"
                        ]

                    choiceQuiz
                        "Structural equality means that two values are equal if they have the same structure."
                        [
                            choice "O" "True"
                            choice "X" "False"
                        ]
                        "O"

                    choiceQuiz
                        "Which function returns the first element of a built-in list?"
                        [
                            choice "1" "List.head"
                            choice "2" "List.tail"
                            choice "3" "List.append"
                        ]
                        "1"
                ]
        }

    let stage8HigherOrder =
        {
            Id = 8
            Title = "Lec 9: Higher-Order Functions"
            Quizzes =
                [
                    choiceQuiz
                        "What is a higher-order function?"
                        [
                            choice "1" "A function that only works on integers"
                            choice "2" "A function that cannot be called"
                            choice "3" "A function that takes a function as input or returns a function"
                        ]
                        "3"

                    choiceQuiz
                        "Which built-in function is the identity function in F#?"
                        [
                            choice "1" "ignore"
                            choice "2" "id"
                            choice "3" "failwith"
                        ]
                        "2"

                    codeQuiz
                        "Activity-style code problem: Fill Here so that the tail-recursive map starts with an empty accumulator."
                        """let map f lst =
    let rec loop acc rest =
        match rest with
        | [] -> List.rev acc
        | hd :: tl -> loop (f hd :: acc) tl
    Here

printfn "%A" (map (fun x -> x * 2) [1; 2; 3])
printfn "%A" (map (fun s -> s + "!") ["a"; "b"])
"""
                        [
                            tc "" "[2; 4; 6]
[\"a!\"; \"b!\"]"
                        ]

                    choiceQuiz
                        "The operator >> represents function composition in F#."
                        [
                            choice "O" "True"
                            choice "X" "False"
                        ]
                        "O"

                    choiceQuiz
                        "Which expression applies a function twice?"
                        [
                            choice "1" "let twice f = f >> f"
                            choice "2" "let twice f = f + f"
                            choice "3" "let twice f = f <- f"
                        ]
                        "1"
                ]
        }

    let stage9HigherOrder2 =
        {
            Id = 9
            Title = "Lec 10: Fold, Reduce, Set, and Map"
            Quizzes =
                [
                    choiceQuiz
                        "What is the common name for the extra state argument in fold?"
                        [
                            choice "1" "constructor"
                            choice "2" "namespace"
                            choice "3" "accumulator"
                        ]
                        "3"

                    choiceQuiz
                        "Which function evaluates a list from left to right with an accumulator?"
                        [
                            choice "1" "fold"
                            choice "2" "foldBack"
                            choice "3" "printfn"
                        ]
                        "1"

                    codeQuiz
                        "Activity-style code problem: Fill Here so that reduce works and raises an error for an empty list."
                        """let reduce f lst = Here

printfn "%d" (reduce (+) [1; 2; 3])
printfn "%d" (reduce (*) [2; 3; 4])
"""
                        [
                            tc "" "6
24"
                        ]

                    choiceQuiz
                        "Map and reduce means applying a function to data, then combining the results."
                        [
                            choice "O" "True"
                            choice "X" "False"
                        ]
                        "O"

                    choiceQuiz
                        "What is a mathematical set?"
                        [
                            choice "1" "A list that must contain duplicates"
                            choice "2" "A collection of distinct objects"
                            choice "3" "A function that always returns unit"
                        ]
                        "2"
                ]
        }
    let stage10Modules =
        {
            Id = 10
            Title = "Lec 11: Modules and Namespaces"
            Quizzes =
                [
                    choiceQuiz
                        "Why does the order of Compile Include items matter in an F# .fsproj file?"
                        [
                            choice "1" "Because each file can only see files compiled before it"
                            choice "2" "Because XML files cannot contain more than one item"
                            choice "3" "Because F# ignores the last source file"
                        ]
                        "1"

                    choiceQuiz
                        "Which statement about namespaces is correct?"
                        [
                            choice "1" "Namespaces can directly contain let-bound values"
                            choice "2" "Multiple files can share the same namespace"
                            choice "3" "Namespaces are the same as private functions"
                        ]
                        "2"

                    codeQuiz
                        "Fill Here with the function name defined inside the module."
                        """module MathHelper =
    let add x y = x + y

printfn "%d" (MathHelper.Here 3 4)
"""
                        [
                            tc "" "7"
                        ]

                    choiceQuiz
                        "A module can group functions, values, and types together."
                        [
                            choice "O" "True"
                            choice "X" "False"
                        ]
                        "O"

                    choiceQuiz
                        "Which access modifier hides a value so that it is accessible only inside the enclosing module or file?"
                        [
                            choice "1" "public"
                            choice "2" "internal"
                            choice "3" "private"
                        ]
                        "3"
                ]
        }

    let stage11Imperative =
        {
            Id = 11
            Title = "Lec 12: Imperative Programming"
            Quizzes =
                [
                    choiceQuiz
                        "What is the only value of the unit type?"
                        [
                            choice "1" "null"
                            choice "2" "()"
                            choice "3" "0"
                        ]
                        "2"

                    choiceQuiz
                        "Which keyword creates a mutable location in F#?"
                        [
                            choice "1" "class"
                            choice "2" "namespace"
                            choice "3" "mutable"
                        ]
                        "3"

                    codeQuiz
                        "Fill Here with the assignment operator."
                        """let mutable x = 0
x Here 5
printfn "%d" x
"""
                        [
                            tc "" "5"
                        ]

                    choiceQuiz
                        "F# allows uninitialized mutable variables by default."
                        [
                            choice "O" "True"
                            choice "X" "False"
                        ]
                        "X"

                    choiceQuiz
                        "What does the ignore function do?"
                        [
                            choice "1" "Takes any value and returns unit"
                            choice "2" "Converts unit into int"
                            choice "3" "Makes a value mutable"
                        ]
                        "1"
                ]
        }

    let stage12ActivePatterns =
        {
            Id = 12
            Title = "Lec 13: Active Patterns"
            Quizzes =
                [
                    choiceQuiz
                        "What feature lets us define custom patterns for pattern matching?"
                        [
                            choice "1" "Active patterns"
                            choice "2" "Object constructors"
                            choice "3" "Integer suffixes"
                        ]
                        "1"

                    choiceQuiz
                        "What does a partial active pattern usually return when it succeeds?"
                        [
                            choice "1" "unit"
                            choice "2" "Some value"
                            choice "3" "A namespace"
                        ]
                        "2"

                    codeQuiz
                        "Fill Here so that the active pattern classifies even numbers."
                        """let (|Even|Odd|) n =
    if n % 2 = 0 then Here else Odd

match 10 with
| Even -> printfn "even"
| Odd -> printfn "odd"
"""
                        [
                            tc "" "even"
                        ]

                    choiceQuiz
                        "Active patterns can make parsing code more readable by hiding parsing details."
                        [
                            choice "O" "True"
                            choice "X" "False"
                        ]
                        "O"

                    choiceQuiz
                        "Which keyword is used for by-reference parameters?"
                        [
                            choice "1" "async"
                            choice "2" "yield"
                            choice "3" "byref"
                        ]
                        "3"
                ]
        }

    let stage13ObjectOriented =
        {
            Id = 13
            Title = "Lec 14: Object-Oriented Programming"
            Quizzes =
                [
                    choiceQuiz
                        "What is an object?"
                        [
                            choice "1" "A value that can only be an integer"
                            choice "2" "An instance that encapsulates state, properties, and methods"
                            choice "3" "A compile-order rule in fsproj"
                        ]
                        "2"

                    choiceQuiz
                        "What is encapsulation mainly about?"
                        [
                            choice "1" "Hiding data and implementation details"
                            choice "2" "Making every field public"
                            choice "3" "Removing all methods"
                        ]
                        "1"

                    codeQuiz
                        "Fill Here with the member name to read the balance."
                        """type BankAccount () =
    let mutable balance = 0
    member _.GetBalance () = balance
    member _.Deposit amount = balance <- balance + amount

let account = BankAccount()
account.Deposit 10
printfn "%d" (account.Here())
"""
                        [
                            tc "" "10"
                        ]

                    choiceQuiz
                        "In F#, functional transparency is often preferred when values are immutable."
                        [
                            choice "O" "True"
                            choice "X" "False"
                        ]
                        "O"

                    choiceQuiz
                        "Which concept allows a derived class to reuse or extend behavior from a base class?"
                        [
                            choice "1" "Lexical scoping"
                            choice "2" "Lazy evaluation"
                            choice "3" "Inheritance"
                        ]
                        "3"
                ]
        }

    let stage14Polymorphism =
        {
            Id = 14
            Title = "Lec 15: Polymorphism"
            Quizzes =
                [
                    choiceQuiz
                        "Which kind of polymorphism is shown by method overloading?"
                        [
                            choice "1" "Parametric polymorphism"
                            choice "2" "Ad-hoc polymorphism"
                            choice "3" "Lazy polymorphism"
                        ]
                        "2"

                    choiceQuiz
                        "What does the type of id look like?"
                        [
                            choice "1" "'a -> 'a"
                            choice "2" "int -> string"
                            choice "3" "unit -> unit"
                        ]
                        "1"

                    codeQuiz
                        "Fill Here with the operator name so that the function compiles."
                        """let same a b = a Here b

printfn "%b" (same 3 3)
printfn "%b" (same "a" "b")
"""
                        [
                            tc "" "true
false"
                        ]

                    choiceQuiz
                        "Parametric polymorphism allows functions like id to work with many types."
                        [
                            choice "O" "True"
                            choice "X" "False"
                        ]
                        "O"

                    choiceQuiz
                        "Which operation converts a boxed value back to its original type?"
                        [
                            choice "1" "box"
                            choice "2" "async"
                            choice "3" "unbox"
                        ]
                        "3"
                ]
        }

    let stage15Interfaces =
        {
            Id = 15
            Title = "Lec 16: Interfaces"
            Quizzes =
                [
                    choiceQuiz
                        "Why does F# avoid the diamond problem?"
                        [
                            choice "1" "Because multiple class inheritance is not allowed"
                            choice "2" "Because interfaces cannot have names"
                            choice "3" "Because all classes are records"
                        ]
                        "1"

                    choiceQuiz
                        "What do we usually say a class does with an interface?"
                        [
                            choice "1" "Deletes it"
                            choice "2" "Implements it"
                            choice "3" "Parses it"
                        ]
                        "2"

                    codeQuiz
                        "Fill Here with the interface method name."
                        """type IAdder =
    abstract Add : int -> int -> int

type SimpleAdder () =
    interface IAdder with
        member _.Add x y = x + y

let adder = SimpleAdder() :> IAdder
printfn "%d" (adder.Here 2 5)
"""
                        [
                            tc "" "7"
                        ]

                    choiceQuiz
                        "An interface can be instantiated directly with a constructor."
                        [
                            choice "O" "True"
                            choice "X" "False"
                        ]
                        "X"

                    choiceQuiz
                        "Which .NET interface is commonly related to object comparison?"
                        [
                            choice "1" "IEnumerable"
                            choice "2" "IDisposable"
                            choice "3" "IComparable"
                        ]
                        "3"
                ]
        }

    let stage16Lazy =
        {
            Id = 16
            Title = "Lec 17: Lazy Computation"
            Quizzes =
                [
                    choiceQuiz
                        "What is a thunk?"
                        [
                            choice "1" "A function of unit that delays evaluation"
                            choice "2" "A mutable integer"
                            choice "3" "A namespace alias"
                        ]
                        "1"

                    choiceQuiz
                        "What does forcing a delayed expression mean?"
                        [
                            choice "1" "Deleting it"
                            choice "2" "Evaluating it"
                            choice "3" "Changing its type"
                        ]
                        "2"

                    codeQuiz
                        "Fill Here so that the delayed computation is forced."
                        """let delayed = fun () -> 40 + 2
printfn "%d" (delayed Here)
"""
                        [
                            tc "" "()"
                        ]

                    choiceQuiz
                        "F# normally uses eager evaluation."
                        [
                            choice "O" "True"
                            choice "X" "False"
                        ]
                        "O"

                    choiceQuiz
                        "Why can streams help represent values changing over time?"
                        [
                            choice "1" "They remove all values"
                            choice "2" "They make every value mutable"
                            choice "3" "They can represent a sequence of values produced over time"
                        ]
                        "3"
                ]
        }

    let stage17Streams =
        {
            Id = 17
            Title = "Lec 18: Streams and Memoization"
            Quizzes =
                [
                    choiceQuiz
                        "What is a stream in the lecture's custom definition?"
                        [
                            choice "1" "A delayed list"
                            choice "2" "A file path"
                            choice "3" "A class constructor"
                        ]
                        "1"

                    choiceQuiz
                        "What problem does memoization solve?"
                        [
                            choice "1" "It forces every expression to recompute"
                            choice "2" "It remembers an evaluated value for reuse"
                            choice "3" "It prevents all function calls"
                        ]
                        "2"

                    codeQuiz
                        "Fill Here with the correct value constructor."
                        """let x = lazy 42
printfn "%d" (x.Here())
"""
                        [
                            tc "" "Force"
                        ]

                    choiceQuiz
                        "F# lazy expressions use memoization internally."
                        [
                            choice "O" "True"
                            choice "X" "False"
                        ]
                        "O"

                    choiceQuiz
                        "Which function can generate a sequence on demand from a state?"
                        [
                            choice "1" "List.rev"
                            choice "2" "String.length"
                            choice "3" "Seq.unfold"
                        ]
                        "3"
                ]
        }

    let stage18Async =
        {
            Id = 18
            Title = "Lec 19: Asynchronous Computation"
            Quizzes =
                [
                    choiceQuiz
                        "What does asynchrony mean?"
                        [
                            choice "1" "A computation can execute independently of the main flow"
                            choice "2" "A value cannot have a type"
                            choice "3" "A list cannot be empty"
                        ]
                        "1"

                    choiceQuiz
                        "Which type represents an F# asynchronous computation?"
                        [
                            choice "1" "seq<'T>"
                            choice "2" "Async<'T>"
                            choice "3" "Map<'T>"
                        ]
                        "2"

                    codeQuiz
                        "Fill Here with the function that waits for the async result."
                        """let work = async { return 21 + 21 }
let result = work |> Async.Here
printfn "%d" result
"""
                        [
                            tc "" "RunSynchronously"
                        ]

                    choiceQuiz
                        "Async.Start starts an async computation without waiting for its result."
                        [
                            choice "O" "True"
                            choice "X" "False"
                        ]
                        "O"

                    choiceQuiz
                        "Which function can run multiple async computations in parallel?"
                        [
                            choice "1" "List.head"
                            choice "2" "Console.ReadLine"
                            choice "3" "Async.Parallel"
                        ]
                        "3"
                ]
        }

    let stage19ComputationExpression =
        {
            Id = 19
            Title = "Lec 20: Computation Expressions"
            Quizzes =
                [
                    choiceQuiz
                        "Which one is an example of a computation expression?"
                        [
                            choice "1" "let mutable"
                            choice "2" "seq { ... }"
                            choice "3" "int32"
                        ]
                        "2"

                    choiceQuiz
                        "In this class, a monad is described with a type constructor and which two operations?"
                        [
                            choice "1" "Bind and Return"
                            choice "2" "Read and Write"
                            choice "3" "Box and Unbox"
                        ]
                        "1"

                    codeQuiz
                        "Fill Here so that the sequence yields the number."
                        """let numbers =
    seq {
        Here 1
        yield 2
    }

numbers |> Seq.iter (printfn "%d")
"""
                        [
                            tc "" "yield"
                        ]

                    choiceQuiz
                        "Computation expressions can hide low-level computation details behind convenient syntax."
                        [
                            choice "O" "True"
                            choice "X" "False"
                        ]
                        "O"

                    choiceQuiz
                        "Which keyword in computation expressions binds the result of a wrapped computation?"
                        [
                            choice "1" "yield"
                            choice "2" "match"
                            choice "3" "let!"
                        ]
                        "3"
                ]
        }

    let stage20MonadicParser =
        {
            Id = 20
            Title = "Lec 21: Monadic Parser"
            Quizzes =
                [
                    choiceQuiz
                        "What is parsing?"
                        [
                            choice "1" "Transforming a string into an AST based on a grammar"
                            choice "2" "Changing every value into unit"
                            choice "3" "Starting an async computation"
                        ]
                        "1"

                    choiceQuiz
                        "What does AST stand for?"
                        [
                            choice "1" "Automatic State Table"
                            choice "2" "Abstract Syntax Tree"
                            choice "3" "Async Stream Type"
                        ]
                        "2"

                    codeQuiz
                        "Fill Here with the AST case for a number."
                        """type Expr =
    | Number of int
    | Add of Expr * Expr

let e = Here 42

match e with
| Number n -> printfn "%d" n
| Add _ -> printfn "add"
"""
                        [
                            tc "" "Number"
                        ]

                    choiceQuiz
                        "An AST is abstract because different concrete strings can correspond to the same structure."
                        [
                            choice "O" "True"
                            choice "X" "False"
                        ]
                        "O"

                    choiceQuiz
                        "In BNF, symbols with angle brackets are usually called what?"
                        [
                            choice "1" "Terminals"
                            choice "2" "Comments"
                            choice "3" "Nonterminals"
                        ]
                        "3"
                ]
        }

    let stage21Interpreter =
        {
            Id = 21
            Title = "Lec 22: Parser and Interpreter"
            Quizzes =
                [
                    choiceQuiz
                        "Why do arithmetic parsers need precedence rules?"
                        [
                            choice "1" "To decide how operators such as + and * group"
                            choice "2" "To remove all numbers"
                            choice "3" "To make every grammar left-recursive"
                        ]
                        "1"

                    choiceQuiz
                        "What problem can left-recursive parser rules cause in a recursive parser?"
                        [
                            choice "1" "Integer overflow only"
                            choice "2" "Infinite recursion or stack overflow"
                            choice "3" "Automatic memoization"
                        ]
                        "2"

                    codeQuiz
                        "Fill Here with the recursive function name used inside evaluate."
                        """type Expr =
    | Number of int
    | Add of Expr * Expr

let rec evaluate expr =
    match expr with
    | Number n -> n
    | Add (a, b) -> Here a + Here b

let e = Add (Number 1, Add (Number 2, Number 3))
printfn "%d" (evaluate e)
"""
                        [
                            tc "" "evaluate"
                        ]

                    choiceQuiz
                        "An interpreter evaluates an AST to produce a value."
                        [
                            choice "O" "True"
                            choice "X" "False"
                        ]
                        "O"

                    choiceQuiz
                        "Which F# feature makes implementing interpreters concise?"
                        [
                            choice "1" "Pattern matching on discriminated unions"
                            choice "2" "Only using mutable variables"
                            choice "3" "Ignoring all expressions"
                        ]
                        "1"
                ]
        }

    let allStages : Stage list =
        [
            stage1Abstraction
            stage2Integer
            stage3Recursion
            stage4Closures
            stage5Data
            stage6List
            stage7BuiltInList
            stage8HigherOrder
            stage9HigherOrder2
            stage10Modules
            stage11Imperative
            stage12ActivePatterns
            stage13ObjectOriented
            stage14Polymorphism
            stage15Interfaces
            stage16Lazy
            stage17Streams
            stage18Async
            stage19ComputationExpression
            stage20MonadicParser
            stage21Interpreter
        ]