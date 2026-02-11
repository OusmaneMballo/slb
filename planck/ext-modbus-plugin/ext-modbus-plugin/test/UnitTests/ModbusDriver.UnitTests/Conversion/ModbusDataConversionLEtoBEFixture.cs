using System;

using Xunit;
using Xunit.Sdk;

using Slb.Planck.Modbus.ModbusDriver;

namespace Slb.Planck.Modbus.IModbusPackage.UnitTests
{
    public class ModbusDataConversionLEtoBEFixture
    {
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
        public void ConversionInt16ToBEAnyValue()
        {
            // what actually comes from the pc
            {
                byte[] byteArrayExpected = { 0x00, 0x0F };
                byte[] unpackArray;
                ushort[] shortArray = new ushort[1];

                int startaddress = 0;
                int len = 1;
                short dresultat = 15; // 0x0F00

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

            // what actually comes from the pc
            {
                byte[] byteArrayExpected = { 0xFF, 0xF1 };
                byte[] unpackArray;
                ushort[] shortArray = new ushort[1];

                int startaddress = 0;
                int len = 1;
                short dresultat = -15; // 0xF1FF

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

            {
                byte[] byteArrayExpected = { 0x27, 0x10 };
                byte[] unpackArray;
                ushort[] shortArray = new ushort[1];

                int startaddress = 0;
                int len = 1;
                short dresultat = 10000; // 0x1027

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

            {
                byte[] byteArrayExpected = { 0xD8, 0xF0 };
                byte[] unpackArray;
                ushort[] shortArray = new ushort[1];

                int startaddress = 0;
                int len = 1;
                short dresultat = -10000; // 0xF0D8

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

            {
                byte[] byteArrayExpected = { 0x00, 0x00 };
                byte[] unpackArray;
                ushort[] shortArray = new ushort[1];

                int startaddress = 0;
                int len = 1;
                short dresultat = 0; // 0x0000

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
        public void ConversionInt16SBToBEMinMax()
        {
            {
                // what actually comes from the device
                byte[] byteArrayExpected = { 0xFF, 0x7F };
                byte[] unpackArray;
                ushort[] shortArray = new ushort[1];

                int startaddress = 0;
                int len = 1;
                short dresultat = 32767; //0x7fff

                byte[] byteArray;

                // convert to byte
                byteArray = BitConverter.GetBytes(dresultat);

                // then go big endian - do nothing it is already swapped
                // Array.Reverse(byteArray);

                // pack byte to  ushort ready to be write
                shortArray = ModbusDriverUtility.PackByteToregister(byteArray);

                // read back from device and unpack byte
                unpackArray = ModbusDriverUtility.UnpackRegisterToByte(shortArray, startaddress, len);

                // convert back to short - should be equal to original
                short value = BitConverter.ToInt16(unpackArray, 0);

                if (!value.Equals(dresultat) && !byteArrayExpected.Equals(byteArray))
                {
                    throw new XunitException($"Failed to convert Float {dresultat} from BE to LE - value found {value}");
                }
            }

            // what actually comes from the device
            {
                byte[] byteArrayExpected = { 0x00, 0x80 };
                byte[] unpackArray;
                ushort[] shortArray = new ushort[1];

                int startaddress = 0;
                int len = 1;
                short dresultat = -32768; // 0x0080

                byte[] byteArray;

                // convert to byte
                byteArray = BitConverter.GetBytes(dresultat);

                // then go big endian - do nothing it is already swapped
                // Array.Reverse(byteArray);

                // pack byte to  ushort ready to be write
                shortArray = ModbusDriverUtility.PackByteToregister(byteArray);

                // read back from device and unpack byte
                unpackArray = ModbusDriverUtility.UnpackRegisterToByte(shortArray, startaddress, len);

                // convert back to short - should be equal to original
                short value = BitConverter.ToInt16(unpackArray, 0);

                if (!value.Equals(dresultat) && !byteArrayExpected.Equals(byteArray))
                {
                    throw new XunitException($"Failed to convert Float {dresultat} from BE to LE - value found {value}");
                }
            }
        }

        [Fact]
        public void ConversionInt16SBToBEAnyValue()
        {
            // what actually comes from the device
            {
                byte[] byteArrayExpected = { 0x00, 0x0F };
                byte[] unpackArray;
                ushort[] shortArray = new ushort[1];

                int startaddress = 0;
                int len = 1;
                short dresultat = 15; // 0x0F00

                byte[] byteArray;

                // convert to byte
                byteArray = BitConverter.GetBytes(dresultat);

                // then go big endian - do nothing it is already swapped
                // Array.Reverse(byteArray);

                // pack byte to  ushort ready to be write
                shortArray = ModbusDriverUtility.PackByteToregister(byteArray);

                // read back from device and unpack byte
                unpackArray = ModbusDriverUtility.UnpackRegisterToByte(shortArray, startaddress, len);

                // convert back to short - should be equal to original
                short value = BitConverter.ToInt16(unpackArray, 0);

                if (!value.Equals(dresultat) && !byteArrayExpected.Equals(byteArray))
                {
                    throw new XunitException($"Failed to convert Float {dresultat} from BE to LE - value found {value}");
                }
            }

            // what actually comes from the device
            {
                byte[] byteArrayExpected = { 0xFF, 0xF1 };
                byte[] unpackArray;
                ushort[] shortArray = new ushort[1];

                int startaddress = 0;
                int len = 1;
                short dresultat = -15; // 0xF1FF

                byte[] byteArray;

                // convert to byte
                byteArray = BitConverter.GetBytes(dresultat);

                // then go big endian - do nothing it is already swapped
                // Array.Reverse(byteArray);

                // pack byte to  ushort ready to be write
                shortArray = ModbusDriverUtility.PackByteToregister(byteArray);

                // read back from device and unpack byte
                unpackArray = ModbusDriverUtility.UnpackRegisterToByte(shortArray, startaddress, len);

                // convert back to short - should be equal to original
                short value = BitConverter.ToInt16(unpackArray, 0);

                if (!value.Equals(dresultat) && !byteArrayExpected.Equals(byteArray))
                {
                    throw new XunitException($"Failed to convert Float {dresultat} from BE to LE - value found {value}");
                }
            }

            {
                byte[] byteArrayExpected = { 0x27, 0x10 };
                byte[] unpackArray;
                ushort[] shortArray = new ushort[1];

                int startaddress = 0;
                int len = 1;
                short dresultat = 10000; // 0x1027

                byte[] byteArray;

                // convert to byte
                byteArray = BitConverter.GetBytes(dresultat);

                // then go big endian - do nothing it is already swapped
                // Array.Reverse(byteArray);

                // pack byte to  ushort ready to be write
                shortArray = ModbusDriverUtility.PackByteToregister(byteArray);

                // read back from device and unpack byte
                unpackArray = ModbusDriverUtility.UnpackRegisterToByte(shortArray, startaddress, len);

                // convert back to short - should be equal to original
                short value = BitConverter.ToInt16(unpackArray, 0);

                if (!value.Equals(dresultat) && !byteArrayExpected.Equals(byteArray))
                {
                    throw new XunitException($"Failed to convert Float {dresultat} from BE to LE - value found {value}");
                }
            }

            {
                byte[] byteArrayExpected = { 0xD8, 0xF0 };
                byte[] unpackArray;
                ushort[] shortArray = new ushort[1];

                int startaddress = 0;
                int len = 1;
                short dresultat = -10000; // 0xF0D8

                byte[] byteArray;

                // convert to byte
                byteArray = BitConverter.GetBytes(dresultat);

                // then go big endian - do nothing it is already swapped
                // Array.Reverse(byteArray);

                // pack byte to  ushort ready to be write
                shortArray = ModbusDriverUtility.PackByteToregister(byteArray);

                // read back from device and unpack byte
                unpackArray = ModbusDriverUtility.UnpackRegisterToByte(shortArray, startaddress, len);

                // convert back to short - should be equal to original
                short value = BitConverter.ToInt16(unpackArray, 0);

                if (!value.Equals(dresultat) && !byteArrayExpected.Equals(byteArray))
                {
                    throw new XunitException($"Failed to convert Float {dresultat} from BE to LE - value found {value}");
                }
            }

            {
                byte[] byteArrayExpected = { 0x00, 0x00 };
                byte[] unpackArray;
                ushort[] shortArray = new ushort[1];

                int startaddress = 0;
                int len = 1;
                short dresultat = 0; // 0x0000

                byte[] byteArray;

                // convert to byte
                byteArray = BitConverter.GetBytes(dresultat);

                // then go big endian - do nothing it is already swapped
                //Array.Reverse(byteArray);

                // pack byte to  ushort ready to be write
                shortArray = ModbusDriverUtility.PackByteToregister(byteArray);

                // read back from device and unpack byte
                unpackArray = ModbusDriverUtility.UnpackRegisterToByte(shortArray, startaddress, len);

                // convert back to short - should be equal to original
                short value = BitConverter.ToInt16(unpackArray, 0);

                if (!value.Equals(dresultat) && !byteArrayExpected.Equals(byteArray))
                {
                    throw new XunitException($"Failed to convert Float {dresultat} from BE to LE - value found {value}");
                }
            }
        }

        [Fact]
        public void ConversionUInt16ToBEMinMaxValue()
        {
            // what actually comes from the device
            {
                byte[] byteArrayExpected = { 0xFF, 0xFF };
                byte[] unpackArray;
                ushort[] shortArray = new ushort[1];

                int startaddress = 0;
                int len = 1;
                ushort dresultat = 65535; //0xffff

                byte[] byteArray;

                // convert to byte
                byteArray = BitConverter.GetBytes(dresultat);

                // then go big endian - do nothing it is already swapped
                Array.Reverse(byteArray);

                // pack byte to  ushort ready to be write
                shortArray = ModbusDriverUtility.PackByteToregister(byteArray);

                // read back from device and unpack byte
                unpackArray = ModbusDriverUtility.UnpackRegisterToByte(shortArray, startaddress, len);

                Array.Reverse(unpackArray);

                // convert back to short - should be equal to original
                ushort value = BitConverter.ToUInt16(unpackArray, 0);

                if (!value.Equals(dresultat) && !byteArrayExpected.Equals(byteArray))
                {
                    throw new XunitException($"Failed to convert Float {dresultat} from BE to LE - value found {value}");
                }
            }

            // what actually comes from the device
            {
                byte[] byteArrayExpected = { 0x00, 0x00, };
                byte[] unpackArray;
                ushort[] shortArray = new ushort[1];

                int startaddress = 0;
                int len = 1;
                ushort dresultat = 0; //0xffff

                byte[] byteArray;

                // convert to byte
                byteArray = BitConverter.GetBytes(dresultat);

                // then go big endian - do nothing it is already swapped
                Array.Reverse(byteArray);

                // pack byte to  ushort ready to be write
                shortArray = ModbusDriverUtility.PackByteToregister(byteArray);

                // read back from device and unpack byte
                unpackArray = ModbusDriverUtility.UnpackRegisterToByte(shortArray, startaddress, len);

                Array.Reverse(unpackArray);

                // convert back to short - should be equal to original
                ushort value = BitConverter.ToUInt16(unpackArray, 0);

                if (!value.Equals(dresultat) && !byteArrayExpected.Equals(byteArray))
                {
                    throw new XunitException($"Failed to convert Float {dresultat} from BE to LE - value found {value}");
                }
            }
        }

        [Fact]
        public void ConversionUInt16ToBEanyValue()
        {
            // what actually comes from the device
            {
                byte[] byteArrayExpected = { 0x0F, 0x00 };
                byte[] unpackArray;
                ushort[] shortArray = new ushort[1];

                int startaddress = 0;
                int len = 1;
                ushort dresultat = 15;

                byte[] byteArray;

                // convert to byte
                byteArray = BitConverter.GetBytes(dresultat);

                // then go big endian - do nothing it is already swapped
                Array.Reverse(byteArray);

                // pack byte to  ushort ready to be write
                shortArray = ModbusDriverUtility.PackByteToregister(byteArray);

                // read back from device and unpack byte
                unpackArray = ModbusDriverUtility.UnpackRegisterToByte(shortArray, startaddress, len);

                Array.Reverse(unpackArray);

                // convert back to ushort - should be equal to original
                ushort value = BitConverter.ToUInt16(unpackArray, 0);

                if (!value.Equals(dresultat) && !byteArrayExpected.Equals(byteArray))
                {
                    throw new XunitException($"Failed to convert Float {dresultat} from BE to LE - value found {value}");
                }
            }

            // what actually comes from the device
            {
                byte[] byteArrayExpected = { 0xFF, 0x7F, };
                byte[] unpackArray;
                ushort[] shortArray = new ushort[1];

                int startaddress = 0;
                int len = 1;
                ushort dresultat = 32767;

                byte[] byteArray;

                // convert to byte
                byteArray = BitConverter.GetBytes(dresultat);

                // then go big endian - do nothing it is already swapped
                Array.Reverse(byteArray);

                // pack byte to  ushort ready to be write
                shortArray = ModbusDriverUtility.PackByteToregister(byteArray);

                // read back from device and unpack byte
                unpackArray = ModbusDriverUtility.UnpackRegisterToByte(shortArray, startaddress, len);

                Array.Reverse(unpackArray);

                // convert back to ushort - should be equal to original
                ushort value = BitConverter.ToUInt16(unpackArray, 0);

                if (!value.Equals(dresultat) && !byteArrayExpected.Equals(byteArray))
                {
                    throw new XunitException($"Failed to convert Float {dresultat} from BE to LE - value found {value}");
                }
            }
        }

        [Fact]
        public void ConversionInt32ToBEMinMax()
        {
            {
                // what actually comes from the device
                byte[] byteArrayExpected = { 0x7F, 0xFF, 0xFF, 0xFF };
                ushort[] shortArray = new ushort[2];
                byte[] unpackArray;
                int startaddress = 0;
                int len = 2;
                int dresultat = 2147483647;

                byte[] byteArray;

                // convert to byte
                byteArray = BitConverter.GetBytes(dresultat);

                // then go big endian - do nothing it is already swapped
                Array.Reverse(byteArray);

                // pack byte to  ushort ready to be write
                shortArray = ModbusDriverUtility.PackByteToregister(byteArray);

                // read back from device and unpack byte
                unpackArray = ModbusDriverUtility.UnpackRegisterToByte(shortArray, startaddress, len);

                Array.Reverse(unpackArray);

                // convert back to ushort - should be equal to original
                int value = BitConverter.ToInt32(unpackArray, 0);

                if (!value.Equals(dresultat) && !byteArrayExpected.Equals(byteArray))
                {
                    throw new XunitException($"Failed to convert Float {dresultat} from BE to LE - value found {value}");
                }
            }
            {
                // what actually comes from the device
                byte[] byteArrayExpected = { 0x80, 0x00, 0x00, 0x00 };
                ushort[] shortArray = new ushort[2];
                byte[] unpackArray;
                int startaddress = 0;
                int len = 2;
                int dresultat = -2147483648;

                byte[] byteArray;

                // convert to byte
                byteArray = BitConverter.GetBytes(dresultat);

                // then go big endian - do nothing it is already swapped
                Array.Reverse(byteArray);

                // pack byte to  ushort ready to be write
                shortArray = ModbusDriverUtility.PackByteToregister(byteArray);

                // read back from device and unpack byte
                unpackArray = ModbusDriverUtility.UnpackRegisterToByte(shortArray, startaddress, len);

                Array.Reverse(unpackArray);

                // convert back to ushort - should be equal to original
                int value = BitConverter.ToInt32(unpackArray, 0);

                if (!value.Equals(dresultat) && !byteArrayExpected.Equals(byteArray))
                {
                    throw new XunitException($"Failed to convert Float {dresultat} from BE to LE - value found {value}");
                }
            }
        }

        [Fact]
        //pas fait
        public void ConversionInt32ToBEAnyValue()
        {
            {
                // what actually comes from the device
                byte[] byteArrayExpected = { 0x00, 0xBC, 0x61, 0x4E };
                ushort[] shortArray = new ushort[2];
                byte[] unpackArray;
                int startaddress = 0;
                int len = 2;
                int dresultat = 12345678;

                byte[] byteArray;

                // convert to byte
                byteArray = BitConverter.GetBytes(dresultat);

                // then go big endian - do nothing it is already swapped
                Array.Reverse(byteArray);

                // pack byte to  ushort ready to be write
                shortArray = ModbusDriverUtility.PackByteToregister(byteArray);

                // read back from device and unpack byte
                unpackArray = ModbusDriverUtility.UnpackRegisterToByte(shortArray, startaddress, len);

                Array.Reverse(unpackArray);

                // convert back to ushort - should be equal to original
                int value = BitConverter.ToInt32(unpackArray, 0);

                if (!value.Equals(dresultat) && !byteArrayExpected.Equals(byteArray))
                {
                    throw new XunitException($"Failed to convert Float {dresultat} from BE to LE - value found {value}");
                }
            }
            {
                // what actually comes from the device
                byte[] byteArrayExpected = { 0xFF, 0x43, 0x9E, 0xB2 };
                ushort[] shortArray = new ushort[2];
                byte[] unpackArray;
                int startaddress = 0;
                int len = 2;
                int dresultat = -12345678;

                byte[] byteArray;

                // convert to byte
                byteArray = BitConverter.GetBytes(dresultat);

                // then go big endian - do nothing it is already swapped
                Array.Reverse(byteArray);

                // pack byte to  ushort ready to be write
                shortArray = ModbusDriverUtility.PackByteToregister(byteArray);

                // read back from device and unpack byte
                unpackArray = ModbusDriverUtility.UnpackRegisterToByte(shortArray, startaddress, len);

                Array.Reverse(unpackArray);

                // convert back to ushort - should be equal to original
                int value = BitConverter.ToInt32(unpackArray, 0);

                if (!value.Equals(dresultat) && !byteArrayExpected.Equals(byteArray))
                {
                    throw new XunitException($"Failed to convert Float {dresultat} from BE to LE - value found {value}");
                }
            }
        }

        [Fact]
        //pas fait
        public void ConversionInt32SBToBE()
        {
            {
                // what actually comes from the device
                byte[] byteArrayExpected = { 0x61, 0x4E, 0x00, 0xBC };
                ushort[] shortArray = new ushort[2];
                byte[] unpackArray;
                int startaddress = 0;
                int len = 2;
                int dresultat = 12345678;

                byte[] byteArray;

                // convert to byte
                byteArray = BitConverter.GetBytes(dresultat);

                // then go big endian - do nothing it is already swapped
                Array.Reverse(byteArray);

                shortArray[0] = (ushort)((byteArray[0] << 8) + byteArray[1]);
                shortArray[1] = (ushort)((byteArray[2] << 8) + byteArray[3]);

                // pack byte to  ushort ready to be write
                shortArray = ModbusDriverUtility.PackByteToregister(byteArray);

                // read back from device and unpack byte
                unpackArray = ModbusDriverUtility.UnpackRegisterToByte(shortArray, startaddress, len);

                Array.Reverse(unpackArray);

                // convert back to ushort - should be equal to original
                int value = BitConverter.ToInt32(unpackArray, 0);

                if (!value.Equals(dresultat) && !byteArrayExpected.Equals(byteArray))
                {
                    throw new XunitException($"Failed to convert Float {dresultat} from BE to LE - value found {value}");
                }
            }
        }

        [Fact]
        //pas fait
        public void ConversionInt32SWToBE()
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
        public void ConversionUInt32ToBEMinMax()
        {
            {
                // what actually comes from the device
                byte[] byteArrayExpected = { 0xFF, 0xFF, 0xFF, 0xFF };
                ushort[] shortArray = new ushort[2];
                byte[] unpackArray;
                int startaddress = 0;
                int len = 2;
                uint dresultat = 4294967295;

                byte[] byteArray;

                // convert to byte
                byteArray = BitConverter.GetBytes(dresultat);

                // then go big endian - do nothing it is already swapped
                Array.Reverse(byteArray);

                // pack byte to  ushort ready to be write
                shortArray = ModbusDriverUtility.PackByteToregister(byteArray);

                // read back from device and unpack byte
                unpackArray = ModbusDriverUtility.UnpackRegisterToByte(shortArray, startaddress, len);

                Array.Reverse(unpackArray);

                // convert back to ushort - should be equal to original
                uint value = BitConverter.ToUInt32(unpackArray, 0);

                if (!value.Equals(dresultat) && !byteArrayExpected.Equals(unpackArray))
                {
                    throw new XunitException($"Failed to convert Float {dresultat} from BE to LE - value found {value}");
                }
            }

            {
                // what actually comes from the device
                byte[] byteArrayExpected = { 0x00, 0x00, 0x00, 0x00 };
                ushort[] shortArray = new ushort[2];
                byte[] unpackArray;
                int startaddress = 0;
                int len = 2;
                uint dresultat = 0;

                byte[] byteArray;

                // convert to byte
                byteArray = BitConverter.GetBytes(dresultat);

                // then go big endian - do nothing it is already swapped
                Array.Reverse(byteArray);

                // pack byte to  ushort ready to be write
                shortArray = ModbusDriverUtility.PackByteToregister(byteArray);

                // read back from device and unpack byte
                unpackArray = ModbusDriverUtility.UnpackRegisterToByte(shortArray, startaddress, len);

                Array.Reverse(unpackArray);

                // convert back to ushort - should be equal to original
                uint value = BitConverter.ToUInt32(unpackArray, 0);

                if (!value.Equals(dresultat) && !byteArrayExpected.Equals(byteArray))
                {
                    throw new XunitException($"Failed to convert Float {dresultat} from BE to LE - value found {value}");
                }
            }
        }

        [Fact]
        public void ConversionUInt32ToBEAnyValue()
        {
            {
                // what should go the device 
                byte[] byteArrayExpected = { 0x00, 0x00, 0x00, 0x0F, };
                ushort[] shortArray = new ushort[2];
                byte[] unpackArray;
                int startaddress = 0;
                int len = 2;
                uint dresultat = 15;

                byte[] byteArray;

                // convert to byte
                byteArray = BitConverter.GetBytes(dresultat);

                // then go big endian - do nothing it is already swapped
                Array.Reverse(byteArray);

                // pack byte to  ushort ready to be write
                shortArray = ModbusDriverUtility.PackByteToregister(byteArray);

                // read back from device and unpack byte
                unpackArray = ModbusDriverUtility.UnpackRegisterToByte(shortArray, startaddress, len);

                Array.Reverse(unpackArray);

                // convert back to ushort - should be equal to original
                uint value = BitConverter.ToUInt32(unpackArray, 0);

                if (!value.Equals(dresultat) && !byteArrayExpected.Equals(byteArray))
                {
                    throw new XunitException($"Failed to convert Float {dresultat} from BE to LE - value found {value}");
                }
            }

            {
                // what should go the device 
                byte[] byteArrayExpected = { 0x01, 0xC1, 0xA2, 0x9F, };
                ushort[] shortArray = new ushort[2];
                byte[] unpackArray;
                int startaddress = 0;
                int len = 2;
                uint dresultat = 29467295;

                byte[] byteArray;

                // convert to byte
                byteArray = BitConverter.GetBytes(dresultat);

                // then go big endian - do nothing it is already swapped
                Array.Reverse(byteArray);

                // pack byte to  ushort ready to be write
                shortArray = ModbusDriverUtility.PackByteToregister(byteArray);

                // read back from device and unpack byte
                unpackArray = ModbusDriverUtility.UnpackRegisterToByte(shortArray, startaddress, len);

                Array.Reverse(unpackArray);

                // convert back to ushort - should be equal to original
                uint value = BitConverter.ToUInt32(unpackArray, 0);

                if (!value.Equals(dresultat) && !byteArrayExpected.Equals(byteArray))
                {
                    throw new XunitException($"Failed to convert Float {dresultat} from BE to LE - value found {value}");
                }
            }
        }

        [Fact]
        public void ConversionUInt32SBToBE()
        {
            {
                // what actually comes from the pc
                byte[] byteArrayExpected = { 0xA2, 0x9F, 0x01, 0xC1 };
                ushort[] shortArray = new ushort[2];
                byte[] resultat;
                int startaddress = 0;
                int len = 2;
                uint dresultat = 0x1234ABCD;
                uint x = dresultat;

                byte[] byteArray;

                byteArray = ModbusDriverUtility.GetUInt32FromLittleToBigEndianSB(dresultat);

                // pack byte to  ushort ready to be write
                shortArray = ModbusDriverUtility.PackByteToregister(byteArray);
                resultat = ModbusDriverUtility.UnpackRegisterToByte(shortArray, startaddress, len);

                // now get back the result 
                uint value = ModbusDriverUtility.GetUInt32FromBigToLittleEndianSB(resultat);

                if (!value.Equals(dresultat))
                {
                    throw new XunitException($"Failed to convert UInt32 {dresultat} from BE to LE - value found {value}");
                }
            }
        }

        [Fact]
        public void ConversionUInt32SWToBE()
        {
            {
                // what actually comes from the pc
                byte[] byteArrayExpected = { 0xA2, 0x9F, 0x01, 0xC1 };
                ushort[] shortArray = new ushort[2];
                byte[] resultat;
                int startaddress = 0;
                int len = 2;
                uint dresultat = 0x1234ABCD;
                uint x = dresultat;

                byte[] byteArray;

                byteArray = ModbusDriverUtility.GetUInt32FromLittleToBigEndianSW(dresultat);

                // pack byte to  ushort ready to be write
                shortArray = ModbusDriverUtility.PackByteToregister(byteArray);
                resultat = ModbusDriverUtility.UnpackRegisterToByte(shortArray, startaddress, len);

                // now get back the result 
                uint value = ModbusDriverUtility.GetUInt32FromBigToLittleEndianSW(resultat);

                if (!value.Equals(dresultat))
                {
                    throw new XunitException($"Failed to convert UInt32 {dresultat} from BE to LE - value found {value}");
                }
            }
        }

        [Fact]
        public void ConversionULongToBEMinMax()
        {
            {
                // what actually comes from the device
                ushort[] shortArray = new ushort[4];
                byte[] resultat;
                int startaddress = 0;
                int len = 4;
                ulong dresultat = ulong.MaxValue;

                //this is little endian
                byte[] byteArray = ModbusDriverUtility.GetULongFromLittleToBigEndian(dresultat); ;

                // pack byte to ushort ready to be write
                shortArray = ModbusDriverUtility.PackByteToregister(byteArray);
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

                //this is little endian
                byte[] byteArray = ModbusDriverUtility.GetULongFromLittleToBigEndian(dresultat); ;

                // pack byte to ushort ready to be write
                shortArray = ModbusDriverUtility.PackByteToregister(byteArray);
                resultat = ModbusDriverUtility.UnpackRegisterToByte(shortArray, startaddress, len);
                ulong value = ModbusDriverUtility.GetULongFromBigToLittleEndian(resultat);

                if (!value.Equals(dresultat))
                {
                    throw new XunitException($"Failed to convert ULong {dresultat} from BE to LE - value found {value}");
                }
            }
        }

        [Fact]
        public void ConversionULongToBEAnyValue()
        {
            {
                // what actually comes from the device
                ushort[] shortArray = new ushort[4];
                byte[] resultat;
                int startaddress = 0;
                int len = 4;
                ulong dresultat = 987654321234;

                //this is little endian
                byte[] byteArray = ModbusDriverUtility.GetULongFromLittleToBigEndian(dresultat); ;

                // pack byte to ushort ready to be write
                shortArray = ModbusDriverUtility.PackByteToregister(byteArray);
                resultat = ModbusDriverUtility.UnpackRegisterToByte(shortArray, startaddress, len);
                ulong value = ModbusDriverUtility.GetULongFromBigToLittleEndian(resultat);

                if (!value.Equals(dresultat))
                {
                    throw new XunitException($"Failed to convert ULong {dresultat} from BE to LE - value found {value}");
                }
            }
        }

        [Fact]
        public void ConversionLongtoBEMinMax()
        {
            {
                // what actually comes from the device
                ushort[] shortArray = new ushort[4];
                byte[] resultat;
                int startaddress = 0;
                int len = 4;
                long dresultat = long.MaxValue;

                //this is little endian
                byte[] byteArray = ModbusDriverUtility.GetLongFromLittleToBigEndian(dresultat); ;

                // pack byte to ushort ready to be write
                shortArray = ModbusDriverUtility.PackByteToregister(byteArray);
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

                //this is little endian
                byte[] byteArray = ModbusDriverUtility.GetLongFromLittleToBigEndian(dresultat); ;

                // pack byte to ushort ready to be write
                shortArray = ModbusDriverUtility.PackByteToregister(byteArray);
                resultat = ModbusDriverUtility.UnpackRegisterToByte(shortArray, startaddress, len);
                long value = ModbusDriverUtility.GetLongFromBigToLittleEndian(resultat);

                if (!value.Equals(dresultat))
                {
                    throw new XunitException($"Failed to convert Long {dresultat} from BE to LE - value found {value}");
                }
            }
        }

        [Fact]
        public void ConversionLongtoBEAnyValue()
        {
            {
                // what actually comes from the device
                ushort[] shortArray = new ushort[4];
                byte[] resultat;
                int startaddress = 0;
                int len = 4;
                long dresultat = 123456789123;

                //this is little endian
                byte[] byteArray = ModbusDriverUtility.GetLongFromLittleToBigEndian(dresultat); ;

                // pack byte to ushort ready to be write
                shortArray = ModbusDriverUtility.PackByteToregister(byteArray);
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

                //this is little endian
                byte[] byteArray = ModbusDriverUtility.GetLongFromLittleToBigEndian(dresultat); ;

                // pack byte to ushort ready to be write
                shortArray = ModbusDriverUtility.PackByteToregister(byteArray);
                resultat = ModbusDriverUtility.UnpackRegisterToByte(shortArray, startaddress, len);
                long value = ModbusDriverUtility.GetLongFromBigToLittleEndian(resultat);

                if (!value.Equals(dresultat))
                {
                    throw new XunitException($"Failed to convert Long {dresultat} from BE to LE - value found {value}");
                }
            }
        }

        [Fact]
        public void ConversionDoubletoBEMinMax()
        {
            {
                // what actually comes from the device
                byte[] byteArray;
                ushort[] shortArray = new ushort[4];
                byte[] resultat;
                int startaddress = 0;
                int len = 4;
                double dresultat = double.MaxValue;

                //this is little endian
                byteArray = ModbusDriverUtility.GetDoubleFromLittleToBigEndian(dresultat); ;

                // pack byte to ushort ready to be write
                shortArray = ModbusDriverUtility.PackByteToregister(byteArray);
                resultat = ModbusDriverUtility.UnpackRegisterToByte(shortArray, startaddress, len);
                double value = ModbusDriverUtility.GetDoubleFromBigToLittleEndian(resultat);

                if (!value.Equals(dresultat))
                {
                    throw new XunitException("Failed to convert double {dresultat} from BE to LE - value found {value}");
                }
            }
            {
                // what actually comes from the device
                byte[] byteArray;
                ushort[] shortArray = new ushort[4];
                byte[] resultat;
                int startaddress = 0;
                int len = 4;
                double dresultat = double.MinValue;

                //this is little endian
                byteArray = ModbusDriverUtility.GetDoubleFromLittleToBigEndian(dresultat); ;

                // pack byte to ushort ready to be write
                shortArray = ModbusDriverUtility.PackByteToregister(byteArray);
                resultat = ModbusDriverUtility.UnpackRegisterToByte(shortArray, startaddress, len);
                double value = ModbusDriverUtility.GetDoubleFromBigToLittleEndian(resultat);

                if (!value.Equals(dresultat))
                {
                    throw new XunitException("Failed to convert double {dresultat} from BE to LE - value found {value}");
                }
            }
        }
    }
}
