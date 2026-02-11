//-----------------------------------------------------------------------
// <copyright file="ModbusServerMessage.cs" company="Schlumberger">
//  (c) Copyright Schlumberger, unpublished work. This computer program includes confidential, 
//  proprietary information and is a trade secret of Schlumberger. All use, disclosure, 
//  or reproduction is prohibited unless authorized in writing by an officer of Schlumberger. 
//  All Rights Reserved.
// </copyright>
//-----------------------------------------------------------------------

namespace Slb.Planck.Modbus.IModbusPackage
{
    /// <summary>
    /// ModbusServerMessage
    /// </summary>
    public class ModbusServerMessage
    {
        /// <summary>
        /// Constructor
        /// </summary>
        public ModbusServerMessage(string serverName)
        {
            ServerName = serverName;
        }

        /// <summary>
        /// Gets or sets Name
        /// </summary>
        public string ServerName { get; set; }

        /// <summary>
        /// Publish event
        /// </summary>
        /// <typeparam name="TChannel">On which channel to publish message</typeparam>
        /// <typeparam name="TMessage">message to published</typeparam>
        /// <param name="channel">channel on which message is going to be published.</param>
        /// <param name="message">message.</param>/// 
        public void PublishEvent<TChannel, TMessage>(TChannel channel, TMessage message)
            where TChannel : Channel<TMessage>
        {
            ModbusEventAggregator.CreateInstance().Publish<TChannel, TMessage>(channel, message);
        }
    }
}
