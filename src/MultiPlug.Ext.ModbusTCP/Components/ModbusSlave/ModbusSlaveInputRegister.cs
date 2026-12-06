using System;
using System.Collections.Generic;
using System.Linq;
using MultiPlug.Base.Exchange;
using MultiPlug.Ext.ModbusTCP.Components.Utils;
using MultiPlug.Ext.ModbusTCP.Diagnostics;
using MultiPlug.Ext.ModbusTCP.Models.Components;

namespace MultiPlug.Ext.ModbusTCP.Components.ModbusSlave
{
    public class ModbusSlaveInputRegister : ModbusSlaveInputRegisterProperties
    {
        internal event Action SubscriptionsUpdated;
        internal event Action<EventLogEntryCodes, string[]> LogAlways;
#pragma warning disable 67
        internal event Action<EventLogEntryCodes, string[]> LogBasic;
#pragma warning restore 67
        internal event Action<EventLogEntryCodes, string[]> LogVerbose;

        private ModbusSlaveStorage m_Storage;
        public string CurrentValue { get; private set; } = string.Empty;

        public ModbusSlaveInputRegister()
        {
            // For Serialization
        }

        internal ModbusSlaveInputRegister(string theId, ModbusSlaveStorage theStorage)
        {
            Id = theId;
            m_Storage = theStorage;
            Description = "Input Register";
            Address = 0;
            Points = 0;
            Subscriptions = new Subscription[0];
        }

        internal void UpdateProperties(ModbusSlaveInputRegisterProperties theNewProperties)
        {
            if (theNewProperties.Description != null && Description != theNewProperties.Description)
            {
                Description = theNewProperties.Description;
            }
            if (theNewProperties.Address != null && Address != theNewProperties.Address)
            {
                Address = theNewProperties.Address;
            }

            if (theNewProperties.Points != null && Points != theNewProperties.Points)
            {
                Points = theNewProperties.Points;
            }

            if (theNewProperties.Subscriptions != null)
            {
                bool SubscriptionsUpdatedFlag = false;

                List<Subscription> NewSubscriptions = new List<Subscription>();

                foreach (Subscription NewSubscription in theNewProperties.Subscriptions)
                {
                    Subscription Search = null;

                    if (string.IsNullOrEmpty(NewSubscription.Guid))
                    {
                        NewSubscription.Guid = Guid.NewGuid().ToString();
                    }
                    else
                    {
                        Search = Subscriptions.FirstOrDefault(ds => ds.Guid == NewSubscription.Guid);
                    }

                    if (Search == null)
                    {
                        Search = new Subscription
                        {
                            Guid = string.Copy(NewSubscription.Guid)
                        };

                        Search.Event += OnSubscriptionEvent;

                        NewSubscriptions.Add(Search);
                    }

                    if (Subscription.Merge(Search, NewSubscription))
                    {
                        SubscriptionsUpdatedFlag = true;
                    }
                }

                if (NewSubscriptions.Count() > 0)
                {
                    var list = Subscriptions.ToList();
                    list.AddRange(NewSubscriptions);
                    Subscriptions = list.ToArray();
                    SubscriptionsUpdatedFlag = true;
                }

                if (SubscriptionsUpdatedFlag)
                {
                    SubscriptionsUpdated?.Invoke();
                }
            }
        }

        private void OnSubscriptionEvent(SubscriptionEvent theEvent)
        {
            foreach (var Subject in theEvent.PayloadSubjects)
            {
                var points = Conversions.StringToUShortArray(Subject.Value + char.MinValue); // Add Null

                if (points.Length <= Points.Value)
                {
                    m_Storage.InputRegisters.WritePoints(Address.Value, points);

                    Read();
                }
                else
                {
                    LogAlways?.Invoke(EventLogEntryCodes.ModbusSlaveInputRegisterWriteTooLarge, new string[] { Points.Value.ToString(), points.Length.ToString() });
                    LogVerbose?.Invoke(EventLogEntryCodes.ModbusSlaveInputRegisterWriteTooLargeValue, new string[] { Subject.Value });
                }
            }
        }

        internal bool Delete(string theSubscriptionGuid)
        {
            var Search = Subscriptions.FirstOrDefault(Subscription => Subscription.Guid == theSubscriptionGuid);

            if (Search != null)
            {
                var list = Subscriptions.ToList();
                list.Remove(Search);
                Search.Event -= OnSubscriptionEvent;
                Subscriptions = list.ToArray();
                SubscriptionsUpdated?.Invoke();
                return true;
            }

            return false;
        }

        private void Read()
        {
            var Points = m_Storage.InputRegisters.ReadPoints(Address.Value, base.Points.Value);
            string value = Conversions.UShortArrayToString(Points);
            int index = value.IndexOf(char.MinValue); // Remove Null
            if (index != -1)
            {
                value = value.Substring(0, index);
            }

            CurrentValue = value;
        }
    }
}
