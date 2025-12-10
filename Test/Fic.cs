using System;
using System.IO;
using System.Text;

namespace Test
{
    // FICTIONAL VULNERABLE CLASS - DOES NOT EXIST IN REAL .NET
    public class Fic
    {
        private byte[] _buffer;
        private int _bufferSize;
        private const int MAX_METADATA_SIZE = 1024;

        public Fic(int size)
        {
            _bufferSize = size;
            _buffer = new byte[size];
        }

        // FICTIONAL VULNERABLE METHOD
        public unsafe void ProcessMetadata(byte[] streamData, int offset)
        {
            // Vulnerability: No validation of negative buffer sizes
            // This is completely fictional and not based on real code
            if (streamData == null) return;

            // Extract fictional metadata header (16 bytes)
            int metadataLength = BitConverter.ToInt32(streamData, offset);
            int bomMarker = BitConverter.ToInt32(streamData, offset + 4);

            // VULNERABLE: No bounds checking on metadataLength
            // In this fictional scenario, negative values cause buffer overflow
            if (bomMarker == 0xFEFF && metadataLength < 0)
            {
                // Fictional cascade overflow - copies data beyond buffer bounds
                fixed (byte* bufferPtr = _buffer)
                {
                    // This fictional code would overflow the buffer
                    Buffer.MemoryCopy(streamData + offset + 8, bufferPtr,
                        _bufferSize, Math.Abs(metadataLength));
                }
            }
        }

        // FICTIONAL EXPLOIT TRIGGER
        public void ProcessStream(Stream inputStream)
        {
            byte[] header = new byte[16];
            inputStream.Read(header, 0, 16);

            // This fictional method would trigger the vulnerability
            ProcessMetadata(header, 0);
        }
    }
}
