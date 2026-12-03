using MultiPlug.Ext.ModbusTCP.Components.Utils;
using MultiPlug.Ext.ModbusTCP.Models.Components;
using MultiPlug.Ext.ModbusTCP.Models.Exchange;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MultiPlug.Ext.ModbusTCP.Components.ModbusSlave
{
    public class ModbusSlaveCoilDiscrete : ModbusSlaveCoilDiscreteProperties
    {
        internal event Action EventsUpdated;
        internal event Action SubscriptionsUpdated;

        private ModbusSlaveStorage m_Storage;
        private bool m_PreventEvent = false;

        private bool m_CurrentValue;

        public ModbusSlaveCoilDiscrete()
        {
            // For Serialization
        }

        internal ModbusSlaveCoilDiscrete(string theId, ModbusSlaveStorage theStorage)
        {
            Id = theId;
            m_Storage = theStorage;
            Address = 0;
            Event = new BoolEvent()
            {
                Guid = Guid.NewGuid().ToString()
            };
            Subscriptions = new BoolSubscription[0];
        }

        internal void UpdateProperties(ModbusSlaveCoilDiscrete theNewProperties)
        {
            if(theNewProperties.Address != null && Address != theNewProperties.Address)
            {
                Address = theNewProperties.Address;
            }

            if(theNewProperties.Event != null && Event != theNewProperties.Event)
            {
                if(BoolEvent.Merge(Event, theNewProperties.Event))
                {
                    EventsUpdated?.Invoke();
                }
            }

            if(theNewProperties.Subscriptions != null)
            {
                bool SubscriptionsUpdatedFlag = false;

                List<BoolSubscription> NewBoolSubscriptions = new List<BoolSubscription>();

                foreach (BoolSubscription NewBoolSubscription in theNewProperties.Subscriptions)
                {
                    BoolSubscription Search = null;

                    if (string.IsNullOrEmpty( NewBoolSubscription.Guid))
                    {
                        NewBoolSubscription.Guid = Guid.NewGuid().ToString();
                    }
                    else
                    {
                        Search = Subscriptions.FirstOrDefault(ds => ds.Guid == NewBoolSubscription.Guid);
                    }

                    if (Search == null)
                    {
                        Search = new BoolSubscription
                        {
                            Guid = string.Copy(NewBoolSubscription.Guid)
                        };

                        Search.BoolValue += OnBoolValueUpdated;

                        NewBoolSubscriptions.Add(Search);
                    }

                    if (BoolSubscription.Merge(Search, NewBoolSubscription))
                    {
                        SubscriptionsUpdatedFlag = true;
                    }
                }

                if (NewBoolSubscriptions.Count() > 0)
                {
                    var list = Subscriptions.ToList();
                    list.AddRange(NewBoolSubscriptions);
                    Subscriptions = list.ToArray();
                    SubscriptionsUpdatedFlag = true;
                }

                if(SubscriptionsUpdatedFlag)
                {
                    SubscriptionsUpdated?.Invoke();
                }
            }
        }

        private void OnBoolValueUpdated(bool isTrue)
        {
            m_PreventEvent = true;
            m_Storage.CoilDiscretes.WritePoints(Address.Value, new bool[] { isTrue });
            m_PreventEvent = false;
        }

        internal void OnExternalWrite(bool isTrue)
        {
            if (m_PreventEvent)
            {
                return;
            }

            if (m_CurrentValue != isTrue)
            {
                m_CurrentValue = isTrue;

                Event.Invoke(new Base.Exchange.Payload(Event.Id, new Base.Exchange.PayloadSubject[]
                {
                    new Base.Exchange.PayloadSubject(Event.Subjects[0], m_CurrentValue ? Event.TrueValue : Event.FalseValue)
                }));
            }
        }

        internal bool Delete(string theSubscriptionGuid)
        {
            var Search = Subscriptions.FirstOrDefault(Subscription => Subscription.Guid == theSubscriptionGuid);

            if (Search != null)
            {
                Search.BoolValue -= OnBoolValueUpdated;
                var list = Subscriptions.ToList();
                list.Remove(Search);
                Subscriptions = list.ToArray();
                SubscriptionsUpdated?.Invoke();
                return true;
            }

            return false;
        }
    }
}
