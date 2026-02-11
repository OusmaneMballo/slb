//-----------------------------------------------------------------------
// <copyright file="Channel.cs" company="Schlumberger">
//  (c) Copyright Schlumberger, unpublished work. This computer program includes confidential, 
//  proprietary information and is a trade secret of Schlumberger. All use, disclosure, 
//  or reproduction is prohibited unless authorized in writing by an officer of Schlumberger. 
//  All Rights Reserved.
// </copyright>
//-----------------------------------------------------------------------

namespace Slb.Planck.Modbus.IModbusPackage
{
    /// <summary>
    /// Channel
    /// </summary>
    /// <typeparam name="TMessage">message to published</typeparam>
    public class Channel<TMessage>
    {
        /// <summary>
        /// Gets or sets channel message loader
        /// </summary>
        public TMessage MessageLoad { get; set; }
    }
}
