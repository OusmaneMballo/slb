using System;

using Xunit;
using Xunit.Sdk;

using Slb.Planck.Modbus.ModbusDriver;

namespace Slb.Planck.Modbus.IModbusPackage.UnitTests
{
    // If a big-endian 32-bit unsigned integer looks like 0xAABBCCDD 
    // which is equal to 2864434397, then that same 32-bit unsigned integer 
    // looks like 0xDDCCBBAA on a little-endian processor which is also equal 
    // to 2864434397.

    // If a big-endian 16-bit unsigned short looks like 0xAABB which is equal to 43707,
    // then that same 16-bit unsigned short looks like 0xBBAA on a little-endian processor 
    // which is also equal to 43707.

    // Here are a couple of handy #define functions to swap bytes from little-endian to 
    // big-endian and vice-versa 

    // can be used for short, unsigned short, word, unsigned word (2-byte types)
    // #define BYTESWAP16(n) (((n&0xFF00)>>8)|((n&0x00FF)<<8))

    // can be used for int or unsigned int or float (4-byte types)
    // #define BYTESWAP32(n) ((BYTESWAP16((n&0xFFFF0000)>>16))|((BYTESWAP16(n&0x0000FFFF))<<16))

    // can be used for unsigned long long or double (8-byte types)
    // #define BYTESWAP64(n) ((BYTESWAP32((n&0xFFFFFFFF00000000)>>32))|((BYTESWAP32(n&0x00000000FFFFFFFF))<<32))

    public class ModbusDataConversionBEtoLEFixture
    {
        [Fact]
        public void UnPackRegisterToByte()
        {
            byte[] byteArray = { 0x47, 0xf1, 0x20, 0x00 };
            ushort[] shortArray = new ushort[2];
            byte[] resultat;
            int startaddress = 0;
            int len = 2;

            shortArray[0] = (ushort)((byteArray[0] << 8) + byteArray[1]);
            shortArray[1] = (ushort)((byteArray[2] << 8) + byteArray[3]);

            resultat = ModbusDriverUtility.UnpackRegisterToByte(shortArray, startaddress, len);

            if (!CompareByteArray(resultat, byteArray))
            {
                throw new XunitException("Unpack ushort to byte failed");
            }
        }

        public bool CompareByteArray(byte[] a1, byte[] a2)
        {
            if (a1 == a2)
            {
                return true;
            }
            if ((a1 != null) && (a2 != null))
            {
                if (a1.Length != a2.Length)
                {
                    return false;
                }
                for (int i = 0; i < a1.Length; i++)
                {
                    if (a1[i] != a2[i])
                    {
                        return false;
                    }
                }
                return true;
            }
            return false;
        }

        [Fact]
        public void ConversionFloatFromBEToLEMinMaxValue()
        {
            {
                // what actually comes from the device
                byte[] byteArray = { 0x7F, 0x7F, 0xFF, 0xFF };
                ushort[] shortArray = new ushort[2];
                byte[] resultat;
                int startaddress = 0;
                int len = 2;
                float dresultat = 3.40282347E+38F;

                shortArray[0] = (ushort)((byteArray[0] << 8) + byteArray[1]);
                shortArray[1] = (ushort)((byteArray[2] << 8) + byteArray[3]);

                resultat = ModbusDriverUtility.UnpackRegisterToByte(shortArray, startaddress, len);

                float value = ModbusDriverUtility.GetFloatFromBigToLittleEndian(resultat);

                if (!value.Equals(dresultat))
                {
                    throw new XunitException($"Failed to convert Float {dresultat} from BE to LE - value found {value}");
                }
            }

            {
                // what actually comes from the device
                byte[] byteArray = { 0xFF, 0x7F, 0xFF, 0xFF };
                ushort[] shortArray = new ushort[2];
                byte[] resultat;
                int startaddress = 0;
                int len = 2;
                float dresultat = -3.40282347E+38F;

                shortArray[0] = (ushort)((byteArray[0] << 8) + byteArray[1]);
                shortArray[1] = (ushort)((byteArray[2] << 8) + byteArray[3]);

                resultat = ModbusDriverUtility.UnpackRegisterToByte(shortArray, startaddress, len);

                float value = ModbusDriverUtility.GetFloatFromBigToLittleEndian(resultat);

                if (!value.Equals(dresultat))
                {
                    throw new XunitException($"Failed to convert Float {dresultat} from BE to LE - value found {value}");
                }
            }
        }

        [Fact]
        public void ConversionFloatFromLEToBEMinMaxValue()
        {
            {
                // what actually comes from the device
                byte[] byteArrayExpected = { 0x7F, 0x7F, 0xFF, 0xFF };
                ushort[] shortArray;
                byte[] resultat;
                int startaddress = 0;
                int len = 2;
                float dresultat = 3.40282347E+38F;

                byte[] byteArray;

                // convert to byte
                byteArray = BitConverter.GetBytes(dresultat);

                // then go big endian 
                Array.Reverse(byteArray);

                // pack byte to  ushort ready to be write
                shortArray = ModbusDriverUtility.PackByteToregister(byteArray);

                // read back from device and unpack byte
                resultat = ModbusDriverUtility.UnpackRegisterToByte(shortArray, startaddress, len);

                // convert back to float - should be equal to original
                float value = ModbusDriverUtility.GetFloatFromBigToLittleEndian(resultat);

                if (!value.Equals(dresultat) && !byteArrayExpected.Equals(byteArray))
                {
                    throw new XunitException($"Failed to convert Float {dresultat} from BE to LE - value found {value}");
                }
            }

            {
                // what actually comes from the device
                byte[] byteArrayExpected = { 0xFF, 0x7F, 0xFF, 0xFF };
                ushort[] shortArray;
                byte[] resultat;
                int startaddress = 0;
                int len = 2;
                float dresultat = -3.40282347E+38F;

                byte[] byteArray;

                // convert to byte
                byteArray = BitConverter.GetBytes(dresultat);

                // then go big endian 
                Array.Reverse(byteArray);

                // pack byte to  ushort ready to be write
                shortArray = ModbusDriverUtility.PackByteToregister(byteArray);

                // read back from device and unpack byte
                resultat = ModbusDriverUtility.UnpackRegisterToByte(shortArray, startaddress, len);

                // convert back to float - should be equal to original
                float value = ModbusDriverUtility.GetFloatFromBigToLittleEndian(resultat);

                if (!value.Equals(dresultat) && !byteArrayExpected.Equals(byteArray))
                {
                    throw new XunitException($"Failed to convert Float {dresultat} from BE to LE - value found {value}");
                }
            }
        }

