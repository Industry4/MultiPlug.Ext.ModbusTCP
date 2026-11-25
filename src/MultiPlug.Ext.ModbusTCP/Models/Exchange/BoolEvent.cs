using System.Runtime.Serialization;
using MultiPlug.Base.Exchange;

namespace MultiPlug.Ext.ModbusTCP.Models.Exchange
{
    public class BoolEvent : Event
    {
        [DataMember]
        public string TrueValue { get; set; } = string.Empty;
        [DataMember]
        public string FalseValue { get; set; } = string.Empty;

        public static bool Merge(BoolEvent theMerged, BoolEvent theMergeFrom)
        {
            if (theMergeFrom.TrueValue != null && theMergeFrom.TrueValue != theMerged.TrueValue)
            {
                theMerged.TrueValue = theMergeFrom.TrueValue;
            }

            if (theMergeFrom.FalseValue != null && theMergeFrom.FalseValue != theMerged.FalseValue)
            {
                theMerged.FalseValue = theMergeFrom.FalseValue;
            }

            return Event.Merge(theMerged, theMergeFrom);
        }
    }
}
