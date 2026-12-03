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

        private ModbusSlaveStorage m_Storage;

        public ModbusSlaveCoilInput()
        {
            // For Serialization
        }

        internal ModbusSlaveCoilInput(string theId, ModbusSlaveStorage theStorage)
        {
            Id = theId;
            m_Storage = theStorage;
            Description = "Coil Input";
            Address = 0;
            Subscriptions = new BoolSubscription[0];
        }

        internal void UpdateProperties(ModbusSlaveCoilInput theNewProperties)
        {
            if (theNewProperties.Description != null && Description != theNewProperties.Description)
            {
                Description = theNewProperties.Description;
            }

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
                        Search = Subscriptions.FirstOrDefault(Subscription => Subscription.Guid == NewBoolSubscription.Guid);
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

                if (SubscriptionsUpdatedFlag)
                {
                    SubscriptionsUpdated?.Invoke();
                }
            }
        }

        private void OnBoolValueUpdated(bool isTrue)
        {
            m_Storage.CoilInputs.WritePoints(Address.Value, new bool[] { isTrue });
        }

        internal bool Delete(string theSubscriptionGuid)
        {
            var Search = Subscriptions.FirstOrDefault(Subscription => Subscription.Guid == theSubscriptionGuid);

            if(Search != null)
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
