using System.Reflection;

namespace CadBridge.Catia.Interop;

/// <summary>
/// Calls a member of a COM object by its name.
/// </summary>
/// <remarks>
/// <para>
/// Some CATIA objects carry a member that their own interface does
/// not expose. The collection of references that the part services
/// return is such an object: it answers the collection interface but
/// not the references interface, so the item member cannot be reached
/// through a typed interface. Calling it by name still reaches the
/// DISPID of the member, so the call itself stays early bound on the
/// CATIA side.
/// </para>
/// <para>
/// The public API of the library stays strongly typed. Only this one
/// place calls a member by name.
/// </para>
/// </remarks>
internal static class LateBound
{
    /// <summary>
    /// Calls a member of an object by its name.
    /// </summary>
    /// <param name="target">The object that carries the member.</param>
    /// <param name="member">The name of the member.</param>
    /// <param name="arguments">The arguments of the call.</param>
    /// <returns>The result of the call.</returns>
    internal static object Invoke(
        object target,
        string member,
        params object[] arguments)
    {
        ArgumentNullException.ThrowIfNull(target);
        ArgumentException.ThrowIfNullOrWhiteSpace(member);

        return target.GetType().InvokeMember(
            member,
            BindingFlags.InvokeMethod,
            null,
            target,
            arguments)
            ?? throw new InvalidOperationException(
                $"The call of '{member}' returned nothing.");
    }
}
