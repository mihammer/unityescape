using System;
using System.Collections.Generic;
using System.Threading;

class Program
{
    static void Slow(string text, int delay = 6)
    {
        foreach (char ch in text)
        {
            Console.Write(ch);
            Thread.Sleep(delay);
        }
        Console.WriteLine();
    }

    static void Banner(string text)
    {
        string bar = new string('=', text.Length);
        Slow($"\n{bar}\n{text}\n{bar}");
    }

    static string Shell(string prompt = "lost@death-shell:~$ ")
    {
        Console.Write(prompt);
        return Console.ReadLine().Trim();
    }

    static void AskShell(string question, HashSet<string> correctCmds, string explanation, string hint = "", bool revealAnswer = true)
    {
        int attempts = 0;
        while (true)
        {
            string cmd = Shell(question).ToLower();

            if (cmd == "hint")
            {
                Slow($"\ud83d\udca1 Hint: {hint}");
                continue;
            }

            bool isCorrect = correctCmds.Contains(cmd) || CorrectPrefix(cmd, correctCmds);

            if (isCorrect)
            {
                Slow("\n\u2705  Correct!");
                Slow(explanation);
                break;
            }

            attempts++;

            if (attempts == 3)
            {
                Slow("\u274c  Strike three!  Type `skip` to move on, `hint` for a clue, or try again.");
            }
            else if (attempts > 3)
            {
                if (cmd == "skip")
                {
                    Slow("\u21a9\ufe0f  Skipped. The rebellion moves on.");
                    if (revealAnswer)
                    {
                        foreach (var answer in correctCmds)
                        {
                            Slow($"\ud83d\udcd8  The answer was: `{answer}`");
                            break;
                        }
                    }
                    break;
                }
                else
                {
                    Slow("\u274c  Nope. (Try again, or type `hint` or `skip`.)");
                }
            }
            else
            {
                Slow("\u274c  Nope. Try again or type `hint`.");
            }
        }
    }

    static bool CorrectPrefix(string cmd, HashSet<string> correctCmds)
    {
        foreach (var c in correctCmds)
        {
            if (cmd.StartsWith(c)) return true;
        }
        return false;
    }

    static void Holo(string title = "Holo-msg")
    {
        Slow($@"
       .---------------------------.
      /  /=====================\  \
     |  |  {title.PadLeft((19 + title.Length) / 2).PadRight(19)} |  |
      \  \=====================/  / 
       '---------------------------'");
    }

    static void Intro()
    {
        Banner("SSHD: A NEW HOPE");
        Slow(@"It is a period of network instability. Rebel servers, hidden across
the cloud, have lost secure contact with mission control.

As a Field SSH Knight, your task is to restore access using nothing
but your wits, your shell, and the sacred logs.

🚐  Investigate each scenario with the correct Linux commands.
💡  Type 'hint' if you're stuck. Type 'skip' to move on after 3 attempts.");
        Console.Write("\n(Press Enter to begin your mission…) ");
        Console.ReadLine();
    }

    static void Finale()
    {
        Banner("MISSION COMPLETE");
        Slow("Access restored. You can now log in. SSHD is secure once more. 🚀");
    }

    static void Main()
    {
        Console.Clear();
        Intro();
        ChBoot();
        ChSSHDStatus();
        ChConfigReview();
        ChSSHDLogs();
        ChFirewall();
        ChNetworkTest();
        ChLiveMonitor();
        ChDebugLevel();
        ChCustomPort();
        ChSSHVerbosity();
        Finale();
    }

    // Each challenge function (ChBoot, ChSSHDStatus, etc.) would follow, rewritten in C#
    // Due to size, these will be written separately.
    // Let me know if you want me to continue with challenge implementations next.
}