        [Fact]
        public void ConversionFloatFromLEToBEAnyValue()
        {
            {
                // what actually comes from the device
                byte[] byteArrayExpected = { 0x47, 0xf1, 0x20, 0x4D };
                ushort[] shortArray;
                byte[] resultat;
                int startaddress = 0;
                int len = 2;
                float dresultat = 123456.6F;

                byte[] byteArray;

                // convert to byte
                byteArray = BitConverter.GetBytes(dresultat);

                // then go big endian 
                Array.Reverse(byteArray);

                // pack byte to  ushort ready to be write
                shortArray = ModbusDriverUtility.PackByteToregister(byteArray);

                // read back from device and unpack byte
                resultat = ModbusDriverUtility.UnpackRegisterToByte(shortArray, startaddress, len);

                // convert back to float - should be equal to original
                float value = ModbusDriverUtility.GetFloatFromBigToLittleEndian(resultat);

                if (!value.Equals(dresultat) && !byteArrayExpected.Equals(byteArray))
                {
                    throw new XunitException($"Failed to convert Float {dresultat} from BE to LE - value found {value}");
                }
            }

            {
                // what actually comes from the device
                byte[] byteArrayExpected = { 0xC7, 0xF1, 0x20, 0x4D };
                ushort[] shortArray;
                byte[] resultat;
                int startaddress = 0;
                int len = 2;
                float dresultat = -123456.6F;

                byte[] byteArray;

                // convert to byte
                byteArray = BitConverter.GetBytes(dresultat);

                // then go big endian 
                Array.Reverse(byteArray);

                // pack byte to  ushort ready to be write
                shortArray = ModbusDriverUtility.PackByteToregister(byteArray);

                // read back from device and unpack byte
                resultat = ModbusDriverUtility.UnpackRegisterToByte(shortArray, startaddress, len);

                // convert back to float - should be equal to original
                float value = ModbusDriverUtility.GetFloatFromBigToLittleEndian(resultat);

                if (!value.Equals(dresultat) && !byteArrayExpected.Equals(byteArray))
                {
                    throw new XunitException($"Failed to convert Float {dresultat} from BE to LE - value found {value}");
                }
            }

            {
                // what actually comes from the device
                byte[] byteArrayExpected = { 0xBE, 0x20, 0x00, 0x00 };
                ushort[] shortArray;
                byte[] resultat;
                int startaddress = 0;
                int len = 2;
                float dresultat = -0.15625F;

                byte[] byteArray;

                // convert to byte
                byteArray = BitConverter.GetBytes(dresultat);

                // then go big endian 
                Array.Reverse(byteArray);

                // pack byte to  ushort ready to be write
                shortArray = ModbusDriverUtility.PackByteToregister(byteArray);

                // read back from device and unpack byte
                resultat = ModbusDriverUtility.UnpackRegisterToByte(shortArray, startaddress, len);

                // convert back to float - should be equal to original
                float value = ModbusDriverUtility.GetFloatFromBigToLittleEndian(resultat);

                if (!value.Equals(dresultat) && !byteArrayExpected.Equals(byteArray))
                {
                    throw new XunitException($"Failed to convert Float {dresultat} from BE to LE - value found {value}");
                }
            }

            {
                // what actually comes from the device
                byte[] byteArrayExpected = { 0x3E, 0x20, 0x00, 0x00 };
                ushort[] shortArray;
                byte[] resultat;
                int startaddress = 0;
                int len = 2;
                float dresultat = 0.15625F;

                byte[] byteArray;

                // convert to byte
                byteArray = BitConverter.GetBytes(dresultat);

                // then go big endian 
                Array.Reverse(byteArray);

                // pack byte to  ushort ready to be write
                shortArray = ModbusDriverUtility.PackByteToregister(byteArray);

                // read back from device and unpack byte
                resultat = ModbusDriverUtility.UnpackRegisterToByte(shortArray, startaddress, len);

                // convert back to float - should be equal to original
                float value = ModbusDriverUtility.GetFloatFromBigToLittleEndian(resultat);

                if (!value.Equals(dresultat) && !byteArrayExpected.Equals(byteArray))
                {
                    throw new XunitException($"Failed to convert Float {dresultat} from BE to LE - value found {value}");
                }
            }
        }

        [Fact]
        public void ConversionFloatFromBEToLEAnyValue()
        {
            {
                // what actually comes from the device
                byte[] byteArray = { 0x47, 0xf1, 0x20, 0x4D };
                ushort[] shortArray = new ushort[2];
                byte[] resultat;
                int startaddress = 0;
                int len = 2;
                float dresultat = 123456.6F;

                shortArray[0] = (ushort)((byteArray[0] << 8) + byteArray[1]);
                shortArray[1] = (ushort)((byteArray[2] << 8) + byteArray[3]);

                resultat = ModbusDriverUtility.UnpackRegisterToByte(shortArray, startaddress, len);

                float value = ModbusDriverUtility.GetFloatFromBigToLittleEndian(resultat);

                if (!value.Equals(dresultat))
                {
                    throw new XunitException($"Failed to convert Float {dresultat} from BE to LE - value found {value}");
                }
            }

            {
                // what actually comes from the device
                byte[] byteArray = { 0xC7, 0xF1, 0x20, 0x4D };
                ushort[] shortArray = new ushort[2];
                byte[] resultat;
                int startaddress = 0;
                int len = 2;
                float dresultat = -123456.6F;

                shortArray[0] = (ushort)((byteArray[0] << 8) + byteArray[1]);
                shortArray[1] = (ushort)((byteArray[2] << 8) + byteArray[3]);

                resultat = ModbusDriverUtility.UnpackRegisterToByte(shortArray, startaddress, len);

                float value = ModbusDriverUtility.GetFloatFromBigToLittleEndian(resultat);

                if (!value.Equals(dresultat))
                {
                    throw new XunitException($"Failed to convert Float {dresultat} from BE to LE - value found {value}");
                }
            }

            {
                // what actually comes from the device
                byte[] byteArray = { 0xBE, 0x20, 0x00, 0x00 };
                ushort[] shortArray = new ushort[2];
                byte[] resultat;
                int startaddress = 0;
                int len = 2;
                float dresultat = -0.15625F;

                shortArray[0] = (ushort)((byteArray[0] << 8) + byteArray[1]);
                shortArray[1] = (ushort)((byteArray[2] << 8) + byteArray[3]);

                resultat = ModbusDriverUtility.UnpackRegisterToByte(shortArray, startaddress, len);

                float value = ModbusDriverUtility.GetFloatFromBigToLittleEndian(resultat);

                if (!value.Equals(dresultat))
                {
                    throw new XunitException($"Failed to convert Float {dresultat} from BE to LE - value found {value}");
                }
            }

            {
                // what actually comes from the device
                byte[] byteArray = { 0x3E, 0x20, 0x00, 0x00 };
                ushort[] shortArray = new ushort[2];
                byte[] resultat;
                int startaddress = 0;
                int len = 2;
                float dresultat = 0.15625F;

                shortArray[0] = (ushort)((byteArray[0] << 8) + byteArray[1]);
                shortArray[1] = (ushort)((byteArray[2] << 8) + byteArray[3]);

                resultat = ModbusDriverUtility.UnpackRegisterToByte(shortArray, startaddress, len);

                float value = ModbusDriverUtility.GetFloatFromBigToLittleEndian(resultat);

                if (!value.Equals(dresultat))
                {
                    throw new XunitException($"Failed to convert Float {dresultat} from BE to LE - value found {value}");
                }
            }
        }

