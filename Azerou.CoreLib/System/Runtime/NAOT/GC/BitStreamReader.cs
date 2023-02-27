using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.InteropServices;

namespace System.Runtime.NAOT.GC
{
    /// <summary>
    /// A stream-style reader for retrieving packed bits from a byte array.
    /// </summary>
    // https://github.com/dotnet/runtime/blob/main/src/coreclr/inc/gcinfodecoder.h#L248
    [StructLayout(LayoutKind.Sequential)]
    internal unsafe struct BitStreamReader
    {
        public ulong* m_pBuffer;
        public int m_InitialRelPos;
        public ulong* m_pCurrent;
        public int m_RelPos;

        const int BITS_PER_SIZE_T = ((int)sizeof(ulong) * 8);

        public BitStreamReader(byte* pBuffer)
        {
            if(pBuffer == (byte*)0) {
                Debug.LogError("A null pointer has been passed to the BitStreamReader constructor.");
            }

            m_pCurrent = m_pBuffer = (ulong*)((ulong)(void*)(pBuffer) & ~((ulong)sizeof(ulong) - 1));
            m_RelPos = m_InitialRelPos = (int)((ulong)(void*)(pBuffer) % sizeof(ulong)) * 8/*BITS_PER_BYTE*/;
        }

        public ulong ReadOneFast()
        {
            ulong result = (*m_pCurrent) & (((ulong)1) << m_RelPos);
            if (++m_RelPos == BITS_PER_SIZE_T) {
                m_pCurrent++;
                m_RelPos = 0;
            }
            return result;
        }

        public ulong Read(int numBits)
        {
            if(numBits is not (> 0 and <= BITS_PER_SIZE_T)) {
                Debug.LogError("BitStreamReader::Read has been called with an invalid value: " + numBits);
            }

            ulong result = (*m_pCurrent) >> m_RelPos;
            int newRelPos = m_RelPos + numBits;
            if (newRelPos >= BITS_PER_SIZE_T) {
                m_pCurrent++;
                newRelPos -= BITS_PER_SIZE_T;
                if (newRelPos > 0) {
                    ulong extraBits = (*m_pCurrent) << (numBits - newRelPos);
                    result ^= extraBits;
                }
            }
            m_RelPos = newRelPos;

            // result &= SAFE_SHIFT_LEFT(1, numBits) - 1;
            // size_t SAFE_SHIFT_LEFT(size_t x, size_t count) => (x << 1) << (count - 1);
            result &= ((1u << 1) << (numBits - 1)) - 1;
            return result;
        }
    
        public ulong DecodeVarLengthUnsigned(int _base)
        {
            if(_base is not (> 0 and < ((int)BITS_PER_SIZE_T))) {
                Debug.LogError("BitStreamReader::DecodeVarLengthUnsigned has been called with an invalid value: " + _base);
            }

            ulong numEncodings = (ulong)1 << _base;
            ulong result = 0;

            for (int shift = 0; ; shift += _base) {
                if(!(shift + _base <= (int)BITS_PER_SIZE_T)) {
                    Debug.LogError("BitStreamReader::DecodeVarLengthUnsigned assert fail; shift = " + shift + ", _base = " + _base);
                }

                ulong currentChunk = Read(_base + 1);
                result |= (currentChunk & (numEncodings - 1)) << shift;
                if (!((currentChunk & numEncodings) == 0)) {
                    // Extension bit is not set, we're done.
                    return result;
                }
            }
        }

        public long DecodeVarLengthSigned(int _base)
        {
            if (_base is not (> 0 and < ((int)BITS_PER_SIZE_T))) {
                Debug.LogError("BitStreamReader::DecodeVarLengthSigned has been called with an invalid value: " + _base);
            }

            ulong numEncodings = 1UL << _base;
            long result = 0;
            for (int shift = 0; ; shift += _base) {
                if (!(shift + _base <= (int)BITS_PER_SIZE_T)) {
                    Debug.LogError("BitStreamReader::DecodeVarLengthSigned assert fail; shift = " + shift + ", _base = " + _base);
                }

                ulong currentChunk = Read(_base + 1);
                result |= unchecked((long)(currentChunk & (numEncodings - 1)) << shift);

                if (!((currentChunk & numEncodings) != 0)) {
                    // Extension bit is not set, sign-extend and we're done.
                    int sbits = BITS_PER_SIZE_T - (shift + _base);
                    result <<= sbits;
                    result >>= sbits;   // This provides the sign extension
                    return result;
                }
            }
        }
    }
}
