//-----------------------------------------------------------------------
// <copyright file="ModbusEventAggregator.cs" company="Schlumberger">
//  (c) Copyright Schlumberger, unpublished work. This computer program includes confidential, 
//  proprietary information and is a trade secret of Schlumberger. All use, disclosure, 
//  or reproduction is prohibited unless authorized in writing by an officer of Schlumberger. 
//  All Rights Reserved.
// </copyright>
//-----------------------------------------------------------------------

using System;
using System.Collections;
using System.Collections.Generic;

namespace Slb.Planck.Modbus.IModbusPackage;

public class ModbusEventAggregator
{
        // ensure a singleton instance
        private static ModbusEventAggregator _eventAgg = new ModbusEventAggregator();

        // Dictionary of message list
        private readonly IDictionary<System.Type, IList> _messageList;

        /// <summary>
        /// Constructor
        /// </summary>
        private ModbusEventAggregator()
        {
            _messageList = new Dictionary<System.Type, IList>();
        }

        /// <summary>
        /// Create instance
        /// </summary>
        /// <returns>ModbusEventAggregator</returns>
        public static ModbusEventAggregator CreateInstance()
        {
            return _eventAgg;
        }

        /// <summary>
        /// Message to publish - Channel which message
        /// </summary>
        /// <typeparam name="TChannel">On which channel to publish message</typeparam>
        /// <typeparam name="TMessage">message to published</typeparam>
        /// <param name="channel">channel on which message is going to be published.</param>
        /// <param name="message">message.</param>
        public void Publish<TChannel, TMessage>(TChannel channel, TMessage message)
            where TChannel : Channel<TMessage>
        {
            if ((channel != null) && (null != message))
            {
                channel.MessageLoad = message;

                System.Type messageType = channel.GetType();

                if (_messageList.ContainsKey(messageType))
                {
                    foreach (EventSubscription<TChannel, TMessage> s in (List<EventSubscription<TChannel, TMessage>>)_messageList[messageType])
                    {
                        s.Execute(channel);
                    }
                }
            }
            else
            {
                throw new InvalidOperationException("ModbusEventAggregator: Publish Error");
            }
        }

        /// <summary>
        /// Message to subscribe - Channel which message
        /// </summary>
        /// <typeparam name="TChannel">On which channel to publish message</typeparam>
        /// <typeparam name="TMessage">message to published</typeparam>
        /// <param name="channelDelegate">Channel delegate.</param>
        public void Subscribe<TChannel, TMessage>(Action<TChannel> channelDelegate)
            where TChannel : Channel<TMessage>
        {
            EventSubscription<TChannel, TMessage> subscriptionToken = new EventSubscription<TChannel, TMessage>(channelDelegate);

            System.Type channelType = typeof(TChannel);
            if (_messageList.ContainsKey(channelType))
            {
                _messageList[channelType].Add(subscriptionToken);
            }
            else
            {
                _messageList.Add(channelType, new List<EventSubscription<TChannel, TMessage>>() { subscriptionToken });
            }
        }

        /// <summary>
        /// Message to unsubscribe - Channel which message
        /// </summary>
        /// <typeparam name="TChannel">On which channel to publish message</typeparam>
        /// <typeparam name="TMessage">message to published</typeparam>
        /// <param name="channelDelegate">Channel delegate.</param>
        public void Unsubscribe<TChannel, TMessage>(Action<TChannel> channelDelegate)
             where TChannel : Channel<TMessage>
        {
            EventSubscription<TChannel, TMessage> subscriptionToken = new EventSubscription<TChannel, TMessage>(channelDelegate);

            System.Type channelType = typeof(TChannel);

            if (_messageList.ContainsKey(channelType))
            {
                if (_messageList[channelType].Contains(subscriptionToken))
                {
                    _messageList[channelType].Remove(subscriptionToken);
                }
                else
                {
                    throw new InvalidOperationException("ModbusEventAggregator: Unsubscribe Error - Subscription does not exist");
                }
            }
        }
}