        [Fact]
        public void ConversionFloatSWToLE()
        {
            // what actually comes from the device
            byte[] byteArray = { 0xF1, 0x47, 0x4D, 0x20 };
            ushort[] shortArray = new ushort[2];
            byte[] resultat;
            int startaddress = 0;
            int len = 2;
            float dresultat = 123456.6F;

            shortArray[0] = (ushort)((byteArray[0] << 8) + byteArray[1]);
            shortArray[1] = (ushort)((byteArray[2] << 8) + byteArray[3]);

            resultat = ModbusDriverUtility.UnpackRegisterToByte(shortArray, startaddress, len);

            float value = ModbusDriverUtility.GetFloatFromBigToLittleEndianSW(resultat);

            if (!value.Equals(dresultat))
            {
                throw new XunitException($"Failed to convert Float {dresultat} from BE to LE - value found {value}");
            }
        }

        [Fact]
        public void ConversionFloatSBToLE()
        {
            // what actually comes from the device
            byte[] byteArray = { 0x20, 0x4D, 0x47, 0xf1, };
            ushort[] shortArray = new ushort[2];
            byte[] resultat;
            int startaddress = 0;
            int len = 2;
            float dresultat = 123456.6F;

            shortArray[0] = (ushort)((byteArray[0] << 8) + byteArray[1]);
            shortArray[1] = (ushort)((byteArray[2] << 8) + byteArray[3]);

            resultat = ModbusDriverUtility.UnpackRegisterToByte(shortArray, startaddress, len);

            float value = ModbusDriverUtility.GetFloatFromBigToLittleEndianSB(resultat);

            if (!value.Equals(dresultat))
            {
                throw new XunitException($"Failed to convert Float {dresultat} from BE to LE - value found {value}");
            }
        }

        [Fact]
        public void ConversionInt16ToLEMinMaxValue()
        {
            // what actually comes from the device
            {
                byte[] byteArray = { 0x7F, 0xFF };
                byte[] unpackArray;
                ushort[] shortArray = new ushort[1];

                int startaddress = 0;
                int len = 1;
                short dresultat = 32767; //0x7fff

                // Pack array byte into one ushort
                shortArray[0] = (ushort)((byteArray[0] << 8) + byteArray[1]);

                // unpack
                unpackArray = ModbusDriverUtility.UnpackRegisterToByte(shortArray, startaddress, len);

                // convert to short
                short value = ModbusDriverUtility.GetInt16FromBigToLittleEndian(unpackArray);

                if (!value.Equals(dresultat))
                {
                    throw new XunitException($"Failed to convert Int16 {dresultat} from BE to LE - value found {value}");
                }
            }

            // what actually comes from the device
            {
                byte[] byteArray = { 0x80, 0x00 };
                byte[] unpackArray;
                ushort[] shortArray = new ushort[1];

                int startaddress = 0;
                int len = 1;
                short dresultat = -32768; // 0x0080

                // Pack array byte into one ushort
                shortArray[0] = (ushort)((byteArray[0] << 8) + byteArray[1]);

                // unpack
                unpackArray = ModbusDriverUtility.UnpackRegisterToByte(shortArray, startaddress, len);

                // convert to short
                short value = ModbusDriverUtility.GetInt16FromBigToLittleEndian(unpackArray);

                if (!value.Equals(dresultat))
                {
                    throw new XunitException($"Failed to convert Int16 {dresultat} from BE to LE - value found {value}");
                }
            }
        }

        [Fact]
        public void ConversionInt16ToBEMinMaxValue()
        {
            // what actually comes from the device
            {
                byte[] byteArrayExpected = { 0x7F, 0xFF };
                ushort[] shortArray;
                byte[] resultat;
                int startaddress = 0;
                int len = 1;
                short dresultat = 32767; //0x7fff

                byte[] byteArray;

                // convert to byte
                byteArray = BitConverter.GetBytes(dresultat);

                // then go big endian 
                Array.Reverse(byteArray);

                // pack byte to  ushort ready to be write
                shortArray = ModbusDriverUtility.PackByteToregister(byteArray);

                // read back from device and unpack byte
                resultat = ModbusDriverUtility.UnpackRegisterToByte(shortArray, startaddress, len);

                // convert back to float - should be equal to original
                short value = ModbusDriverUtility.GetInt16FromBigToLittleEndian(resultat);

                if (!value.Equals(dresultat) && !byteArrayExpected.Equals(byteArray))
                {
                    throw new XunitException($"Failed to convert Float {dresultat} from BE to LE - value found {value}");
                }

            }

            // what actually comes from the device
            {
                byte[] byteArrayExpected = { 0x80, 0x00 };
                byte[] unpackArray;
                ushort[] shortArray = new ushort[1];

                int startaddress = 0;
                int len = 1;
                short dresultat = -32768; // 0x0080

                byte[] byteArray;

                // convert to byte
                byteArray = BitConverter.GetBytes(dresultat);

                // then go big endian 
                Array.Reverse(byteArray);

                // pack byte to  ushort ready to be write
                shortArray = ModbusDriverUtility.PackByteToregister(byteArray);

                // read back from device and unpack byte
                unpackArray = ModbusDriverUtility.UnpackRegisterToByte(shortArray, startaddress, len);

                // convert back to float - should be equal to original
                short value = ModbusDriverUtility.GetInt16FromBigToLittleEndian(unpackArray);

                if (!value.Equals(dresultat) && !byteArrayExpected.Equals(byteArray))
                {
                    throw new XunitException($"Failed to convert Float {dresultat} from BE to LE - value found {value}");
                }
            }
        }

