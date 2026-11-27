using System;

class Program
{
    static char[] board = new char[9];
    static string p1Name = "Player 1", p2Name = "Player 2";
    static int scoreP1 = 0, scoreP2 = 0;
    static int gameMode = 1, maxRounds = 3, currentRound = 1;
    static bool matchAborted = false;

    static readonly int[,] winLines =
    {
        {0, 1, 2}, {3, 4, 5}, {6, 7, 8},
        {0, 3, 6}, {1, 4, 7}, {2, 5, 8},
        {0, 4, 8}, {2, 4, 6}
    };

    static char[,] board5x5 = new char[5, 5];
    static bool[,,] scoredLines5x5 = new bool[5, 5, 4];

    static void Main()
    {
        while (true)
        {
            ShowMainMenu();
            if (gameMode == 0)
            {
                Console.Clear();
                Console.WriteLine("\nThank you for playing our C# Console Arcade! >_<");
                break;
            }

            SelectMatchFormat();
            RegisterPlayers();

            scoreP1 = 0; scoreP2 = 0; currentRound = 1; matchAborted = false;
            int winsNeeded = (maxRounds / 2) + 1;

            while (currentRound <= maxRounds && scoreP1 < winsNeeded && scoreP2 < winsNeeded && !matchAborted)
            {
                if (gameMode == 6) Play5x5SingleRound();
                else PlaySingleRound();

                if (matchAborted || scoreP1 >= winsNeeded || scoreP2 >= winsNeeded || currentRound >= maxRounds)
                    break;

                if (!PostRoundContinueMenu()) { matchAborted = true; break; }
                currentRound++;
            }

            ShowGrandChampionScreen();
        }
    }

    static bool HandleCommonKey(char key)
    {
        if (key == '0') { matchAborted = true; return true; }
        if (key == '?' || key == 'M' || key == 'H') { ShowUserManual(); return true; }
        return false;
    }

        static void ShowMainMenu()
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("╔═════════════════════════════════════════════════════════╗");
            Console.WriteLine("║          ITEC 102: CONSOLE ARCADE          [?] Manual   ║");
            Console.WriteLine("╠═════════════════════════════════════════════════════════╣");
            Console.WriteLine("║  SELECT GAME MODE:                                      ║");
            Console.WriteLine("║  [1] Classic 3x3 TTT       (3-in-a-row wins)            ║");
            Console.WriteLine("║  [2] Misere 3x3 TTT        (3-in-a-row LOSES)           ║");
            Console.WriteLine("║  [3] 3-Piece Moving TTT    (Max 3 pieces, move any)     ║");
            Console.WriteLine("║  [4] Wild 3x3 TTT          (Pick X or O every turn)     ║");
            Console.WriteLine("║  [5] 3x3 SOS Game          (Spell SOS & earn turns)     ║");
            Console.WriteLine("║  [6] 5x5 Point Battle      (Most 3-in-a-rows wins!)     ║");
            Console.WriteLine("║  [0] Exit Application                                   ║");
            Console.WriteLine("╚═════════════════════════════════════════════════════════╝");
            Console.Write("Select an option (0-6) or [?] for Manual: ");

