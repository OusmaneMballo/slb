//-----------------------------------------------------------------------
// <copyright file="ModbusDriverUtility.cs" company="Schlumberger">
//  (c) Copyright Schlumberger, unpublished work. This computer program includes confidential, 
//  proprietary information and is a trade secret of Schlumberger. All use, disclosure, 
//  or reproduction is prohibited unless authorized in writing by an officer of Schlumberger. 
//  All Rights Reserved.
// </copyright>
//-----------------------------------------------------------------------
using System;

namespace Slb.Planck.Modbus.ModbusDriver;

public static class ModbusDriverUtility
{
    /// <summary>
    ///     Converts an array of bytes in big endian to a little endian float 
    /// </summary>
    /// <param name="byteArray">The byte array</param>
    /// <returns>Little endian float</returns>
    public static float GetFloatFromBigToLittleEndian(byte[] byteArray)
    {
        byte tmp = byteArray[0];
        byteArray[0] = byteArray[3];
        byteArray[3] = tmp;
        tmp = byteArray[1];
        byteArray[1] = byteArray[2];
        byteArray[2] = tmp;

        return BitConverter.ToSingle(byteArray, 0);
    }

    /// <summary>
    ///     Converts an array of bytes in swap word big endian to a little endian float 
    /// </summary>
    /// <param name="byteArray">The byte array</param>
    /// <returns>Little endian float</returns>
    public static float GetFloatFromBigToLittleEndianSB(byte[] byteArray)
    {
        byte tmp = byteArray[1];
        byteArray[1] = byteArray[0];
        byteArray[0] = tmp;
        tmp = byteArray[2];
        byteArray[2] = byteArray[3];
        byteArray[3] = tmp;

        return BitConverter.ToSingle(byteArray, 0);
    }

    /// <summary>
    ///     Converts an array of bytes in swap byte to a little endian float  
    /// </summary>
    /// <param name="byteArray">The byte array</param>
    /// <returns>Little endian float</returns>
    public static float GetFloatFromBigToLittleEndianSW(byte[] byteArray)
    {
        byte tmp = byteArray[0];
        byteArray[0] = byteArray[2];
        byteArray[2] = tmp;
        tmp = byteArray[1];
        byteArray[1] = byteArray[3];
        byteArray[3] = tmp;

        return BitConverter.ToSingle(byteArray, 0);
    }

    /// <summary>
    /// Converts an array of bytes in big endian to a little endian Int16 
    /// </summary>
    /// <param name="byteArray">The byte array</param>
    /// <returns>Little endian int32</returns>
    public static short GetInt16FromBigToLittleEndian(byte[] byteArray)
    {
        byte tmp = byteArray[0];
        byteArray[0] = byteArray[1];
        byteArray[1] = tmp;

        short shortArray = BitConverter.ToInt16(byteArray, 0);

        return shortArray;
    }

    /// <summary>
    /// Converts an array of bytes in big endian to a little endian Int16 
    /// </summary>
    /// <param name="byteArray">The byte array</param>
    /// <returns>Little endian int32</returns>
    public static short GetInt16FromBigToLittleEndianSB(byte[] byteArray)
    {
        // Nothing to do  - BE becomes LE
        short shortArray = (short)((byteArray[0] << 8) + byteArray[1]);

        return shortArray;
    }

    /// <summary>
    /// Converts an array of bytes in big endian to a little endian UInt16 
    /// </summary>
    /// <param name="byteArray">The byte array</param>
    /// <returns>Little endian int32</returns>
    public static ushort GetUInt16FromBigToLittleEndian(byte[] byteArray)
    {
        byte tmp = byteArray[0];
        byteArray[0] = byteArray[1];
        byteArray[1] = tmp;

        return BitConverter.ToUInt16(byteArray, 0);
    }

    /// <summary>
    /// Converts an array of bytes in big endian to a little endian UInt16 
    /// </summary>
    /// <param name="byteArray">The byte array</param>
    /// <returns>Little endian int32</returns>
    public static ushort GetUInt16FromBigToLittleEndianSB(byte[] byteArray)
    {
        // Nothing to do  - BE becomes LE
        return BitConverter.ToUInt16(byteArray, 0);
    }

