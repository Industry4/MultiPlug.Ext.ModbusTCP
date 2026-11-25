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
    }
}
