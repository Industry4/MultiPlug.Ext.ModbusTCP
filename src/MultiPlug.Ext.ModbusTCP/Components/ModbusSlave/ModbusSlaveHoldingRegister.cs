using System;
using System.Collections.Generic;
using System.Linq;
using MultiPlug.Base.Exchange;
using MultiPlug.Ext.ModbusTCP.Components.Utils;
using MultiPlug.Ext.ModbusTCP.Models.Components;

namespace MultiPlug.Ext.ModbusTCP.Components.ModbusSlave
{
    public class ModbusSlaveHoldingRegister : ModbusSlaveHoldingRegisterProperties
    {
        internal event Action EventsUpdated;
        internal event Action SubscriptionsUpdated;

        private ModbusSlaveStorage m_Storage;
        private bool m_PreventEvent = false;

        public string CurrentValue { get; private set; } = string.Empty;

        public ModbusSlaveHoldingRegister()
        {
            // For Serialization
        }

        internal ModbusSlaveHoldingRegister(string theId, ModbusSlaveStorage theStorage)
        {
            Id = theId;
            m_Storage = theStorage;
            Address = 0;
            Points = 0;
            Event = new Event()
            {
                Guid = Guid.NewGuid().ToString()
            };
            Event.CachedPayload = new Func<Payload>(OnCachedEvent);
            Subscriptions = new Subscription[0];
        }

        internal void UpdateProperties(ModbusSlaveHoldingRegisterProperties theNewProperties)
        {
            if (theNewProperties.Address != null && Address != theNewProperties.Address)
            {
                Address = theNewProperties.Address;
            }

            if (theNewProperties.Points != null && Points != theNewProperties.Points)
            {
                Points = theNewProperties.Points;
            }

            if (theNewProperties.Event != null && Event != theNewProperties.Event)
            {
                if (Event.Merge(Event, theNewProperties.Event))
                {
                    EventsUpdated?.Invoke();
                }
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

                if (points.Length <= Points.Value) {
                    m_PreventEvent = true;
                    m_Storage.HoldingRegisters.WritePoints(Address.Value, points);
                    m_PreventEvent = false;

                    Read();
                }
                else
                {
                    // ERROR - Not enough space to store string
                }
            }
        }

        private Payload OnCachedEvent()
        {
            return new Payload(Event.Id, new PayloadSubject[]
            {
                new PayloadSubject(Event.Subjects[0], CurrentValue)
            });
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
            var Points = m_Storage.HoldingRegisters.ReadPoints(Address.Value, base.Points.Value);
            string value = Conversions.UShortArrayToString(Points);
            int index = value.IndexOf(char.MinValue); // Remove Null
            if(index != -1)
            {
                value = value.Substring(0, index);
            }

            CurrentValue = value;
        }

        internal void OnExternalWrite()
        {
            if(m_PreventEvent)
            {
                return;
            }

            Read();
            Console.WriteLine("Event" + Event.Id);

            Event.Invoke(new Payload(Event.Id, new PayloadSubject[]
            {
                new PayloadSubject(Event.Subjects[0], CurrentValue)
            }));
        }
    }
}