        [Fact]
        public void ConversionInt16ToLEAnyValue()
        {
            // what actually comes from the device
            {
                byte[] byteArray = { 0x00, 0x0F };
                byte[] unpackArray;
                ushort[] shortArray = new ushort[1];

                int startaddress = 0;
                int len = 1;
                short dresultat = 15; // 0x0F00

                // Pack array byte into one ushort
                shortArray[0] = (ushort)((byteArray[0] << 8) + byteArray[1]);

                // unpack
                unpackArray = ModbusDriverUtility.UnpackRegisterToByte(shortArray, startaddress, len);

                // convert to short
                short value = ModbusDriverUtility.GetInt16FromBigToLittleEndian(unpackArray);

                if (!value.Equals(dresultat))
                {
                    throw new XunitException($"Failed to convert Int16 {dresultat} from BE to LE - value found {value}");
                }
            }

            // what actually comes from the device
            {
                byte[] byteArray = { 0xFF, 0xF1 };
                byte[] unpackArray;
                ushort[] shortArray = new ushort[1];

                int startaddress = 0;
                int len = 1;
                short dresultat = -15; // 0xF1FF

                // Pack array byte into one ushort
                shortArray[0] = (ushort)((byteArray[0] << 8) + byteArray[1]);

                // unpack
                unpackArray = ModbusDriverUtility.UnpackRegisterToByte(shortArray, startaddress, len);

                // convert to short
                short value = ModbusDriverUtility.GetInt16FromBigToLittleEndian(unpackArray);

                if (!value.Equals(dresultat))
                {
                    throw new XunitException($"Failed to convert Int16 {dresultat} from BE to LE - value found {value}");
                }
            }

            {
                byte[] byteArray = { 0x27, 0x10 };
                byte[] unpackArray;
                ushort[] shortArray = new ushort[1];

                int startaddress = 0;
                int len = 1;
                short dresultat = 10000; // 0x1027

                // Pack array byte into one ushort
                shortArray[0] = (ushort)((byteArray[0] << 8) + byteArray[1]);

                // unpack
                unpackArray = ModbusDriverUtility.UnpackRegisterToByte(shortArray, startaddress, len);

                // convert to short
                short value = ModbusDriverUtility.GetInt16FromBigToLittleEndian(unpackArray);

                if (!value.Equals(dresultat))
                {
                    throw new XunitException($"Failed to convert Int16 {dresultat} from BE to LE - value found {value}");
                }
            }

            {
                byte[] byteArray = { 0xD8, 0xF0 };
                byte[] unpackArray;
                ushort[] shortArray = new ushort[1];

                int startaddress = 0;
                int len = 1;
                short dresultat = -10000; // 0xF0D8

                // Pack array byte into one ushort
                shortArray[0] = (ushort)((byteArray[0] << 8) + byteArray[1]);

                // unpack
                unpackArray = ModbusDriverUtility.UnpackRegisterToByte(shortArray, startaddress, len);

                // convert to short
                short value = ModbusDriverUtility.GetInt16FromBigToLittleEndian(unpackArray);

                if (!value.Equals(dresultat))
                {
                    throw new XunitException($"Failed to convert Int16 {dresultat} from BE to LE - value found {value}");
                }
            }

            {
                byte[] byteArray = { 0x00, 0x00 };
                byte[] unpackArray;
                ushort[] shortArray = new ushort[1];

                int startaddress = 0;
                int len = 1;
                short dresultat = 0; // 0x0000

                // Pack array byte into one ushort
                shortArray[0] = (ushort)((byteArray[0] << 8) + byteArray[1]);

                // unpack
                unpackArray = ModbusDriverUtility.UnpackRegisterToByte(shortArray, startaddress, len);

                // convert to short
                short value = ModbusDriverUtility.GetInt16FromBigToLittleEndian(unpackArray);

                if (!value.Equals(dresultat))
                {
                    throw new XunitException($"Failed to convert Int16 {dresultat} from BE to LE - value found {value}");
                }
            }
        }

        [Fact]
        public void ConversionInt16SBToLEMinMax()
        {
            {
                // what actually comes from the device
                byte[] byteArray = { 0x7F, 0xFF };
                byte[] unpackArray;
                ushort[] shortArray = new ushort[1];

                int startaddress = 0;
                int len = 1;
                short dresultat = 32767; //0x7fff

                // Pack array byte into one ushort
                shortArray[0] = (ushort)((byteArray[0] << 8) + byteArray[1]);

                // unpack
                unpackArray = ModbusDriverUtility.UnpackRegisterToByte(shortArray, startaddress, len);

                // convert to short
                short value = ModbusDriverUtility.GetInt16FromBigToLittleEndianSB(unpackArray);

                if (!value.Equals(dresultat))
                {
                    throw new XunitException($"Failed to convert Int16 {dresultat} from BE to LE - value found {value}");
                }
            }

            // what actually comes from the device
            {
                byte[] byteArray = { 0x80, 0x00 };
                byte[] unpackArray;
                ushort[] shortArray = new ushort[1];

                int startaddress = 0;
                int len = 1;
                short dresultat = -32768; // 0x0080

                // Pack array byte into one ushort
                shortArray[0] = (ushort)((byteArray[0] << 8) + byteArray[1]);

                // unpack
                unpackArray = ModbusDriverUtility.UnpackRegisterToByte(shortArray, startaddress, len);

                // convert to short
                short value = ModbusDriverUtility.GetInt16FromBigToLittleEndianSB(unpackArray);

                if (!value.Equals(dresultat))
                {
                    throw new XunitException($"Failed to convert Int16 {dresultat} from BE to LE - value found {value}");
                }
            }
        }

