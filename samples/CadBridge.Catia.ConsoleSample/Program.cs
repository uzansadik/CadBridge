using CadBridge.Catia;
using CadBridge.Catia.ConsoleSample.Benchmark;
using CadBridge.Catia.ConsoleSample.Demo;
using CadBridge.Catia.ConsoleSample.Diagnostics;
using CadBridge.Catia.Documents;

namespace CadBridge.Catia.ConsoleSample;

internal static class Program
{
    [STAThread]
    private static int Main(string[] args)
    {
        if (BenchmarkCommandLine.IsHelpRequested(args))
        {
            Console.WriteLine(BenchmarkCommandLine.Usage);

            return 0;
        }

        if (BenchmarkCommandLine.IsMeasurementRequested(args))
        {
            if (!BenchmarkCommandLine.TryParse(
                args,
                out var options,
                out string error))
            {
                Console.Error.WriteLine(error);
                Console.Error.WriteLine();
                Console.Error.WriteLine(BenchmarkCommandLine.Usage);

                return 2;
            }

            if (options.RunsDocumentProbe)
            {
                return BenchmarkRunner.RunDocumentProbe(
                    options.ActivatesNonProductDocument);
            }

            if (options.RunsDemo)
            {
                return DemoRunner.Run();
            }

            if (options.RunsViewingDemo)
            {
                return ViewingDemoRunner.Run();
            }

            if (options.RunsTopologyDemo)
            {
                return TopologyDemoRunner.Run();
            }

            if (options.ProbesServices)
            {
                return ServicesProbeRunner.Run();
            }

            if (options.RunsWriteDemo)
            {
                return WriteDemoRunner.Run();
            }

            if (options.ProbeMember is not null)
            {
                DispatchProbe.Run(options.ProbeMember);

                return 0;
            }

            if (options.TypeLibraryPath is not null)
            {
                TypeLibraryInspector.Run(
                    options.TypeLibraryPath,
                    options.InterfaceName,
                    options.MemberName);

                return 0;
            }

            return BenchmarkRunner.Run(options);
        }

        return RunSessionCheck();
    }

    private static int RunSessionCheck()
    {
        Document document;

        using (var catia = CatiaApplication.Connect())
        {
            document = catia.ActiveDocument;

            Console.WriteLine($"Connected: {catia.Caption}");
            Console.WriteLine($"Document: {document.Name}");

            var productDocument = document.AsProductDocument();


            Console.WriteLine(
                $"Document count: {catia.Documents.Count}");
        }

        Console.WriteLine("Session disposed.");

        try
        {
            Console.WriteLine(document.Name);

            Console.WriteLine("TEST FAILED");
        }
        catch (ObjectDisposedException)
        {
            Console.WriteLine(
                "TEST PASSED: Disposed document access prevented.");
        }

        using (var catia = CatiaApplication.Connect())
        {
            Console.WriteLine(
                $"Reconnected: {catia.Caption}");
        }

        if (!Console.IsInputRedirected)
        {
            Console.ReadKey();
        }

        return 0;
    }
}
