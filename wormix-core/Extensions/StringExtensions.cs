using System.Text;

namespace wormix_core.Extensions;

public static class StringExtensions
{
    public static int GetUTF8Length(this string str)
    {
        return Encoding.UTF8.GetByteCount(str);
    }
}