        [Fact]
        public void ConversionInt16SBToLEAnyValue()
        {
            // what actually comes from the device
            {
                byte[] byteArray = { 0x00, 0x0F };
                byte[] unpackArray;
                ushort[] shortArray = new ushort[1];

                int startaddress = 0;
                int len = 1;
                short dresultat = 15; // 0x0F00

                // Pack array byte into one ushort
                shortArray[0] = (ushort)((byteArray[0] << 8) + byteArray[1]);

                // unpack
                unpackArray = ModbusDriverUtility.UnpackRegisterToByte(shortArray, startaddress, len);

                // convert to short
                short value = ModbusDriverUtility.GetInt16FromBigToLittleEndianSB(unpackArray);

                if (!value.Equals(dresultat))
                {
                    throw new XunitException($"Failed to convert Int16 {dresultat} from BE to LE - value found {value}");
                }
            }

            // what actually comes from the device
            {
                byte[] byteArray = { 0xFF, 0xF1 };
                byte[] unpackArray;
                ushort[] shortArray = new ushort[1];

                int startaddress = 0;
                int len = 1;
                short dresultat = -15; // 0xF1FF

                // Pack array byte into one ushort
                shortArray[0] = (ushort)((byteArray[0] << 8) + byteArray[1]);

                // unpack
                unpackArray = ModbusDriverUtility.UnpackRegisterToByte(shortArray, startaddress, len);

                // convert to short
                short value = ModbusDriverUtility.GetInt16FromBigToLittleEndianSB(unpackArray);

                if (!value.Equals(dresultat))
                {
                    throw new XunitException($"Failed to convert Int16 {dresultat} from BE to LE - value found {value}");
                }
            }

            {
                byte[] byteArray = { 0x27, 0x10 };
                byte[] unpackArray;
                ushort[] shortArray = new ushort[1];

                int startaddress = 0;
                int len = 1;
                short dresultat = 10000; // 0x1027

                // Pack array byte into one ushort
                shortArray[0] = (ushort)((byteArray[0] << 8) + byteArray[1]);

                // unpack
                unpackArray = ModbusDriverUtility.UnpackRegisterToByte(shortArray, startaddress, len);

                // convert to short
                short value = ModbusDriverUtility.GetInt16FromBigToLittleEndianSB(unpackArray);

                if (!value.Equals(dresultat))
                {
                    throw new XunitException($"Failed to convert Int16 {dresultat} from BE to LE - value found {value}");
                }
            }

            {
                byte[] byteArray = { 0xD8, 0xF0 };
                byte[] unpackArray;
                ushort[] shortArray = new ushort[1];

                int startaddress = 0;
                int len = 1;
                short dresultat = -10000; // 0xF0D8

                // Pack array byte into one ushort
                shortArray[0] = (ushort)((byteArray[0] << 8) + byteArray[1]);

                // unpack
                unpackArray = ModbusDriverUtility.UnpackRegisterToByte(shortArray, startaddress, len);

                // convert to short
                short value = ModbusDriverUtility.GetInt16FromBigToLittleEndianSB(unpackArray);

                if (!value.Equals(dresultat))
                {
                    throw new XunitException($"Failed to convert Int16 {dresultat} from BE to LE - value found {value}");
                }
            }

            {
                byte[] byteArray = { 0x00, 0x00 };
                byte[] unpackArray;
                ushort[] shortArray = new ushort[1];

                int startaddress = 0;
                int len = 1;
                short dresultat = 0; // 0x0000

                // Pack array byte into one ushort
                shortArray[0] = (ushort)((byteArray[0] << 8) + byteArray[1]);

                // unpack
                unpackArray = ModbusDriverUtility.UnpackRegisterToByte(shortArray, startaddress, len);

                // convert to short
                short value = ModbusDriverUtility.GetInt16FromBigToLittleEndianSB(unpackArray);

                if (!value.Equals(dresultat))
                {
                     throw new XunitException($"Failed to convert Int16 {dresultat} from BE to LE - value found {value}");
                }
            }
        }

        [Fact]
        public void ConversionUInt16ToLEMinMaxValue()
        {
            // what actually comes from the device
            {
                byte[] byteArray = { 0xFF, 0xFF };
                byte[] unpackArray;
                ushort[] shortArray = new ushort[1];

                int startaddress = 0;
                int len = 1;
                ushort dresultat = 65535; //0xffff

                // Pack array byte into one ushort
                shortArray[0] = (ushort)((byteArray[0] << 8) + byteArray[1]);

                // unpack
                unpackArray = ModbusDriverUtility.UnpackRegisterToByte(shortArray, startaddress, len);

                // convert to short
                ushort value = ModbusDriverUtility.GetUInt16FromBigToLittleEndian(unpackArray);

                if (!value.Equals(dresultat))
                {
                    throw new XunitException($"Failed to convert UInt16 {dresultat} from BE to LE - value found {value}");
                }
            }

            // what actually comes from the device
            {
                byte[] byteArray = { 0x00, 0x00, };
                byte[] unpackArray;
                ushort[] shortArray = new ushort[1];

                int startaddress = 0;
                int len = 1;
                ushort dresultat = 0; //0xffff

                // Pack array byte into one ushort
                shortArray[0] = (ushort)((byteArray[0] << 8) + byteArray[1]);

                // unpack
                unpackArray = ModbusDriverUtility.UnpackRegisterToByte(shortArray, startaddress, len);

                // convert to short
                ushort value = ModbusDriverUtility.GetUInt16FromBigToLittleEndian(unpackArray);

                if (!value.Equals(dresultat))
                {
                    throw new XunitException($"Failed to convert UInt16 {dresultat} from BE to LE - value found {value}");
                }
            }
        }

        [Fact]
        public void ConversionInt32ToLEMinMax()
        {
            {
                // what actually comes from the device
                byte[] byteArray = { 0x7F, 0xFF, 0xFF, 0xFF };
                ushort[] shortArray = new ushort[2];
                byte[] resultat;
                int startaddress = 0;
                int len = 2;
                int dresultat = 2147483647;

                shortArray[0] = (ushort)((byteArray[0] << 8) + byteArray[1]);
                shortArray[1] = (ushort)((byteArray[2] << 8) + byteArray[3]);

                resultat = ModbusDriverUtility.UnpackRegisterToByte(shortArray, startaddress, len);

                int value = ModbusDriverUtility.GetInt32FromBigToLittleEndian(resultat);

                if (!value.Equals(dresultat))
                {
                    throw new XunitException($"Failed to convert Int32 {dresultat} from BE to LE - value found {value}");
                }
            }
            {
                // what actually comes from the device
                byte[] byteArray = { 0x80, 0x00, 0x00, 0x00 };
                ushort[] shortArray = new ushort[2];
                byte[] resultat;
                int startaddress = 0;
                int len = 2;
                int dresultat = -2147483648;

                shortArray[0] = (ushort)((byteArray[0] << 8) + byteArray[1]);
                shortArray[1] = (ushort)((byteArray[2] << 8) + byteArray[3]);

                resultat = ModbusDriverUtility.UnpackRegisterToByte(shortArray, startaddress, len);

                int value = ModbusDriverUtility.GetInt32FromBigToLittleEndian(resultat);

                if (!value.Equals(dresultat))
                {
                    throw new XunitException($"Failed to convert Int32 {dresultat} from BE to LE - value found {value}");
                }
            }
        }