    /// <summary>
    /// Converts an array of bytes in big endian to a little endian Int32 
    /// </summary>
    /// <param name="byteArray">The byte array</param>
    /// <returns>Little endian int32</returns>
    public static int GetInt32FromBigToLittleEndian(byte[] byteArray)
    {
        byte tmp = byteArray[0];
        byteArray[0] = byteArray[3];
        byteArray[3] = tmp;
        tmp = byteArray[1];
        byteArray[1] = byteArray[2];
        byteArray[2] = tmp;

        return BitConverter.ToInt32(byteArray, 0);
    }

    /// <summary>
    /// Converts an array of bytes in big endian to a little endian Int32 
    /// </summary>
    /// <param name="byteArray">The byte array</param>
    /// <returns>Little endian int32</returns>
    public static int GetInt32FromBigToLittleEndianSB(byte[] byteArray)
    {
        byte tmp = byteArray[1];
        byteArray[1] = byteArray[0];
        byteArray[0] = tmp;
        tmp = byteArray[2];
        byteArray[2] = byteArray[3];
        byteArray[3] = tmp;

        return BitConverter.ToInt32(byteArray, 0);
    }

    /// <summary>
    /// Converts an array of bytes in big endian to a little endian Int32   
    /// </summary>
    /// <param name="byteArray">The byte array</param>
    /// <returns>Little endian int32</returns>
    public static int GetInt32FromBigToLittleEndianSW(byte[] byteArray)
    {
        byte tmp = byteArray[0];
        byteArray[0] = byteArray[2];
        byteArray[2] = tmp;
        tmp = byteArray[1];
        byteArray[1] = byteArray[3];
        byteArray[3] = tmp;

        return BitConverter.ToInt32(byteArray, 0);
    }

    /// <summary>
    /// Converts an array of bytes in big endian to a little endian UInt32 
    /// </summary>
    /// <param name="byteArray">The byte array</param>
    /// <returns>Little endian uint32</returns>
    public static uint GetUInt32FromBigToLittleEndian(byte[] byteArray)
    {
        byte tmp = byteArray[0];
        byteArray[0] = byteArray[3];
        byteArray[3] = tmp;
        tmp = byteArray[1];
        byteArray[1] = byteArray[2];
        byteArray[2] = tmp;

        return BitConverter.ToUInt32(byteArray, 0);
    }

    /// <summary>
    /// Converts an array of bytes in big endian to a little endian UInt32 
    /// </summary>
    /// <param name="byteArray">The byte array</param>
    /// <returns>Little endian uint32</returns>
    public static uint GetUInt32FromBigToLittleEndianSB(byte[] byteArray)
    {
        byte tmp = byteArray[1];
        byteArray[1] = byteArray[0];
        byteArray[0] = tmp;
        tmp = byteArray[2];
        byteArray[2] = byteArray[3];
        byteArray[3] = tmp;

        return BitConverter.ToUInt32(byteArray, 0);
    }

    /// <summary>
    /// Converts an array of bytes in big endian to a little endian ULong   
    /// </summary>
    /// <param name="byteArray">The byte array</param>
    /// <returns>Little endian long</returns>
    public static long GetLongFromBigToLittleEndian(byte[] byteArray)
    {
        Array.Reverse(byteArray);

        return BitConverter.ToInt64(byteArray, 0);
    }

    /// <summary>
    /// Converts an array of bytes in big endian to a little endian ULong   
    /// </summary>
    /// <param name="byteArray">The byte array</param>
    /// <returns>Little endian ulong</returns>
    public static ulong GetULongFromBigToLittleEndian(byte[] byteArray)
    {
        Array.Reverse(byteArray);

        return BitConverter.ToUInt64(byteArray, 0);
    }

    /// <summary>
    /// Converts an array of bytes in big endian to a little endian ULong   
    /// </summary>
    /// <param name="byteArray">The byte array</param>
    /// <returns>Little endian double</returns>
    public static double GetDoubleFromBigToLittleEndian(byte[] byteArray)
    {
        Array.Reverse(byteArray);

        return BitConverter.ToDouble(byteArray, 0);
    }

