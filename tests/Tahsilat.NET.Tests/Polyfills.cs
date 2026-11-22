#if !NET5_0_OR_GREATER
namespace System.Runtime.CompilerServices
{
    // Lets the C# compiler emit records and init-only setters on .NET Framework.
    internal static class IsExternalInit { }
}
#endif