        [Fact]
        public void ConversionInt32ToLEAnyValue()
        {
            {
                // what actually comes from the device
                byte[] byteArray = { 0x00, 0xBC, 0x61, 0x4E };
                ushort[] shortArray = new ushort[2];
                byte[] resultat;
                int startaddress = 0;
                int len = 2;
                int dresultat = 12345678;

                shortArray[0] = (ushort)((byteArray[0] << 8) + byteArray[1]);
                shortArray[1] = (ushort)((byteArray[2] << 8) + byteArray[3]);

                resultat = ModbusDriverUtility.UnpackRegisterToByte(shortArray, startaddress, len);

                int value = ModbusDriverUtility.GetInt32FromBigToLittleEndian(resultat);

                if (!value.Equals(dresultat))
                {
                    throw new XunitException($"Failed to convert Int32 {dresultat} from BE to LE - value found {value}");
                }
            }
            {
                // what actually comes from the device
                byte[] byteArray = { 0xFF, 0x43, 0x9E, 0xB2 };
                ushort[] shortArray = new ushort[2];
                byte[] resultat;
                int startaddress = 0;
                int len = 2;
                int dresultat = -12345678;

                shortArray[0] = (ushort)((byteArray[0] << 8) + byteArray[1]);
                shortArray[1] = (ushort)((byteArray[2] << 8) + byteArray[3]);

                resultat = ModbusDriverUtility.UnpackRegisterToByte(shortArray, startaddress, len);

                int value = ModbusDriverUtility.GetInt32FromBigToLittleEndian(resultat);

                if (!value.Equals(dresultat))
                {
                    throw new XunitException($"Failed to convert Int32 {dresultat} from BE to LE - value found {value}");
                }
            }
        }

        [Fact]
        public void ConversionInt32SBToLE()
        {
            {
                // what actually comes from the device
                byte[] byteArray = { 0x61, 0x4E, 0x00, 0xBC };
                ushort[] shortArray = new ushort[2];
                byte[] resultat;
                int startaddress = 0;
                int len = 2;
                int dresultat = 12345678;

                shortArray[0] = (ushort)((byteArray[0] << 8) + byteArray[1]);
                shortArray[1] = (ushort)((byteArray[2] << 8) + byteArray[3]);

                resultat = ModbusDriverUtility.UnpackRegisterToByte(shortArray, startaddress, len);

                int value = ModbusDriverUtility.GetInt32FromBigToLittleEndianSB(resultat);

                if (!value.Equals(dresultat))
                {
                    throw new XunitException($"Failed to convert Int32 {dresultat} from BE to LE - value found {value}");
                }
            }
        }

        [Fact]
        public void ConversionInt32SWToLE()
        {
            {
                // what actually comes from the device
                byte[] byteArray = { 0xBC, 0x00, 0x4E, 0x61 };
                ushort[] shortArray = new ushort[2];
                byte[] resultat;
                int startaddress = 0;
                int len = 2;
                int dresultat = 12345678;

                shortArray[0] = (ushort)((byteArray[0] << 8) + byteArray[1]);
                shortArray[1] = (ushort)((byteArray[2] << 8) + byteArray[3]);

                resultat = ModbusDriverUtility.UnpackRegisterToByte(shortArray, startaddress, len);

                int value = ModbusDriverUtility.GetInt32FromBigToLittleEndianSW(resultat);

                if (!value.Equals(dresultat))
                {
                    throw new XunitException($"Failed to convert Int32 {dresultat} from BE to LE - value found {value}");
                }
            }
        }

        [Fact]
        public void ConversionUInt32ToLEMinMax()
        {
            {
                // what actually comes from the device
                byte[] byteArray = { 0xFF, 0xFF, 0xFF, 0xFF };
                ushort[] shortArray = new ushort[2];
                byte[] resultat;
                int startaddress = 0;
                int len = 2;
                uint dresultat = 4294967295;

                shortArray[0] = (ushort)((byteArray[0] << 8) + byteArray[1]);
                shortArray[1] = (ushort)((byteArray[2] << 8) + byteArray[3]);

                resultat = ModbusDriverUtility.UnpackRegisterToByte(shortArray, startaddress, len);

                float value = ModbusDriverUtility.GetUInt32FromBigToLittleEndian(resultat);

                if (!value.Equals(dresultat))
                {
                    throw new XunitException($"Failed to convert UInt32 {dresultat} from BE to LE - value found {value}");
                }
            }

            {
                // what actually comes from the device
                byte[] byteArray = { 0x00, 0x00, 0x00, 0x00 };
                ushort[] shortArray = new ushort[2];
                byte[] resultat;
                int startaddress = 0;
                int len = 2;
                uint dresultat = 0;

                shortArray[0] = (ushort)((byteArray[0] << 8) + byteArray[1]);
                shortArray[1] = (ushort)((byteArray[2] << 8) + byteArray[3]);

                resultat = ModbusDriverUtility.UnpackRegisterToByte(shortArray, startaddress, len);

                float value = ModbusDriverUtility.GetUInt32FromBigToLittleEndian(resultat);

                if (!value.Equals(dresultat))
                {
                    throw new XunitException($"Failed to convert UInt32 {dresultat} from BE to LE - value found {value}");
                }
            }
        }

        [Fact]
        public void ConversionUInt32ToLEAnyValue()
        {
            {
                // what actually comes from the device
                byte[] byteArray = { 0x00, 0x00, 0x00, 0x0F, };
                ushort[] shortArray = new ushort[2];
                byte[] resultat;
                int startaddress = 0;
                int len = 2;
                uint dresultat = 15;

                shortArray[0] = (ushort)((byteArray[0] << 8) + byteArray[1]);
                shortArray[1] = (ushort)((byteArray[2] << 8) + byteArray[3]);

                resultat = ModbusDriverUtility.UnpackRegisterToByte(shortArray, startaddress, len);

                float value = ModbusDriverUtility.GetUInt32FromBigToLittleEndian(resultat);

                if (!value.Equals(dresultat))
                {
                    throw new XunitException($"Failed to convert UInt32 {dresultat} from BE to LE - value found {value}");
                }
            }

            {
                // what actually comes from the device
                byte[] byteArray = { 0x01, 0xC1, 0xA2, 0x9F, };
                ushort[] shortArray = new ushort[2];
                byte[] resultat;
                int startaddress = 0;
                int len = 2;
                uint dresultat = 29467295;

                shortArray[0] = (ushort)((byteArray[0] << 8) + byteArray[1]);
                shortArray[1] = (ushort)((byteArray[2] << 8) + byteArray[3]);

                resultat = ModbusDriverUtility.UnpackRegisterToByte(shortArray, startaddress, len);

                float value = ModbusDriverUtility.GetUInt32FromBigToLittleEndian(resultat);

                if (!value.Equals(dresultat))
                {
                    throw new XunitException($"Failed to convert UInt32 {dresultat} from BE to LE - value found {value}");
                }
            }
        }

