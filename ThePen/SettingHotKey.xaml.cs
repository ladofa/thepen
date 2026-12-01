using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace ThePen
{
    /// <summary>
    /// Interaction logic for SettingHotKey.xaml
    /// </summary>
    public partial class SettingHotKey : UserControl
    {
        public SettingHotKey()
        {
            //TriggerComboBox.ItemsSource = new List<string>
            //{
            //    "a", "b", "c"
            //};
            InitializeComponent();

            
            //shows the translated name ("None" -> "없음"), stores the virtual key code
            TriggerComboBox.ItemsSource = Hotkey.TrigKeys
                .Select(pair => new TrigItem { Name = Lang.T(pair.Key), Code = pair.Value })
                .ToList();
            TriggerComboBox.DisplayMemberPath = nameof(TrigItem.Name);
            TriggerComboBox.SelectedValuePath = nameof(TrigItem.Code);
        }

        private sealed class TrigItem
        {
            public string Name { get; init; }
            public uint Code { get; init; }
        }

        public (uint, uint) Value
		{
            set
            {

                uint mod = value.Item1;
                //must also uncheck, otherwise "Default" keeps old modifiers
                CtrlCheckBox.IsChecked = (mod & Hotkey.MOD_CTRL) > 0;
                AltCheckBox.IsChecked = (mod & Hotkey.MOD_ALT) > 0;
                ShiftCheckBox.IsChecked = (mod & Hotkey.MOD_SHIFT) > 0;
                WinCheckBox.IsChecked = (mod & Hotkey.MOD_WIN) > 0;

                //an unknown code is shown as "None"
                TriggerComboBox.SelectedValue = Hotkey.TrigKeysInv.ContainsKey(value.Item2) ? value.Item2 : 0u;
            }

            get
			{
                uint mod = 0;
                if (CtrlCheckBox.IsChecked.Value)
				{
                    mod += Hotkey.MOD_CTRL;
				}
                if (AltCheckBox.IsChecked.Value)
                {
                    mod += Hotkey.MOD_ALT;
                }
                if (ShiftCheckBox.IsChecked.Value)
                {
                    mod += Hotkey.MOD_SHIFT;
                }
                if (WinCheckBox.IsChecked.Value)
                {
                    mod += Hotkey.MOD_WIN;
                }

                uint trig = TriggerComboBox.SelectedValue is uint code ? code : 0;
                return (mod, trig);
			}
		}
    }
}
