using System;
using System.Collections.Generic;
using System.Linq;
using MultiPlug.Base.Exchange;
using MultiPlug.Ext.ModbusTCP.Models.Components;

namespace MultiPlug.Ext.ModbusTCP.Components.ModbusSlave
{
    public class ModbusSlaveHoldingRegister : ModbusSlaveHoldingRegisterProperties
    {
        internal event Action EventsUpdated;
        internal event Action SubscriptionsUpdated;

        public ModbusSlaveHoldingRegister()
        {
            // For Serialization
        }

        internal ModbusSlaveHoldingRegister(string theId)
        {
            Id = theId;
            Address = 0;
            Points = 0;
            Event = new Event()
            {
                Guid = Guid.NewGuid().ToString()
            };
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


        internal void SetValue(ushort[] points)
        {

        }

        internal bool Delete(string theSubscriptionGuid)
        {
            var Search = Subscriptions.FirstOrDefault(Subscription => Subscription.Guid == theSubscriptionGuid);

            if (Search != null)
            {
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
