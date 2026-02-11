using System;
using System.Security.Cryptography;

namespace Slb.Planck.Modbus.ModbusDriver
{
    public static class XmlParserHelper
    {
        private static RandomNumberGenerator _randomGenerator = RandomNumberGenerator.Create();

        /// <summary>
        /// generate a unique identifier
        /// This method gets 4 random numbers, puts them in a 4 byte array and then base64’s the array. 
        /// </summary>
        /// <returns>string</returns>
        public static string GenerateUniqueID()
        {
            byte[] buffer = GetRandom(4);
            return Convert.ToBase64String(buffer);
        }

        /// <summary>
        /// This is used by all Unique identifier examples
        /// </summary>
        /// <param name="size">size of byte array</param> 
        /// <returns>byte []</returns>
        public static byte[] GetRandom(int size)
        {
            byte[] buffer = new byte[size];
            _randomGenerator.GetBytes(buffer);
            return buffer;
        }

        /// <summary>
        /// Check validity of function  register
        /// </summary>
        /// <param name="functionRegister">function register</param>
        /// <param name="modbusfunctioncode">modbus function code</param>
        /// <returns>bool</returns>
        public static bool IsValidFunctionRegister(string functionRegister, ref int modbusfunctioncode)
        {
            bool result = false;

            // Read Write register 16 bits - function code 3
            const string holding = "HOLDING";

            // Read-Only register 16 bits - function code 4
            const string input = "INPUT";

            // Read Write single bit - function code 1
            const string coil = "COIL";

            // Read single bit - function code 2
            const string discrete = "DISCRETE";

            // Convert into uppercase
            string upperfunctionRegister = functionRegister.ToUpper();

            if (upperfunctionRegister.Contains(holding))
            {
                modbusfunctioncode = 3;
                result = true;
            }
            else if (upperfunctionRegister.Contains(input))
            {
                modbusfunctioncode = 4;
                result = true;
            }
            else if (upperfunctionRegister.Contains(coil))
            {
                modbusfunctioncode = 1;
                result = true;
            }
            else if (upperfunctionRegister.Contains(discrete))
            {
                modbusfunctioncode = 2;
                result = true;
            }

            return result;
        }
    }
}
