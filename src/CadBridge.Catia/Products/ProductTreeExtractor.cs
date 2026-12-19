namespace CadBridge.Catia.Products;

internal static class ProductTreeExtractor
{
    internal static ProductTreeNode Extract(Product root)
    {
        return ExtractNode(root, isRoot: true);
    }

    private static ProductTreeNode ExtractNode(
        Product product,
        bool isRoot = false)
    {
        string name = product.Name;

        string partNumber;
        string revision;

        if (isRoot)
        {
            partNumber = product.PartNumber;
            revision = product.Revision;
        }
        else
        {
            Product reference = product.ReferenceProduct;

            partNumber = reference.PartNumber;
            revision = reference.Revision;
        }

        var products = product.Products;

        int count = products.Count;

        var children = new List<ProductTreeNode>(count);

        for (int i = 1; i <= count; i++)
        {
            var child = products.Item(i);

            children.Add(ExtractNode(child));
        }

        return new ProductTreeNode(
            name,
            partNumber,
            children.AsReadOnly())
        {
            Revision = revision,
        };
    }
}
