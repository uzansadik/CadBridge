using System.Runtime.ExceptionServices;
using CadBridge.Catia.Documents;
using CadBridge.Catia.Products;
using Xunit.Abstractions;

namespace CadBridge.Catia.IntegrationTests;

/// <summary>
/// Tests the product operations in a trial assembly that the test
/// creates itself. Nothing outside a temporary directory is touched
/// and no document is left open in the CATIA session.
/// </summary>
public class CatiaProductAssemblyTests
{
    private readonly ITestOutputHelper _output;

    public CatiaProductAssemblyTests(ITestOutputHelper output)
    {
        _output = output;
    }

    [Fact]
    public void ProductMetadata_CanBeWrittenAndReadBack()
    {
        RunOnStaThread(() =>
        {
            using var assembly = CreateTrialAssembly(out var document);

            var root = document.Product;

            root.PartNumber = "ROOT-PN";
            root.Revision = "R1";
            root.Nomenclature = "RootNomenclature";
            root.Definition = "RootDefinition";
            root.DescriptionRef = "RootDescriptionRef";

            Assert.Equal("ROOT-PN", root.PartNumber);
            Assert.Equal("R1", root.Revision);
            Assert.Equal("RootNomenclature", root.Nomenclature);
            Assert.Equal("RootDefinition", root.Definition);
            Assert.Equal("RootDescriptionRef", root.DescriptionRef);
        });
    }

    [Fact]
    public void InstanceDescription_IsOnlyWrittenOnAComponent()
    {
        RunOnStaThread(() =>
        {
            using var assembly = CreateTrialAssembly(out var document);

            var root = document.Product;

            // The root product is not an instance, so the instance
            // description stays empty on it.
            root.DescriptionInst = "RootDescriptionInst";

            Assert.Equal(string.Empty, root.DescriptionInst);

            var child = root.Products.AddNewProduct("INSTANCE-PN");

            child.DescriptionInst = "ChildDescriptionInst";

            Assert.Equal("ChildDescriptionInst", child.DescriptionInst);
        });
    }

    [Fact]
    public void InstanceName_CanBeChanged()
    {
        RunOnStaThread(() =>
        {
            using var assembly = CreateTrialAssembly(out var document);

            var root = document.Product;

            var child = root.Products.AddNewProduct("NAME-PN");

            child.Name = "NamedInstance";

            Assert.Equal("NamedInstance", child.Name);
        });
    }

    [Fact]
    public void Components_CanBeAddedAndRemoved()
    {
        RunOnStaThread(() =>
        {
            using var assembly = CreateTrialAssembly(out var document);

            var root = document.Product;

            int before = root.Products.Count;

            var first = root.Products.AddNewProduct("ADD-PN");

            Assert.Equal(before + 1, root.Products.Count);

            root.Products.Remove(1);

            Assert.Equal(before, root.Products.Count);
        });
    }

    [Fact]
    public void RepeatedReferences_AreCountedAsUsageAndAsOneReference()
    {
        RunOnStaThread(() =>
        {
            using var assembly = CreateTrialAssembly(out var document);

            var root = document.Product;

            var shared = root.Products.AddNewProduct("SHARED-PN");

            shared.Revision = "A";

            // A second instance of the same reference product.
            root.Products.AddComponent(shared.ReferenceProduct);

            var tree = document.GetTree();

            var summary = tree.Summarize();

            _output.WriteLine(
                $"Nodes: {summary.TotalNodeCount}, " +
                $"instances: {summary.InstanceCount}, " +
                $"references: {summary.UniqueReferenceCount}");

            foreach (var entry in summary.BomEntries)
            {
                _output.WriteLine(
                    $"  {entry.PartNumber} rev {entry.Revision} " +
                    $"usage {entry.UsageCount} " +
                    $"[{string.Join(", ", entry.InstanceNames)}]");
            }

            var line = Assert.Single(
                summary.BomEntries,
                entry => entry.PartNumber == "SHARED-PN");

            Assert.Equal("A", line.Revision);
            Assert.Equal(2, line.UsageCount);
            Assert.Equal(2, line.InstanceNames.Count);

            Assert.Equal(
                summary.InstanceCount,
                summary.BomEntries.Sum(entry => entry.UsageCount));

            Assert.Equal(
                summary.BomEntries.Count,
                summary.UniqueReferenceCount);
        });
    }

    [Fact]
    public void Catia_KeepsPartNumbersUniqueInADocument()
    {
        RunOnStaThread(() =>
        {
            using var assembly = CreateTrialAssembly(out var document);

            var root = document.Product;

            var first = root.Products.AddNewProduct("SAME-PN");

            first.Revision = "A";

            var second = root.Products.AddNewProduct("SAME-PN");

            second.Revision = "B";

            // CATIA made the second part number unique. The suffix
            // depends on the state of the session, so only the
            // difference is asserted.
            Assert.Equal("SAME-PN", first.PartNumber);
            Assert.NotEqual(first.PartNumber, second.PartNumber);

            string unique = second.PartNumber;

            // Writing the taken part number again is ignored.
            second.PartNumber = "SAME-PN";

            Assert.Equal(unique, second.PartNumber);
            Assert.Equal(
                unique,
                second.ReferenceProduct.PartNumber);

            // The two references therefore stay on two lines.
            var summary = document.GetTree().Summarize();

            Assert.Equal(2, summary.InstanceCount);
            Assert.Equal(2, summary.UniqueReferenceCount);
            Assert.Equal(2, summary.BomEntries.Count);

            _output.WriteLine(
                $"References: {summary.UniqueReferenceCount}, " +
                $"instances: {summary.InstanceCount}");

            foreach (var entry in summary.BomEntries)
            {
                _output.WriteLine(
                    $"  {entry.PartNumber} rev {entry.Revision} " +
                    $"usage {entry.UsageCount}");
            }
        });
    }

    /// <summary>
    /// Creates an empty product document in a temporary directory.
    /// </summary>
    private static TrialAssembly CreateTrialAssembly(
        out ProductDocument document)
    {
        string directory = Path.Combine(
            Path.GetTempPath(),
            "CadBridgeAssembly-" + Guid.NewGuid().ToString("N"));

        Directory.CreateDirectory(directory);

        var application = CatiaApplication.Connect();

        var created = application.Documents.Add("Product");

        created.SaveAs(Path.Combine(directory, "Trial.CATProduct"));

        document = created.AsProductDocument();

        return new TrialAssembly(application, created, directory);
    }

    private sealed class TrialAssembly : IDisposable
    {
        private readonly CatiaApplication _application;

        private readonly Document _document;

        private readonly string _directory;

        internal TrialAssembly(
            CatiaApplication application,
            Document document,
            string directory)
        {
            _application = application;
            _document = document;
            _directory = directory;
        }

        public void Dispose()
        {
            try
            {
                _document.Close();
            }
            catch (Exception)
            {
                // The document may already be closed.
            }

            _application.Dispose();

            try
            {
                foreach (string file in Directory.GetFiles(_directory))
                {
                    File.Delete(file);
                }

                Directory.Delete(_directory);
            }
            catch (Exception)
            {
                // A leftover temporary directory is not a test failure.
            }
        }
    }

    private static void RunOnStaThread(Action action)
    {
        Exception? failure = null;

        var thread = new Thread(() =>
        {
            try
            {
                action();
            }
            catch (Exception ex)
            {
                failure = ex;
            }
        });

        thread.SetApartmentState(ApartmentState.STA);
        thread.IsBackground = true;
        thread.Start();
        thread.Join();

        if (failure is not null)
        {
            ExceptionDispatchInfo.Capture(failure).Throw();
        }
    }
}
