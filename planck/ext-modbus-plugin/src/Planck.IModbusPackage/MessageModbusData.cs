//-----------------------------------------------------------------------
// <copyright file="MessageModbusData.cs" company="Schlumberger">
//  (c) Copyright Schlumberger, unpublished work. This computer program includes confidential, 
//  proprietary information and is a trade secret of Schlumberger. All use, disclosure, 
//  or reproduction is prohibited unless authorized in writing by an officer of Schlumberger. 
//  All Rights Reserved.
// </copyright>
//-----------------------------------------------------------------------

namespace Slb.Planck.Modbus.IModbusPackage
{
    /// <summary>
    /// MessageData Class
    /// </summary>
    public class MessageModbusData
    {
        /// <summary>
        /// Constructor 
        /// </summary>
        public MessageModbusData()
        {
        }

        /// <summary>
        /// Gets or sets the name of the  PropertyName
        /// </summary>
        public string PropertyName { get; set; }

        /// <summary>
        /// Gets or sets UTC Now time 
        /// </summary>
        /// 
        public object UtcNow { get; set; }

        /// <summary>
        /// Gets or sets reason for message 
        /// </summary>
        public object Reason { get; set; }

        /// <summary>
        /// Gets or sets uuid of pool set 
        /// </summary>
        public object PollIdentifier { get; set; }

        /// <summary>
        /// Gets or sets function code 
        /// </summary>
        public object FunctionCode { get; set; }
    }
}