        [Fact]
        public void ConversionUInt32SBToLE()
        {
            {
                // what actually comes from the device
                byte[] byteArray = { 0xA2, 0x9F, 0x01, 0xC1 };
                ushort[] shortArray = new ushort[2];
                byte[] resultat;
                int startaddress = 0;
                int len = 2;
                uint dresultat = 29467295;

                shortArray[0] = (ushort)((byteArray[0] << 8) + byteArray[1]);
                shortArray[1] = (ushort)((byteArray[2] << 8) + byteArray[3]);

                resultat = ModbusDriverUtility.UnpackRegisterToByte(shortArray, startaddress, len);

                float value = ModbusDriverUtility.GetUInt32FromBigToLittleEndianSB(resultat);

                if (!value.Equals(dresultat))
                {
                    throw new XunitException($"Failed to convert UInt32 {dresultat} from BE to LE - value found {value}");
                }
            }
        }

        [Fact]
        public void ConversionUInt32SWToLE()
        {
            // what actually comes from the device
            byte[] byteArray = { 0xC1, 0x01, 0x9F, 0xA2 };
            ushort[] shortArray = new ushort[2];
            byte[] resultat;
            int startaddress = 0;
            int len = 2;
            uint dresultat = 29467295;

            shortArray[0] = (ushort)((byteArray[0] << 8) + byteArray[1]);
            shortArray[1] = (ushort)((byteArray[2] << 8) + byteArray[3]);

            resultat = ModbusDriverUtility.UnpackRegisterToByte(shortArray, startaddress, len);

            uint value = ModbusDriverUtility.GetUInt32FromBigToLittleEndianSW(resultat);

            if (!value.Equals(dresultat))
            {
                throw new XunitException($"Failed to convert UInt32 {dresultat} from BE to LE - value found {value}");
            }
        }

        /// <summary>
        /// /////////////////////////////////////////////////////
        /// </summary>
        [Fact]
        public void ConversionULongToLEMinMax()
        {
            {
                // what actually comes from the device
                ushort[] shortArray = new ushort[4];
                byte[] resultat;
                int startaddress = 0;
                int len = 4;
                ulong dresultat = ulong.MaxValue;
                byte[] byteArray = BitConverter.GetBytes(dresultat); ;

                //reverse for big endian
                Array.Reverse(byteArray);

                shortArray[0] = (ushort)((byteArray[0] << 8) | byteArray[1]);
                shortArray[1] = (ushort)((byteArray[2] << 8) | byteArray[3]);
                shortArray[2] = (ushort)((byteArray[4] << 8) | byteArray[5]);
                shortArray[3] = (ushort)((byteArray[6] << 8) | byteArray[7]);

                resultat = ModbusDriverUtility.UnpackRegisterToByte(shortArray, startaddress, len);

                ulong value = ModbusDriverUtility.GetULongFromBigToLittleEndian(resultat);

                if (!value.Equals(dresultat))
                {
                    throw new XunitException($"Failed to convert ULong {dresultat} from BE to LE - value found {value}");
                }
            }

            {
                // what actually comes from the device
                ushort[] shortArray = new ushort[4];
                byte[] resultat;
                int startaddress = 0;
                int len = 4;
                ulong dresultat = ulong.MinValue;
                byte[] byteArray = BitConverter.GetBytes(dresultat); ;

                //reverse for big endian
                Array.Reverse(byteArray);

                shortArray[0] = (ushort)((byteArray[0] << 8) | byteArray[1]);
                shortArray[1] = (ushort)((byteArray[2] << 8) | byteArray[3]);
                shortArray[2] = (ushort)((byteArray[4] << 8) | byteArray[5]);
                shortArray[3] = (ushort)((byteArray[6] << 8) | byteArray[7]);

                resultat = ModbusDriverUtility.UnpackRegisterToByte(shortArray, startaddress, len);

                ulong value = ModbusDriverUtility.GetULongFromBigToLittleEndian(resultat);

                if (!value.Equals(dresultat))
                {
                    throw new XunitException($"Failed to convert Int32 {dresultat} from BE to LE - value found {value}");
                }
            }
        }

        [Fact]
        public void ConversionULongToLEAnyValue()
        {
            {
                // what actually comes from the device
                ushort[] shortArray = new ushort[4];
                byte[] resultat;
                int startaddress = 0;
                int len = 4;
                ulong dresultat = 987654321234;
                byte[] byteArray = BitConverter.GetBytes(dresultat); ;

                //reverse for big endian
                Array.Reverse(byteArray);

                shortArray[0] = (ushort)((byteArray[0] << 8) | byteArray[1]);
                shortArray[1] = (ushort)((byteArray[2] << 8) | byteArray[3]);
                shortArray[2] = (ushort)((byteArray[4] << 8) | byteArray[5]);
                shortArray[3] = (ushort)((byteArray[6] << 8) | byteArray[7]);

                resultat = ModbusDriverUtility.UnpackRegisterToByte(shortArray, startaddress, len);

                ulong value = ModbusDriverUtility.GetULongFromBigToLittleEndian(resultat);

                if (!value.Equals(dresultat))
                {
                    throw new XunitException($"Failed to convert Ulong {dresultat} from BE to LE - value found {value}");
                }
            }

            {
                // what actually comes from the device
                ushort[] shortArray = new ushort[4];
                byte[] resultat;
                int startaddress = 0;
                int len = 4;
                ulong dresultat = 1523;
                byte[] byteArray = BitConverter.GetBytes(dresultat); ;

                //reverse for big endian
                Array.Reverse(byteArray);

                shortArray[0] = (ushort)((byteArray[0] << 8) | byteArray[1]);
                shortArray[1] = (ushort)((byteArray[2] << 8) | byteArray[3]);
                shortArray[2] = (ushort)((byteArray[4] << 8) | byteArray[5]);
                shortArray[3] = (ushort)((byteArray[6] << 8) | byteArray[7]);

                resultat = ModbusDriverUtility.UnpackRegisterToByte(shortArray, startaddress, len);

                ulong value = ModbusDriverUtility.GetULongFromBigToLittleEndian(resultat);

                if (!value.Equals(dresultat))
                {
                    throw new XunitException($"Failed to convert ULong {dresultat} from BE to LE - value found {value}");
                }
            }
        }

