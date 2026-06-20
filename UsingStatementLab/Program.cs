using UsingStatementLab.Demos;
using UsingStatementLab.Exercises;

while (true)
{
    Console.WriteLine();
    Console.WriteLine("Using Statement Lab");
    Console.WriteLine("1. Basic using Statement Demo");
    Console.WriteLine("2. using Exception Safety Demo");
    Console.WriteLine("3. try/finally Equivalent Demo");
    Console.WriteLine("4. using Declaration Demo");
    Console.WriteLine("5. using Statement vs using Declaration Demo");
    Console.WriteLine("6. Disposal Order Demo");
    Console.WriteLine("7. Nested using Blocks Demo");
    Console.WriteLine("8. Multiple Resources One using Demo");
    Console.WriteLine("9. File Write using Demo");
    Console.WriteLine("10. File Read using Demo");
    Console.WriteLine("11. Stream Ownership leaveOpen Demo");
    Console.WriteLine("12. Custom Disposable Service Demo");
    Console.WriteLine("13. ObjectDisposedException Demo");
    Console.WriteLine("14. Refactor Manual Cleanup to using Demo");
    Console.WriteLine("15. Event Subscription using Demo");
    Console.WriteLine("16. Timer using Demo");
    Console.WriteLine("17. await using Demo");
    Console.WriteLine("18. using vs await using Demo");
    Console.WriteLine("19. using Directive vs Statement Demo");
    Console.WriteLine("20. using Anti-Patterns Demo");
    Console.WriteLine("21. Safe CSV Export Demo");
    Console.WriteLine("22. Safe CSV Import Demo");
    Console.WriteLine("23. Student Challenges");
    Console.WriteLine("24. Student Challenge Solutions");
    Console.WriteLine("0. Exit");
    Console.Write("Choose an option: ");

    var choice = Console.ReadLine();
    Console.WriteLine();

    switch (choice)
    {
        case "1":
            BasicUsingStatementDemo.Run();
            break;
        case "2":
            UsingExceptionSafetyDemo.Run();
            break;
        case "3":
            TryFinallyEquivalentDemo.Run();
            break;
        case "4":
            UsingDeclarationDemo.Run();
            break;
        case "5":
            UsingStatementVsDeclarationDemo.Run();
            break;
        case "6":
            DisposalOrderDemo.Run();
            break;
        case "7":
            NestedUsingBlocksDemo.Run();
            break;
        case "8":
            MultipleResourcesOneUsingDemo.Run();
            break;
        case "9":
            FileWriteUsingDemo.Run();
            break;
        case "10":
            FileReadUsingDemo.Run();
            break;
        case "11":
            StreamOwnershipLeaveOpenDemo.Run();
            break;
        case "12":
            CustomDisposableServiceDemo.Run();
            break;
        case "13":
            ObjectDisposedExceptionDemo.Run();
            break;
        case "14":
            RefactorManualCleanupToUsingDemo.Run();
            break;
        case "15":
            EventSubscriptionUsingDemo.Run();
            break;
        case "16":
            await TimerUsingDemo.RunAsync();
            break;
        case "17":
            await AwaitUsingDemo.RunAsync();
            break;
        case "18":
            await UsingVsAwaitUsingDemo.RunAsync();
            break;
        case "19":
            UsingDirectiveVsStatementDemo.Run();
            break;
        case "20":
            UsingAntiPatternsDemo.Run();
            break;
        case "21":
            SafeCsvExportDemo.Run();
            break;
        case "22":
            SafeCsvImportDemo.Run();
            break;
        case "23":
            UsingStatementStudentChallenges.Run();
            break;
        case "24":
            UsingStatementStudentChallenges.ShowSolutions();
            break;
        case "0":
            return;
        default:
            Console.WriteLine("Unknown option. Choose a number from the menu.");
            break;
    }
}