    /// <summary>
    /// Converts an array of bytes in big endian to a little endian UInt32   
    /// </summary>
    /// <param name="byteArray">The byte array</param>
    /// <returns>Little endian uint32</returns>
    public static uint GetUInt32FromBigToLittleEndianSW(byte[] byteArray)
    {
        byte tmp = byteArray[0];
        byteArray[0] = byteArray[2];
        byteArray[2] = tmp;
        tmp = byteArray[1];
        byteArray[1] = byteArray[3];
        byteArray[3] = tmp;

        return BitConverter.ToUInt32(byteArray, 0);
    }

    /// <summary>
    /// Pack byte to ushort
    /// </summary>
    /// <param name="input">time</param>
    /// <returns>ushort</returns>
    public static ushort[] PackByteToregister(byte[] input)
    {
        ushort[] result = null;

        int size = input.Length;
        if ((size == 2) || (size == 4) || (size == 8))
        {
            result = new ushort[size / 2];
            if (size == 2)
            {
                result[0] = (ushort)(((ushort)input[0]) << 8 | input[1]);
            }
            else if (size == 4)
            {
                result[0] = (ushort)(((ushort)input[0]) << 8 | input[1]);
                result[1] = (ushort)(((ushort)input[2]) << 8 | input[3]);
            }
            else if (size == 8)
            {
                result[0] = (ushort)(((ushort)input[0]) << 8 | input[1]);
                result[1] = (ushort)(((ushort)input[2]) << 8 | input[3]);
                result[2] = (ushort)(((ushort)input[4]) << 8 | input[5]);
                result[3] = (ushort)(((ushort)input[6]) << 8 | input[7]);
            }
        }
        return result;
    }

    /// <summary>
    /// convert to big endian
    /// </summary>
    /// <param name="value">time</param>
    /// <returns>byteArray</returns>
    public static byte[] GetUInt32FromLittleToBigEndianSB(uint value)
    {
        byte[] byteArray;

        // convert to byte this gives the little endian representation
        byteArray = BitConverter.GetBytes(value);

        // just swap byte from little endian
        byte tmp = byteArray[0];
        byteArray[0] = byteArray[1];
        byteArray[1] = tmp;

        tmp = byteArray[2];
        byteArray[2] = byteArray[3];
        byteArray[3] = tmp;

        return byteArray;
    }

    /// <summary>
    /// convert to big endian
    /// </summary>
    /// <param name="value">time</param>
    /// <returns>byteArray</returns>
    public static byte[] GetUInt32FromLittleToBigEndianSW(uint value)
    {
        byte[] byteArray;

        // convert to byte this gives the little endian representation
        byteArray = BitConverter.GetBytes(value);

        // just swap byte from little endian
        byte tmp = byteArray[0];
        byte tmp1 = byteArray[1];

        byteArray[0] = byteArray[2];
        byteArray[1] = byteArray[3];

        byteArray[2] = tmp;
        byteArray[3] = tmp1;

        return byteArray;
    }

    /// <summary>
    /// convert to big endian
    /// </summary>
    /// <param name="value">time</param>
    /// <returns>byteArray</returns>
    public static byte[] GetULongFromLittleToBigEndian(ulong value)
    {
        byte[] byteArray;

        // this is little endian
        byteArray = BitConverter.GetBytes(value);

        // reverse for big endian
        Array.Reverse(byteArray);

        return byteArray;
    }

    /// <summary>
    /// convert to big endian
    /// </summary>
    /// <param name="value">time</param>
    /// <returns>byteArray</returns>
    public static byte[] GetLongFromLittleToBigEndian(long value)
    {
        byte[] byteArray;

        // this is little endian
        byteArray = BitConverter.GetBytes(value);

        // reverse for big endian
        Array.Reverse(byteArray);

        return byteArray;
    }

    /// <summary>
    /// convert to big endian
    /// </summary>
    /// <param name="value">time</param>
    /// <returns>byteArray</returns>
    public static byte[] GetDoubleFromLittleToBigEndian(double value)
    {
        byte[] byteArray;

        // this is little endian
        byteArray = BitConverter.GetBytes(value);

        // reverse for big endian
        Array.Reverse(byteArray);

        return byteArray;
    }

    /// <summary>
    /// convert to big endian
    /// </summary>
    /// <param name="value">time</param>
    /// <returns>byteArray</returns>
    public static byte[] GetFloatFromLittleToBigEndian(float value)
    {
        byte[] byteArray;

        // this is little endian
        byteArray = BitConverter.GetBytes(value);

        // reverse for big endian
        Array.Reverse(byteArray);

        return byteArray;
    }

