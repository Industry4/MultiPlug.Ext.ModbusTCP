using System;
using System.Collections.Generic;
using System.Linq;
using MultiPlug.Ext.ModbusTCP.Models.Components;
using MultiPlug.Ext.ModbusTCP.Models.Exchange;

namespace MultiPlug.Ext.ModbusTCP.Components.ModbusSlave
{
    public class ModbusSlaveCoilInput : ModbusSlaveCoilInputProperties
    {
        internal event Action SubscriptionsUpdated;

        public ModbusSlaveCoilInput()
        {
            // For Serialization
        }

        internal ModbusSlaveCoilInput(string theId)
        {
            Id = theId;
            Address = 0;
            Subscriptions = new BoolSubscription[0];
        }

        internal void UpdateProperties(ModbusSlaveCoilInput theNewProperties)
        {
            if (theNewProperties.Address != null && Address != theNewProperties.Address)
            {
                Address = theNewProperties.Address;
            }

            if (theNewProperties.Subscriptions != null)
            {
                bool SubscriptionsUpdatedFlag = false;

                List<BoolSubscription> NewBoolSubscriptions = new List<BoolSubscription>();

                foreach (BoolSubscription NewBoolSubscription in theNewProperties.Subscriptions)
                {
                    BoolSubscription Search = null;

                    if (string.IsNullOrEmpty(NewBoolSubscription.Guid))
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

                if (SubscriptionsUpdatedFlag)
                {
                    SubscriptionsUpdated?.Invoke();
                }
            }
        }
    }
}
