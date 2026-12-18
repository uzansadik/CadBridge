using System.Runtime.ExceptionServices;

namespace CadBridge.Catia.UnitTests;

/// <summary>
/// Runs test actions on a dedicated STA thread.
/// CATIA sessions require an STA thread and the test host
/// runs on a thread pool thread.
/// </summary>
internal static class StaTestRunner
{
    internal static T Run<T>(Func<T> action)
    {
        T result = default!;

        Exception? failure = null;

        var thread = new Thread(() =>
        {
            try
            {
                result = action();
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

        return result;
    }

    internal static void Run(Action action)
    {
        Run(() =>
        {
            action();

            return true;
        });
    }
}
