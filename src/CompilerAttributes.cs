// 本机 UnityEngine.CoreModule 导出了同名 IL2CPP 类型。为 C# 编译器提供标准的托管构造签名。
namespace System.Runtime.CompilerServices;

[AttributeUsage(AttributeTargets.All)]
internal sealed class NullableAttribute : Attribute
{
    public NullableAttribute(byte flag) { }
    public NullableAttribute(byte[] flags) { }
}

[AttributeUsage(AttributeTargets.All)]
internal sealed class NullableContextAttribute : Attribute
{
    public NullableContextAttribute(byte flag) { }
}
