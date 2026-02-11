//-----------------------------------------------------------------------
// <copyright file="EventSubscription.cs" company="Schlumberger">
//  (c) Copyright Schlumberger, unpublished work. This computer program includes confidential, 
//  proprietary information and is a trade secret of Schlumberger. All use, disclosure, 
//  or reproduction is prohibited unless authorized in writing by an officer of Schlumberger. 
//  All Rights Reserved.
// </copyright>
//-----------------------------------------------------------------------

using System;

namespace Slb.Planck.Modbus.IModbusPackage
{
    /// <summary>
    /// EventSubscription
    /// </summary>
    /// <typeparam name="TChannel">On which channel to publish message</typeparam>
    /// <typeparam name="TMessage">message to published</typeparam>
    public class EventSubscription<TChannel, TMessage>
        where TChannel : Channel<TMessage>
    {
        private readonly Action<TChannel> _subscribeAction;

        /// <summary>
        /// Message to unsubscribe - Channel which message
        /// </summary>
        /// <param name="delAction">delegate</param>
        public EventSubscription(Action<TChannel> delAction)
        {
            if (delAction != null)
            {
                this._subscribeAction = delAction;
            }
            else
            {
                throw new ArgumentNullException(nameof(delAction));
            }
        }

        /// <summary>
        /// Execute - Channel which message
        /// </summary>
        /// <param name="channel">delegate</param>
        public void Execute(TChannel channel)
        {
            _subscribeAction(channel);
        }
    }
}
