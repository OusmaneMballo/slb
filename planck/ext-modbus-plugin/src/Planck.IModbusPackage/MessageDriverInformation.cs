//-----------------------------------------------------------------------
// <copyright file="MessageDriverInformation.cs" company="Schlumberger">
//  (c) Copyright Schlumberger, unpublished work. This computer program includes confidential, 
//  proprietary information and is a trade secret of Schlumberger. All use, disclosure, 
//  or reproduction is prohibited unless authorized in writing by an officer of Schlumberger. 
//  All Rights Reserved.
// </copyright>
//-----------------------------------------------------------------------

namespace Slb.Planck.Modbus.IModbusPackage
{
    /// <summary>
    /// MessageDriverException Class
    /// </summary>
    public class MessageDriverInformation
    {
        /// <summary>
        /// Constructor 
        /// </summary>
        public MessageDriverInformation()
        {
        }

        /// <summary>
        /// Gets or sets Property Name  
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
    }
}
