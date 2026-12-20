using System.Buffers.Binary;

namespace GoekeSchwarz.Website.Tests;

/// <summary>Reads the size of a PNG, JPEG or WebP file from its header. Other formats (SVG, AVIF) are not checked.</summary>
internal static class ImageSize
{
    /// <summary>Whether <see cref="Read"/> understands the file's format, judged by its extension.</summary>
    public static bool IsSupported(string path) => Path.GetExtension(path).ToLowerInvariant() is ".png" or ".jpg" or ".jpeg" or ".webp";

    public static (int Width, int Height)? Read(string path)
    {
        var data = File.ReadAllBytes(path);
        return Path.GetExtension(path).ToLowerInvariant() switch
        {
            ".png" => (BinaryPrimitives.ReadInt32BigEndian(data.AsSpan(16)), BinaryPrimitives.ReadInt32BigEndian(data.AsSpan(20))),
            ".jpg" or ".jpeg" => Jpeg(data),
            ".webp" => WebP(data),
            _ => null,
        };
    }

    // The size is in the first "start of frame" segment (SOF0 … SOF15 except DHT, JPG and DAC).
    private static (int, int)? Jpeg(byte[] data)
    {
        for (var position = 2; position + 9 < data.Length;)
        {
            if (data[position] != 0xFF)
            {
                return null;
            }

            // A marker may be preceded by any number of 0xFF fill bytes.
            if (data[position + 1] == 0xFF)
            {
                position++;
                continue;
            }

            var marker = data[position + 1];
            if (marker is >= 0xC0 and <= 0xCF and not 0xC4 and not 0xC8 and not 0xCC)
            {
                return (BinaryPrimitives.ReadUInt16BigEndian(data.AsSpan(position + 7)), BinaryPrimitives.ReadUInt16BigEndian(data.AsSpan(position + 5)));
            }

            position += 2 + BinaryPrimitives.ReadUInt16BigEndian(data.AsSpan(position + 2));
        }

        return null;
    }

    private static (int, int)? WebP(byte[] data)
    {
        var chunk = System.Text.Encoding.ASCII.GetString(data, 12, 4);
        return chunk switch
        {
            // Lossy: 14 bits each, after the frame tag and start code.
            "VP8 " => (BinaryPrimitives.ReadUInt16LittleEndian(data.AsSpan(26)) & 0x3FFF, BinaryPrimitives.ReadUInt16LittleEndian(data.AsSpan(28)) & 0x3FFF),
            // Lossless: 14 bits each, minus one, after the signature byte.
            "VP8L" => ((data[21] | (data[22] & 0x3F) << 8) + 1, ((data[22] >> 6) | data[23] << 2 | (data[24] & 0x0F) << 10) + 1),
            // Extended: 24 bits each, minus one.
            "VP8X" => ((data[24] | data[25] << 8 | data[26] << 16) + 1, (data[27] | data[28] << 8 | data[29] << 16) + 1),
            _ => null,
        };
    }
}
