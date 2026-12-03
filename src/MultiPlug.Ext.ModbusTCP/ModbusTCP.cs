using System.Collections.Generic;
using MultiPlug.Base.Exchange;
using MultiPlug.Ext.ModbusTCP.Controllers.Settings;
using MultiPlug.Ext.ModbusTCP.Models.Load;
using MultiPlug.Ext.ModbusTCP.Properties;
using MultiPlug.Extension.Core;
using MultiPlug.Extension.Core.Http;

namespace MultiPlug.Ext.ModbusTCP
{
    public class ModbusTCP : MultiPlugExtension
    {
        private List<LoadModel> m_Load = new List<LoadModel>();

        public ModbusTCP()
        {
            Core.Instance.SubscriptionsUpdated += OnSubscriptionsUpdated;
            Core.Instance.EventsUpdated += OnEventsUpdated;

            MultiPlugServices.Logging.RegisterDefinitions(Diagnostics.EventLogDefinitions.DefinitionsId, Diagnostics.EventLogDefinitions.Definitions, true);

            Core.Instance.MultiPlugServices = MultiPlugServices;
        }

        private void OnEventsUpdated()
        {
            MultiPlugActions.Extension.Updates.Events();
        }

        public override Event[] Events
        {
            get
            {
                return Core.Instance.Events;
            }
        }

        private void OnSubscriptionsUpdated()
        {
            MultiPlugActions.Extension.Updates.Subscriptions();
        }

        public override Subscription[] Subscriptions
        {
            get
            {
                return Core.Instance.Subscriptions;
            }
        }

        public override RazorTemplate[] RazorTemplates
        {
            get
            {
                return new RazorTemplate[]
                {
                    new RazorTemplate(Templates.SettingsNavigation, Resources.SettingsNavigation),
                    new RazorTemplate(Templates.SettingsNotFound, Resources.SettingsNotFound),
                    new RazorTemplate(Templates.SettingsAbout, Resources.SettingsAbout),
                    new RazorTemplate(Templates.SettingsHome, Resources.SettingsHome),
                    new RazorTemplate(Templates.SettingsMasters, Resources.SettingsMasters),
                    new RazorTemplate(Templates.SettingsSlaves, Resources.SettingsSlaves),
                    new RazorTemplate(Templates.SettingsSlaveSetup, Resources.SettingsSlave),
                    new RazorTemplate(Templates.SettingsSlaveDataStore, Resources.SettingsSlaveDataStore),
                    new RazorTemplate(Templates.SettingsSlaveCoilDiscrete, Resources.SettingsSlaveCoilDiscrete),
                    new RazorTemplate(Templates.SettingsSlaveCoilDiscreteSubscription, Resources.SettingsSlaveCoilDiscreteSubscription),
                    new RazorTemplate(Templates.SettingsSlaveCoilInput, Resources.SettingsSlaveCoilInput),
                    new RazorTemplate(Templates.SettingsSlaveCoilInputSubscription, Resources.SettingsSlaveCoilInputSubscription),
                    new RazorTemplate(Templates.SettingsSlaveHoldingRegister, Resources.SettingsHoldingRegister),
                    new RazorTemplate(Templates.SettingsSlaveHoldingRegisterSubscription, Resources.SettingsHoldingRegisterSubscription),
                    new RazorTemplate(Templates.SettingsSlaveInputRegister, Resources.SettingsInputRegister),
                    new RazorTemplate(Templates.SettingsSlaveInputRegisterSubscription, Resources.SettingsInputRegisterSubscription)
                };
            }
        }

        public void Load(LoadModel config)
        {
            m_Load.Add(config);
        }

        public override object Save()
        {
            return Core.Instance;
        }

        public override void Initialise()
        {
            LoadModel[] Load = m_Load.ToArray();
            m_Load.Clear();

            foreach (LoadModel LoadModel in Load)
            {
                if (LoadModel.Slaves != null)
                {
                    Core.Instance.Update(LoadModel.Slaves);
                }
            }
        }

        public override void Shutdown()
        {
            Core.Instance.Shutdown();
        }
    }
}