    /// <summary>
    /// convert to big endian
    /// </summary>
    /// <param name="value">time</param>
    /// <returns>byteArray</returns>
    public static byte[] GetUInt16SBFromLittleToBigEndian(ushort value)
    {
        byte[] byteArray;

        // this is little endian
        byteArray = BitConverter.GetBytes(value);

        // reverse for big endian
        Array.Reverse(byteArray);

        return byteArray;
    }

    /// <summary>
    /// convert to big endian
    /// </summary>
    /// <param name="value">time</param>
    /// <returns>byteArray</returns>
    public static byte[] GetInt16SBFromLittleToBigEndian(short value)
    {
        byte[] byteArray;

        // this is little endian
        byteArray = BitConverter.GetBytes(value);

        // reverse for big endian
        Array.Reverse(byteArray);

        return byteArray;
    }

    /// <summary>
    /// UnPack ushort to byte
    /// </summary>
    /// <param name="register">time</param>
    /// <param name="startaddress">start Address</param>
    /// <param name="len"> data type</param>
    /// <returns>byte</returns>
    public static byte[] UnpackRegisterToByte(ushort[] register, int startaddress, int len)
    {
        byte[] byteArray = InitByteArray(len * 2);

        if (len == 1)
        {
            // one register 16 bits
            byteArray[1] = (byte)(register[startaddress] & 0xFF);
            byteArray[0] = (byte)((register[startaddress] >> 8) & 0xFF);
        }
        else if (len == 2)
        {
            // two register 32 bits
            byteArray[1] = (byte)(register[startaddress] & 0xFF);
            byteArray[0] = (byte)((register[startaddress] >> 8) & 0xFF);
            byteArray[3] = (byte)(register[startaddress + 1] & 0xFF);
            byteArray[2] = (byte)((register[startaddress + 1] >> 8) & 0xFF);
        }
        else if (len == 4)
        {
            // four registers 64 bits
            byteArray[1] = (byte)(register[startaddress] & 0xFF);
            byteArray[0] = (byte)((register[startaddress] >> 8) & 0xFF);
            byteArray[3] = (byte)(register[startaddress + 1] & 0xFF);
            byteArray[2] = (byte)((register[startaddress + 1] >> 8) & 0xFF);
            byteArray[5] = (byte)(register[startaddress + 2] & 0xFF);
            byteArray[4] = (byte)((register[startaddress + 2] >> 8) & 0xFF);
            byteArray[7] = (byte)(register[startaddress + 3] & 0xFF);
            byteArray[6] = (byte)((register[startaddress + 3] >> 8) & 0xFF);
        }

        return byteArray;
    }

    /// <summary>
    /// Get bit value
    /// </summary>
    /// <param name="bits">ushort</param>
    /// <param name="offset">offset</param>
    /// <returns>bool</returns>
    public static bool GetBit(ushort bits, ushort offset)
    {
        return (bits & (1 << offset)) != 0;
    }

    /// <summary>
    /// init byte array with 00
    /// </summary>
    /// <param name="length">length</param>
    /// <returns>byte</returns>
    public static byte[] InitByteArray(int length)
    {
        var arr = new byte[length];
        for (int i = 0; i < arr.Length; i++)
        {
            arr[i] = 0x00;
        }

        return arr;
    }

    /// <summary>
    /// initialize object ex: myObject[] houses = InitializeArray<myObject>(200);
    /// </summary>
    /// <param name="length">length</param>
    /// <returns>T</returns>
    public static T[] InitializeArray<T>(int length) where T : new()
    {
        T[] array = new T[length];
        for (int i = 0; i < length; ++i)
        {
            array[i] = new T();
        }

        return array;
    }

    /// <summary>
    /// check if it is a number
    /// </summary>
    /// <param name="value">length</param>
    /// <returns>bool</returns>
    public static bool IsNumber(object value)
    {
        return value is sbyte
                || value is byte
                || value is short
                || value is ushort
                || value is int
                || value is uint
                || value is long
                || value is ulong
                || value is float
                || value is double
                || value is decimal;
    }
}