            char key = char.ToUpper(Console.ReadKey(true).KeyChar);
            if (key == '?' || key == 'M' || key == 'H') { ShowUserManual(); continue; }
            if (key >= '0' && key <= '6') { gameMode = key - '0'; return; }
        }
    }

    static void ShowUserManual()
    {
        Console.Clear();
        Console.WriteLine("╔═════════════════════════════════════════════════════════╗");
        Console.WriteLine("║               USER MANUAL & HOW TO PLAY                 ║");
        Console.WriteLine("╠═════════════════════════════════════════════════════════╣");
        Console.WriteLine("║  CONTROLS:                                              ║");
        Console.WriteLine("║  * 3x3 Modes: Press keys 1-9 to pick a square.          ║");
        Console.WriteLine("║  * 5x5 Mode:  Type coordinate A1-E5 (e.g., B3) + Enter. ║");
        Console.WriteLine("║  * Press [?], [M], or [H] anytime to view this manual.  ║");
        Console.WriteLine("║  * Press/Type [0] during any match to stop & tally.     ║");
        Console.WriteLine("║  * Starting player alternates every round (P1 / P2).    ║");
        Console.WriteLine("╠═════════════════════════════════════════════════════════╣");
        Console.WriteLine("║  GAME MODES:                                            ║");
        Console.WriteLine("║  [1] CLASSIC: Get 3 X's or 3 O's in a row to win.       ║");
        Console.WriteLine("║  [2] MISERE:  Reverse! Getting 3-in-a-row LOSES.        ║");
        Console.WriteLine("║  [3] 3-PIECE: Max 3 pieces each. After 3, pick up one   ║");
        Console.WriteLine("║               of your pieces and move it to open slot.  ║");
        Console.WriteLine("║  [4] WILD:    Choose X or O on every turn. Any 3-in-a-  ║");
        Console.WriteLine("║               row you complete wins the round.          ║");
        Console.WriteLine("║  [5] SOS:     Place S or O. Spell S-O-S to score +1 pt  ║");
        Console.WriteLine("║               and get a bonus turn. Most points wins!   ║");
        Console.WriteLine("║  [6] 5x5 PTS: Fill the 5x5 grid. Every new 3-in-a-row   ║");
        Console.WriteLine("║               of your mark earns +1 pt. Most pts wins!  ║");
        Console.WriteLine("╚═════════════════════════════════════════════════════════╝");
        PauseKey();
    }

    static void SelectMatchFormat()
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("╔═════════════════════════════════════════════════════════╗");
            Console.WriteLine($"║  MODE: {GetModeName(),-35} [?] Manual   ║");
            Console.WriteLine("╠═════════════════════════════════════════════════════════╣");
            Console.WriteLine("║  SELECT MATCH FORMAT:                                   ║");
            Console.WriteLine("║  [1] Best of 3   (First to 2 wins)                      ║");
            Console.WriteLine("║  [2] Best of 5   (First to 3 wins)                      ║");
            Console.WriteLine("║  [3] Best of 10  (First to 6 wins)                      ║");
            Console.WriteLine("╚═════════════════════════════════════════════════════════╝");
            Console.Write("Select format (1-3) or [?] for Manual: ");

            char key = char.ToUpper(Console.ReadKey(true).KeyChar);
            if (key == '?' || key == 'M' || key == 'H') { ShowUserManual(); continue; }
            if (key == '1') { maxRounds = 3; return; }
            if (key == '2') { maxRounds = 5; return; }
            if (key == '3') { maxRounds = 10; return; }
        }
    }

    static void RegisterPlayers()
    {
        Console.Clear();
        Console.WriteLine("╔═════════════════════════════════════════════════════════╗");
        Console.WriteLine("║                  PLAYER REGISTRATION                    ║");
        Console.WriteLine("╚═════════════════════════════════════════════════════════╝");
        p1Name = GetCleanPlayerName("Enter Player 1 Name: ", "Player 1");
        p2Name = GetCleanPlayerName("Enter Player 2 Name: ", "Player 2");
    }

    static string GetCleanPlayerName(string prompt, string defaultName)
    {
        Console.Write(prompt);
        string raw = Console.ReadLine() ?? "";
        string clean = "";
        bool lastWasSpace = false;

        for (int i = 0; i < raw.Length; i++)
        {
            char c = raw[i];
            if (char.IsLetterOrDigit(c) || c == '-' || c == '\'' || c == '.')
            {
                clean += c;
                lastWasSpace = false;
            }
            else if ((c == ' ' || c == '\t') && !lastWasSpace && clean.Length > 0)
            {
                clean += ' ';
                lastWasSpace = true;
            }
        }

        clean = clean.Trim();
        if (clean == "") return defaultName;
        return clean.Length > 10 ? clean.Substring(0, 10).TrimEnd() : clean;
    }

    static void ResetBoard()
    {
        for (int i = 0; i < 9; i++) board[i] = (char)('1' + i);
    }

    static void Reset5x5Board()
    {
        for (int r = 0; r < 5; r++)
            for (int c = 0; c < 5; c++)
            {
                board5x5[r, c] = '.';
                for (int d = 0; d < 4; d++) scoredLines5x5[r, c, d] = false;
            }
    }

    static string GetModeName()
    {
        switch (gameMode)
        {
            case 1: return "Classic 3x3 Tic-Tac-Toe";
            case 2: return "Misere 3x3 Tic-Tac-Toe";
            case 3: return "3-Piece Moving Tic-Tac-Toe";
            case 4: return "Wild 3x3 Tic-Tac-Toe";
            case 5: return "3x3 SOS Game";
            case 6: return "5x5 3-in-a-Row Point Battle";
            default: return "Classic";
        }
    }

    static void DrawBoard(int sosP1 = 0, int sosP2 = 0)
    {
        Console.Clear();
        Console.WriteLine("╔═════════════════════════════════════════════════════════╗");
        Console.WriteLine($"║  {GetModeName(),-31} | Rd {currentRound,2}/{maxRounds,-2} [?] Manual  ║");
        Console.WriteLine("╚═════════════════════════════════════════════════════════╝");
        Console.WriteLine("  ┌───────────────┐     ┌─────────────────────────────────┐");
        Console.WriteLine($"  │   {board[0]} │ {board[1]} │ {board[2]}   │     │ {"MATCH METRICS",-31} │");
        Console.WriteLine("  │  ───┼───┼───  │     │ ─────────────────────────────── │");

        string p1Tag = (gameMode <= 3) ? $"{p1Name} [X]" : p1Name;
        string p2Tag = (gameMode <= 3) ? $"{p2Name} [O]" : p2Name;
        string scoreLine = (gameMode == 5)
            ? $"Series: {scoreP1}-{scoreP2} | SOS: {sosP1}-{sosP2}"
            : $"Series Score: P1 ({scoreP1}) - P2 ({scoreP2})";

        Console.WriteLine($"  │   {board[3]} │ {board[4]} │ {board[5]}   │     │ P1: {p1Tag,-27} │");
        Console.WriteLine($"  │  ───┼───┼───  │     │ P2: {p2Tag,-27} │");
        Console.WriteLine($"  │   {board[6]} │ {board[7]} │ {board[8]}   │     │ {scoreLine,-31} │");
        Console.WriteLine("  └───────────────┘     └─────────────────────────────────┘");
        Console.WriteLine("  [0] Stop Match Early   |   [?] [M] [H] View User Manual\n");
    }

    static void Draw5x5Board(int ptsP1, int ptsP2, int movesLeft)
    {
        Console.Clear();
        Console.WriteLine("╔═════════════════════════════════════════════════════════╗");
        Console.WriteLine($"║  {GetModeName(),-31} | Rd {currentRound,2}/{maxRounds,-2} [?] Manual  ║");
        Console.WriteLine("╚═════════════════════════════════════════════════════════╝");
        Console.WriteLine("      1   2   3   4   5     ┌─────────────────────────────┐");
        Console.WriteLine("    ┌───┬───┬───┬───┬───┐   │ MATCH METRICS               │");

        string[] sideLines =
        {
            "───────────────────────────",
            $"P1 [X]: {p1Name,-19}",
            $"P2 [O]: {p2Name,-19}",
            $"Round Pts: {ptsP1} - {ptsP2}",
            $"Series: {scoreP1} - {scoreP2} | Left: {movesLeft,2}"
        };

        for (int r = 0; r < 5; r++)
        {
            char rowLabel = (char)('A' + r);
            Console.WriteLine($"  {rowLabel} │ {board5x5[r, 0]} │ {board5x5[r, 1]} │ {board5x5[r, 2]} │ {board5x5[r, 3]} │ {board5x5[r, 4]} │   │ {sideLines[r],-27} │");
            if (r < 4) Console.WriteLine("    ├───┼───┼───┼───┼───┤   │                             │");
        }

        Console.WriteLine("    └───┴───┴───┴───┴───┘   └─────────────────────────────┘");
        Console.WriteLine("  Type A1-E5 + Enter | [0] Stop Match Early | [?] Manual\n");
    }

    static void Play5x5SingleRound()
    {
        Reset5x5Board();
        int moves = 0, ptsP1 = 0, ptsP2 = 0;
        int activePlayer = (currentRound % 2 == 1) ? 1 : 2;

        while (moves < 25 && !matchAborted)
        {
            string activeName = (activePlayer == 1) ? p1Name : p2Name;
            char mark = (activePlayer == 1) ? 'X' : 'O';
            int row = -1, col = -1;

            while (true)
            {
                Draw5x5Board(ptsP1, ptsP2, 25 - moves);
                Console.Write($"{activeName}'s turn [{mark}] — Enter cell (A1-E5): ");
                string input = (Console.ReadLine() ?? "").Trim().ToUpper();

                if (input == "0") { matchAborted = true; return; }
                if (input == "?" || input == "M" || input == "H") { ShowUserManual(); continue; }

                if (input.Length == 2 && input[0] >= 'A' && input[0] <= 'E' && input[1] >= '1' && input[1] <= '5')
                {
                    row = input[0] - 'A';
                    col = input[1] - '1';
                    if (board5x5[row, col] == '.') break;
                    Console.WriteLine("That cell is already taken!");
                }
                else Console.WriteLine("Invalid coordinate! Use Row A-E and Col 1-5 (e.g., B3).");

                PauseKey();
            }

            board5x5[row, col] = mark;
            moves++;

            int newPoints = CountNew5x5ThreeInARows(mark);
            if (newPoints > 0)
            {
                if (activePlayer == 1) ptsP1 += newPoints; else ptsP2 += newPoints;
                Draw5x5Board(ptsP1, ptsP2, 25 - moves);
                Console.WriteLine($"*** {activeName} SCORED +{newPoints} POINT(S)! ***");
                PauseKey();
            }

            activePlayer = (activePlayer == 1) ? 2 : 1;
        }

        Draw5x5Board(ptsP1, ptsP2, 0);
        if (ptsP1 > ptsP2) { scoreP1++; Console.WriteLine($"*** {p1Name} WINS ROUND {currentRound} ({ptsP1} pts to {ptsP2} pts)! ***"); }
        else if (ptsP2 > ptsP1) { scoreP2++; Console.WriteLine($"*** {p2Name} WINS ROUND {currentRound} ({ptsP2} pts to {ptsP1} pts)! ***"); }
        else Console.WriteLine($"=== ROUND {currentRound} TIED ({ptsP1} pts to {ptsP2} pts)! ===");
        PauseKey();
    }

    static int CountNew5x5ThreeInARows(char mark)
    {
        int newPts = 0;
        int[] dr = { 0, 1, 1, 1 }, dc = { 1, 0, 1, -1 };

        for (int r = 0; r < 5; r++)
            for (int c = 0; c < 5; c++)
                for (int d = 0; d < 4; d++)
                {
                    if (scoredLines5x5[r, c, d]) continue;
                    int r2 = r + dr[d] * 2, c2 = c + dc[d] * 2;
                    if (r2 >= 0 && r2 < 5 && c2 >= 0 && c2 < 5)
                    {
                        int r1 = r + dr[d], c1 = c + dc[d];
                        if (board5x5[r, c] == mark && board5x5[r1, c1] == mark && board5x5[r2, c2] == mark)
                        {
                            scoredLines5x5[r, c, d] = true;
                            newPts++;
                        }
                    }
                }
        return newPts;
    }

    static void AwardRoundWin(int winnerPlayer, string message, int sos1 = 0, int sos2 = 0)
    {
        if (winnerPlayer == 1) scoreP1++;
        else if (winnerPlayer == 2) scoreP2++;
        DrawBoard(sos1, sos2);
        Console.WriteLine(message);
        PauseKey();
    }
                        
    static void PlaySingleRound()
    {
        ResetBoard();
        int moves = 0, p1Pieces = 0, p2Pieces = 0, sosP1 = 0, sosP2 = 0;
        int activePlayer = (currentRound % 2 == 1) ? 1 : 2;

        while (true)
        {
            string activeName = (activePlayer == 1) ? p1Name : p2Name;
            char mark = (activePlayer == 1) ? 'X' : 'O';
            int maxMoves = (gameMode == 3) ? 30 : 9;

            if (gameMode == 3)
            {
                int currentPieces = (activePlayer == 1) ? p1Pieces : p2Pieces;
                int removeIdx = -1;
                if (currentPieces == 3)
                {
                    removeIdx = GetPieceToLift(activeName, mark);
                    if (matchAborted || removeIdx < 0) return;
                    board[removeIdx] = (char)('1' + removeIdx);
                }

                int placeIdx = GetOpenSlotInput(currentPieces == 3 ? $"{activeName}'s turn [{mark}], move piece to (1-9): " : $"{activeName}'s turn [{mark}], place piece (1-9): ", forbiddenIdx: removeIdx);
                if (matchAborted || placeIdx < 0) return;
                board[placeIdx] = mark;
                moves++;
                if (currentPieces < 3) { if (activePlayer == 1) p1Pieces++; else p2Pieces++; }

                if (HasThreeInARow(mark)) { AwardRoundWin(activePlayer, $"*** {activeName} WINS ROUND {currentRound}! ***"); return; }
            }
            else if (gameMode == 4)
            {
                mark = ChooseSymbol(activeName, 'X', 'O');
                if (matchAborted || mark == ' ') return;

                int idx = GetOpenSlotInput($"{activeName}'s turn — Place [{mark}] at (1-9): ");
                if (matchAborted || idx < 0) return;
                board[idx] = mark;
                moves++;

                if (HasThreeInARow(mark)) { AwardRoundWin(activePlayer, $"*** {activeName} COMPLETED '{mark}' AND WINS ROUND {currentRound}! ***"); return; }
            }
            else if (gameMode == 5)
            {
                mark = ChooseSymbol(activeName, 'S', 'O', sosP1, sosP2);
                if (matchAborted || mark == ' ') return;
              
                int idx = GetOpenSlotInput($"{activeName}'s turn — Place [{mark}] at (1-9): ", sosP1, sosP2);
                if (matchAborted || idx < 0) return;
                board[idx] = mark;
                moves++;

                int newSOS = CountSOSFormedAt(idx);
                if (newSOS > 0)
                {
                    if (activePlayer == 1) sosP1 += newSOS; else sosP2 += newSOS;
                    DrawBoard(sosP1, sosP2);
                    Console.WriteLine(moves < 9
                        ? $"*** {activeName} SCORED +{newSOS} SOS! BONUS TURN! ***"
                        : $"*** {activeName} SCORED +{newSOS} SOS ON FINAL MOVE! ***");
                    PauseKey();
                }

                if (moves == 9)
                {
                    if (sosP1 > sosP2) AwardRoundWin(1, $"*** {p1Name} WINS SOS ROUND ({sosP1} to {sosP2})! ***", sosP1, sosP2);
                    else if (sosP2 > sosP1) AwardRoundWin(2, $"*** {p2Name} WINS SOS ROUND ({sosP2} to {sosP1})! ***", sosP1, sosP2);
                    else AwardRoundWin(0, $"=== SOS ROUND TIED ({sosP1} to {sosP2})! ===", sosP1, sosP2);
                    return;
                }

                if (newSOS == 0) activePlayer = (activePlayer == 1) ? 2 : 1;
                continue;
            }
            else
            {
                int idx = GetOpenSlotInput($"{activeName}'s turn [{mark}] (Press 1-9): ");
                if (matchAborted || idx < 0) return;
                board[idx] = mark;
                moves++;

                if (HasThreeInARow(mark))
                {
                    if (gameMode == 1) AwardRoundWin(activePlayer, $"*** {activeName} WINS ROUND {currentRound}! ***");
                    else
                    {
                        int loser = activePlayer;
                        int winner = (loser == 1) ? 2 : 1;
                        string winnerName = (winner == 1) ? p1Name : p2Name;
                        AwardRoundWin(winner, $"*** {activeName} MADE 3-IN-A-ROW! {winnerName} WINS ROUND {currentRound}! ***");
                    }
                    return;
                }
            }

            if (moves >= maxMoves)
            {
                string drawMsg = (gameMode == 3)
                    ? "=== ROUND DRAW (30-move limit reached)! ==="
                    : "=== ROUND DRAW! No points awarded. ===";
                AwardRoundWin(0, drawMsg);
                return;
            }

            activePlayer = (activePlayer == 1) ? 2 : 1;
        }
    }

    static int GetOpenSlotInput(string prompt, int sos1 = 0, int sos2 = 0, int forbiddenIdx = -1)
    {
        while (true)
        {
            DrawBoard(sos1, sos2);
            Console.Write(prompt);
            char key = char.ToUpper(Console.ReadKey(true).KeyChar);
            if (HandleCommonKey(key)) { if (matchAborted) return -1; continue; }

            if (key >= '1' && key <= '9')
            {
                int idx = key - '1';
                if (idx == forbiddenIdx)
                {
                    Console.WriteLine("\nYou must move the piece to a DIFFERENT open slot!");
                    PauseKey();
                    continue;
                }
                if (board[idx] >= '1' && board[idx] <= '9') return idx;
            }
            Console.WriteLine("\nInvalid move or slot already occupied!");
            PauseKey();
        }
    }


    static int GetPieceToLift(string playerName, char mark)
    {
        while (true)
        {
            DrawBoard();
            Console.Write($"{playerName} [{mark}], all 3 pieces placed! Pick one of YOUR pieces to move (1-9): ");
            char key = char.ToUpper(Console.ReadKey(true).KeyChar);
            if (HandleCommonKey(key)) { if (matchAborted) return -1; continue; }

            if (key >= '1' && key <= '9')
            {
                int idx = key - '1';
                if (board[idx] == mark) return idx;
            }
            Console.WriteLine($"\nYou must select a slot containing your own [{mark}]!");
            PauseKey();
        }
    }

    static char ChooseSymbol(string playerName, char opt1, char opt2, int sos1 = 0, int sos2 = 0)
    {
        while (true)
        {
            DrawBoard(sos1, sos2);
            Console.Write($"{playerName}'s turn — Choose symbol [{opt1}] or [{opt2}]: ");
            char key = char.ToUpper(Console.ReadKey(true).KeyChar);
            if (HandleCommonKey(key)) { if (matchAborted) return ' '; continue; }
            if (key == opt1 || key == opt2) return key;

            Console.WriteLine($"\nInvalid choice! Press {opt1} or {opt2} (or 0 to quit).");
            PauseKey();
        }
    }

    static bool HasThreeInARow(char m)
    {
        for (int i = 0; i < 8; i++)
            if (board[winLines[i, 0]] == m && board[winLines[i, 1]] == m && board[winLines[i, 2]] == m)
                return true;
        return false;
    }

    static int CountSOSFormedAt(int lastIdx)
    {
        int count = 0;
        for (int i = 0; i < 8; i++)
        {
            int a = winLines[i, 0], b = winLines[i, 1], c = winLines[i, 2];
            if ((a == lastIdx || b == lastIdx || c == lastIdx) &&
                board[a] == 'S' && board[b] == 'O' && board[c] == 'S')
                count++;
        }
        return count;
    }

    static bool PostRoundContinueMenu()
    {
        int nextPlayer = ((currentRound + 1) % 2 == 1) ? 1 : 2;
        string nextStarter = (nextPlayer == 1) ? p1Name : p2Name;
        Console.Clear();
        while (true)
        {
            Console.WriteLine($"\nNext up: Round {currentRound + 1} of {maxRounds} ({nextStarter} goes first)");
            Console.Write("Press [1] Continue | [0] Stop Match | [?] Manual: ");
            char choice = char.ToUpper(Console.ReadKey(true).KeyChar);

            if (choice == '1') return true;
            if (choice == '0') return false;
            if (choice == '?' || choice == 'M' || choice == 'H') ShowUserManual();
            Console.Clear();
        }
    }


    static void ShowGrandChampionScreen()
    {
        Console.Clear();
        string statusText = matchAborted
            ? $"MATCH STOPPED EARLY (Round {currentRound} of {maxRounds})"
            : $"SERIES COMPLETED ({maxRounds}-Round Format)";

        string titleLabel = matchAborted ? "CURRENT LEADER" : "CHAMPION";
        string winnerBanner = scoreP1 > scoreP2
            ? $"{titleLabel}: {p1Name} ({scoreP1} vs {scoreP2})"
            : scoreP2 > scoreP1
                ? $"{titleLabel}: {p2Name} ({scoreP2} vs {scoreP1})"
                : $"SERIES TIED! ({scoreP1} vs {scoreP2})";

        Console.WriteLine("╔═════════════════════════════════════════════════════════╗");
        Console.WriteLine("║                 FINAL TOURNAMENT RESULTS                ║");
        Console.WriteLine("╠═════════════════════════════════════════════════════════╣");
        Console.WriteLine($"║  Mode:   {GetModeName(),-46} ║");
        Console.WriteLine($"║  Status: {statusText,-46} ║");
        Console.WriteLine("╠═════════════════════════════════════════════════════════╣");
        Console.WriteLine($"║  {winnerBanner,-53}  ║");
        Console.WriteLine("╚═════════════════════════════════════════════════════════╝");
        Console.WriteLine("\nPress any key to return to Main Menu...");
        Console.ReadKey(true);
    }

    static void PauseKey()
    {
        Console.Write("Press any key to continue...");
        Console.ReadKey(true);
    }
}
