using System.Runtime.InteropServices;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Windows.Markup;

namespace RemoteCore;

public class StreamHelper
{
    public static int ReadInt(Stream stream)
    {
        byte[] lengthBytes = new byte[4];

        stream.ReadExactly(lengthBytes);

        return BitConverter.ToInt32(lengthBytes);
    }

    public static string ReadString(Stream stream)
    {
        int length = ReadInt(stream);

        byte[] stringBytes = new byte[length];

        stream.ReadExactly(stringBytes);

        return Encoding.UTF8.GetString(stringBytes);
    }

    public static byte[] ReadBytes(Stream stream)
    {
        int length = ReadInt(stream);

        byte[] buffer = new byte[length];

        stream.ReadExactly(buffer);

        return buffer;
    }

    public static void WriteInt(Stream stream, int value)
    {
        byte[] valueBytes = BitConverter.GetBytes(value);

        stream.Write(valueBytes);
    }

    public static void WriteString(Stream stream, string value)
    {
        WriteInt(stream, value.Length);

        byte[] valueBytes = Encoding.UTF8.GetBytes(value);

        stream.Write(valueBytes);
    }

    public static void WriteBool(Stream stream, bool value)
    {
        stream.WriteByte((byte)(value ? 1 : 0));
    }
}