        [Fact]
        public void ConversionLongFomBEtoLEMinMax()
        {
            {
                // what actually comes from the device
                ushort[] shortArray = new ushort[4];
                byte[] resultat;
                int startaddress = 0;
                int len = 4;
                long dresultat = long.MaxValue;
                byte[] byteArray = BitConverter.GetBytes(dresultat); ;

                //reverse for big endian
                Array.Reverse(byteArray);

                shortArray[0] = (ushort)((byteArray[0] << 8) | byteArray[1]);
                shortArray[1] = (ushort)((byteArray[2] << 8) | byteArray[3]);
                shortArray[2] = (ushort)((byteArray[4] << 8) | byteArray[5]);
                shortArray[3] = (ushort)((byteArray[6] << 8) | byteArray[7]);

                resultat = ModbusDriverUtility.UnpackRegisterToByte(shortArray, startaddress, len);

                long value = ModbusDriverUtility.GetLongFromBigToLittleEndian(resultat);

                if (!value.Equals(dresultat))
                {
                    throw new XunitException($"Failed to convert Long {dresultat} from BE to LE - value found {value}");
                }
            }

            {
                // what actually comes from the device
                ushort[] shortArray = new ushort[4];
                byte[] resultat;
                int startaddress = 0;
                int len = 4;
                long dresultat = long.MinValue;
                byte[] byteArray = BitConverter.GetBytes(dresultat); ;

                //reverse for big endian
                Array.Reverse(byteArray);

                shortArray[0] = (ushort)((byteArray[0] << 8) | byteArray[1]);
                shortArray[1] = (ushort)((byteArray[2] << 8) | byteArray[3]);
                shortArray[2] = (ushort)((byteArray[4] << 8) | byteArray[5]);
                shortArray[3] = (ushort)((byteArray[6] << 8) | byteArray[7]);

                resultat = ModbusDriverUtility.UnpackRegisterToByte(shortArray, startaddress, len);

                long value = ModbusDriverUtility.GetLongFromBigToLittleEndian(resultat);

                if (!value.Equals(dresultat))
                {
                    throw new XunitException($"Failed to convert Long {dresultat} from BE to LE - value found {value}");
                }
            }
        }


        [Fact]
        public void ConversionLongFomBEtoLEAnyValue()
        {
            {
                // what actually comes from the device
                ushort[] shortArray = new ushort[4];
                byte[] resultat;
                int startaddress = 0;
                int len = 4;
                long dresultat = 123456789123;
                byte[] byteArray = BitConverter.GetBytes(dresultat); ;

                //reverse for big endian
                Array.Reverse(byteArray);

                shortArray[0] = (ushort)((byteArray[0] << 8) | byteArray[1]);
                shortArray[1] = (ushort)((byteArray[2] << 8) | byteArray[3]);
                shortArray[2] = (ushort)((byteArray[4] << 8) | byteArray[5]);
                shortArray[3] = (ushort)((byteArray[6] << 8) | byteArray[7]);

                resultat = ModbusDriverUtility.UnpackRegisterToByte(shortArray, startaddress, len);

                long value = ModbusDriverUtility.GetLongFromBigToLittleEndian(resultat);

                if (!value.Equals(dresultat))
                {
                    throw new XunitException($"Failed to convert Long {dresultat} from BE to LE - value found {value}");
                }
            }

            {
                // what actually comes from the device
                ushort[] shortArray = new ushort[4];
                byte[] resultat;
                int startaddress = 0;
                int len = 4;
                long dresultat = -123456789123;
                byte[] byteArray = BitConverter.GetBytes(dresultat); ;

                //reverse for big endian
                Array.Reverse(byteArray);

                shortArray[0] = (ushort)((byteArray[0] << 8) | byteArray[1]);
                shortArray[1] = (ushort)((byteArray[2] << 8) | byteArray[3]);
                shortArray[2] = (ushort)((byteArray[4] << 8) | byteArray[5]);
                shortArray[3] = (ushort)((byteArray[6] << 8) | byteArray[7]);

                resultat = ModbusDriverUtility.UnpackRegisterToByte(shortArray, startaddress, len);

                long value = ModbusDriverUtility.GetLongFromBigToLittleEndian(resultat);

                if (!value.Equals(dresultat))
                {
                    throw new XunitException($"Failed to convert Long {dresultat} from BE to LE - value found {value}");
                }
            }
        }

        /// <summary>
        /// /////////////////////////////////////////////////////
        /// </summary>
        [Fact]
        public void ConversionDoubleFromBEtoLEToLEMinMax()
        {
            {
                // what actually comes from the device
                byte[] byteArray = { 0x7F, 0xEF, 0xFF, 0xFF, 0xFF, 0xFF, 0xFF, 0xFF };
                ushort[] shortArray = new ushort[4];
                byte[] resultat;
                int startaddress = 0;
                int len = 4;
                double dresultat = 1.7976931348623157E+308;

                shortArray[0] = (ushort)((byteArray[0] << 8) | byteArray[1]);
                shortArray[1] = (ushort)((byteArray[2] << 8) | byteArray[3]);
                shortArray[2] = (ushort)((byteArray[4] << 8) | byteArray[5]);
                shortArray[3] = (ushort)((byteArray[6] << 8) | byteArray[7]);

                resultat = ModbusDriverUtility.UnpackRegisterToByte(shortArray, startaddress, len);

                //double value = ModbusUtility.GetDouble(shortArray[0], shortArray[1], shortArray[2], shortArray[3]);
                double value = ModbusDriverUtility.GetDoubleFromBigToLittleEndian(resultat);

                if (!value.Equals(dresultat))
                {
                    throw new XunitException($"Failed to convert Double {dresultat} from BE to LE - value found {value}");
                }
            }

            {
                // what actually comes from the device
                byte[] byteArray = { 0xFF, 0xEF, 0xFF, 0xFF, 0xFF, 0xFF, 0xFF, 0xFF };
                ushort[] shortArray = new ushort[4];
                byte[] resultat;
                int startaddress = 0;
                int len = 4;
                double dresultat = -1.7976931348623157E+308;

                shortArray[0] = (ushort)((byteArray[0] << 8) | byteArray[1]);
                shortArray[1] = (ushort)((byteArray[2] << 8) | byteArray[3]);
                shortArray[2] = (ushort)((byteArray[4] << 8) | byteArray[5]);
                shortArray[3] = (ushort)((byteArray[6] << 8) | byteArray[7]);

                resultat = ModbusDriverUtility.UnpackRegisterToByte(shortArray, startaddress, len);

                //double value = ModbusUtility.GetDouble(shortArray[0], shortArray[1], shortArray[2], shortArray[3]);
                double value = ModbusDriverUtility.GetDoubleFromBigToLittleEndian(resultat);

                if (!value.Equals(dresultat))
                {
                    throw new XunitException($"Failed to convert Double {dresultat} from BE to LE - value found {value}");
                }
            }
        }
    }
}
