using System;
using System.Runtime.Serialization;
using MultiPlug.Base.Exchange;

namespace MultiPlug.Ext.ModbusTCP.Models.Exchange
{
    public class BoolSubscription : Subscription
    {
        [DataMember]
        public string TrueValue { get; set; }
        [DataMember]
        public string FalseValue { get; set; }

        internal event Action<bool> BoolValue;

        internal BoolSubscription()
        {
            this.Event += OnEvent;
        }

        public static bool Merge(BoolSubscription theMerged, BoolSubscription theMergeFrom)
        {
            if (theMergeFrom.TrueValue != null && theMergeFrom.TrueValue != theMerged.TrueValue)
            {
                theMerged.TrueValue = theMergeFrom.TrueValue;
            }

            if (theMergeFrom.FalseValue != null && theMergeFrom.FalseValue != theMerged.FalseValue)
            {
                theMerged.FalseValue = theMergeFrom.FalseValue;
            }

            return Base.Exchange.Subscription.Merge(theMerged, theMergeFrom);
        }

        private void OnEvent(Base.Exchange.SubscriptionEvent theEvent)
        {
            foreach (var Subject in theEvent.PayloadSubjects)
            {
                if (Subject.Value.Equals(TrueValue, StringComparison.OrdinalIgnoreCase))
                {

                    BoolValue?.Invoke(true);
                    return;
                }

                if (string.IsNullOrEmpty(FalseValue) == false && Subject.Value.Equals(FalseValue, StringComparison.OrdinalIgnoreCase))
                {
                    BoolValue?.Invoke(false);
                    return;
                }
            }
            if (string.IsNullOrEmpty(FalseValue))
            {
                BoolValue?.Invoke(false);
            }
        }
    }
}
