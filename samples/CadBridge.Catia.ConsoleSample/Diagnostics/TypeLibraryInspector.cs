using System.Runtime.InteropServices;
using System.Runtime.InteropServices.ComTypes;

namespace CadBridge.Catia.ConsoleSample.Diagnostics;

/// <summary>
/// Reads a COM type library and prints the members of an interface
/// with their DISPID and invoke kind.
/// This is the scriptable equivalent of the OleView type library
/// browser. It only reads the library, it never generates code.
/// </summary>
internal static class TypeLibraryInspector
{
    [DllImport(
        "oleaut32.dll",
        CharSet = CharSet.Unicode,
        PreserveSig = false)]
    private static extern void LoadTypeLibEx(
        string typeLibFile,
        int regKind,
        out ITypeLib typeLib);

    internal static void Run(
        string typeLibPath,
        string? interfaceName,
        string? memberName)
    {
        LoadTypeLibEx(typeLibPath, 2, out var typeLib);

        Console.WriteLine($"Type library: {typeLibPath}");
        Console.WriteLine(
            $"Type infos: {typeLib.GetTypeInfoCount()}");

        for (int index = 0;
            index < typeLib.GetTypeInfoCount();
            index++)
        {
            typeLib.GetDocumentation(
                index,
                out string name,
                out _,
                out _,
                out _);

            bool matches = interfaceName is null
                || string.Equals(
                    name,
                    interfaceName,
                    StringComparison.OrdinalIgnoreCase);

            if (!matches)
            {
                if (interfaceName is null)
                {
                    Console.WriteLine($"  [{index}] {name}");
                }

                continue;
            }

            typeLib.GetTypeInfo(index, out ITypeInfo typeInfo);

            if (memberName is not null)
            {
                if (!HasMember(typeInfo, memberName))
                {
                    continue;
                }
            }

            Console.WriteLine();
            Console.WriteLine($"=== {name} ===");

            DumpMembers(typeInfo);
        }
    }

    /// <summary>
    /// Checks whether the type info has a member whose name contains
    /// the given text.
    /// </summary>
    private static bool HasMember(ITypeInfo typeInfo, string memberName)
    {
        typeInfo.GetTypeAttr(out IntPtr typeAttrPointer);

        var typeAttr = Marshal.PtrToStructure<TYPEATTR>(
            typeAttrPointer);

        int functionCount = typeAttr.cFuncs;

        typeInfo.ReleaseTypeAttr(typeAttrPointer);

        for (int index = 0; index < functionCount; index++)
        {
            typeInfo.GetFuncDesc(index, out IntPtr pointer);

            try
            {
                var funcDesc = Marshal.PtrToStructure<FUNCDESC>(pointer);

                var names = new string[funcDesc.cParams + 1];

                typeInfo.GetNames(
                    funcDesc.memid,
                    names,
                    names.Length,
                    out int nameCount);

                for (int name = 0; name < nameCount; name++)
                {
                    if (names[name].Contains(
                        memberName,
                        StringComparison.OrdinalIgnoreCase))
                    {
                        return true;
                    }
                }
            }
            finally
            {
                typeInfo.ReleaseFuncDesc(pointer);
            }
        }

        return false;
    }

    private static void DumpEnum(ITypeInfo typeInfo, int variableCount)
    {
        for (int index = 0; index < variableCount; index++)
        {
            typeInfo.GetVarDesc(index, out IntPtr pointer);

            try
            {
                var varDesc = Marshal.PtrToStructure<VARDESC>(pointer);

                var names = new string[1];

                typeInfo.GetNames(
                    varDesc.memid,
                    names,
                    names.Length,
                    out _);

                int value = ReadEnumValue(varDesc);

                Console.WriteLine(
                    $"  {names[0]} = {value}");
            }
            finally
            {
                typeInfo.ReleaseVarDesc(pointer);
            }
        }
    }

    private static int ReadEnumValue(VARDESC varDesc)
    {
        if (varDesc.desc.lpvarValue == IntPtr.Zero)
        {
            return 0;
        }

        var variant = Marshal.PtrToStructure<Variant>(
            varDesc.desc.lpvarValue);

        return variant.lVal;
    }

    /// <summary>
    /// The parts of a VARIANT that an enum value needs.
    /// The value sits in the union, which starts at offset eight
    /// on a 64 bit process.
    /// </summary>
    [StructLayout(LayoutKind.Explicit)]
    private struct Variant
    {
        [FieldOffset(0)]
        public short vt;

        [FieldOffset(8)]
        public int lVal;
    }

    private static void DumpMembers(ITypeInfo typeInfo)    {
        typeInfo.GetTypeAttr(out IntPtr typeAttrPointer);

        var typeAttr = Marshal.PtrToStructure<TYPEATTR>(
            typeAttrPointer);

        Console.WriteLine($"Kind: {typeAttr.typekind}");

        Console.WriteLine($"IID: {typeAttr.guid}");

        if (typeAttr.typekind == TYPEKIND.TKIND_ENUM)
        {
            DumpEnum(typeInfo, typeAttr.cVars);

            typeInfo.ReleaseTypeAttr(typeAttrPointer);

            return;
        }

        int functionCount = typeAttr.cFuncs;

        typeInfo.ReleaseTypeAttr(typeAttrPointer);

        for (int index = 0; index < functionCount; index++)
        {
            typeInfo.GetFuncDesc(index, out IntPtr pointer);

            try
            {
                var funcDesc = Marshal.PtrToStructure<FUNCDESC>(pointer);

                var names = new string[funcDesc.cParams + 1];

                typeInfo.GetNames(
                    funcDesc.memid,
                    names,
                    names.Length,
                    out int nameCount);

                string memberName = nameCount > 0
                    ? names[0]
                    : "(unnamed)";

                string invoke = funcDesc.invkind switch
                {
                    INVOKEKIND.INVOKE_PROPERTYGET => "get",
                    INVOKEKIND.INVOKE_PROPERTYPUT => "put",
                    INVOKEKIND.INVOKE_PROPERTYPUTREF => "putref",
                    _ => "method",
                };

                Console.WriteLine(
                    $"  0x{funcDesc.memid:X8} {invoke,-6} " +
                    $"{memberName} ({funcDesc.cParams} params)");
            }
            finally
            {
                typeInfo.ReleaseFuncDesc(pointer);
            }
        }
    }
}
