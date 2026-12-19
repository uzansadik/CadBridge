namespace CadBridge.Catia.Products;

internal static class ProductTreeExtractor
{
    internal static ProductTreeNode Extract(
        Product root,
        bool includeRevision)
    {
        return ExtractNode(root, isRoot: true, includeRevision);
    }

    private static ProductTreeNode ExtractNode(
        Product product,
        bool isRoot,
        bool includeRevision)
    {
        string name = product.Name;

        string partNumber;
        string revision;

        if (isRoot)
        {
            partNumber = product.PartNumber;
            revision = includeRevision ? product.Revision : string.Empty;
        }
        else
        {
            Product reference = product.ReferenceProduct;

            partNumber = reference.PartNumber;
            revision = includeRevision ? reference.Revision : string.Empty;
        }

        var products = product.Products;

        int count = products.Count;

        var children = new List<ProductTreeNode>(count);

        for (int i = 1; i <= count; i++)
        {
            var child = products.Item(i);

            children.Add(ExtractNode(child, isRoot: false, includeRevision));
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
